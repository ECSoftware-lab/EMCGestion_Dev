using EMC.Application.AppService.Models;
using EMC.Application.Common.Dtos;
using EMC.Application.Services;
using EMC.BuildingBlocks.Application;
using EMC.BuildingBlocks.Dtos;
using EMC.BuildingBlocks.Exceptions;
using EMC.BuildingBlocks.Repository;
using EMC.BuildingBlocks.Static;
using EMC.Domain.Entity;
using EMC.Domain.Repository;
using Microsoft.Extensions.Logging;
using Pipelines.Sockets.Unofficial.Arenas;
using Tucu.Common.StringsUtilities;


namespace EMC.Infrastructure.Services
{
    public class UserService : IUserService
    {
        private readonly ICompanyUserPasswordHelper _passwordHelper;
        private readonly ICompanyUserRepository _companyUserRepo;
        private readonly IUserRepository _UserRepo;
        private readonly ILogger<UserService> _logger;
        private readonly ITransactionManager _transactionManager;
        private List<ApiError> _errors;
        public UserService(ICompanyUserRepository user, ILogger<UserService> logger, ICompanyUserPasswordHelper passwordHelper, IUserRepository userRepo, ITransactionManager transactionManager)
        {
            _companyUserRepo = user;
            _logger = logger;
            _errors = new List<ApiError>();
            _passwordHelper = passwordHelper;
            _UserRepo = userRepo != null ? userRepo : throw new ArgumentNullException(nameof(userRepo));
            _transactionManager = transactionManager;
        }
        public List<ApiError> GetErrors()
        {
            return _errors;
        }
        public async Task<CompanyUser?> GetUserByIdAsync(Guid companyId, Guid idUser)
        {
            var user = await _companyUserRepo.GetUserByIdAsync(companyId, idUser);
            return user;
        }
        public async Task<CompanyUser?> GetUserByEmailAsync(Guid companyId, string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                ApiError.AddError(_errors, ErrorCodes.Codes.FieldNull, $"No puede ser nulo el  Email  ");
                throw new BadRequestException(_logger, "Email Error", _errors, 5);
            }
            var user = await _companyUserRepo.GetUserByEmailAsync(companyId, email);
            if (user is null)
                return null;

            return user;
        }

        public async Task<CompanyUser> CreateUserAsync(UserAppModel dto, string password)
        {
            var email = dto.EmailCreate?.Email?.ToLowerInvariant().Trim()
                ?? throw new ArgumentException("Email requerido para crear usuario");
            var contextDb = await _transactionManager.BeginTransactionAsync();
            try
            {
                var user = await _UserRepo.GetUserByEmailAsync(email);
                if (user == null)
                {
                    user = new User
                    {
                        Email = email,
                        CreateDate = DateTime.UtcNow
                    };

                    await _UserRepo.AddAsync(contextDb, user);
                }

                var existingCompanyUser = await _companyUserRepo
                    .GetByUserAndCompanyAsync(contextDb, user.Id, dto.CompanyId);
                if (existingCompanyUser != null)
                { await _transactionManager.RollbackTransactionAsync(contextDb); throw new BadRequestUserException($"Ya existe un usuario para la empresa {dto.CompanyId} con el email {user.Email}."); }

                var companyUser = new CompanyUser
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    CompanyId = dto.CompanyId,
                    EmailConfirmed = false,
                    CreateDate = DateTime.UtcNow,
                    CreateBy = 1
                };

                var passwordHash = _passwordHelper.HashPassword(companyUser, password);
                companyUser.PasswordHash = passwordHash;

                if (dto.PersonId != Guid.Empty)
                {
                    companyUser.CompanyUserPersonLinks.Add(new UserPersonLink
                    {
                        CompanyPersonId = dto.PersonId,
                        CreateDate = DateTime.UtcNow,
                        CreateBy = 1
                    });
                }
                else
                {
                    await _transactionManager.RollbackTransactionAsync(contextDb);
                    EventId eventId = ApiError.GetError(ErrorCodes.Codes.LoguinError, $"El usuario no pudo crear la persona");
                    throw new BadRequestException(_logger, "Login Error", _errors, 6);
                }
                if (dto.Roles != null && dto.Roles.Any())
                {
                    var roleNames = dto.Roles.Distinct().ToList();
                    var roles = await _companyUserRepo.GetRolesByIds(contextDb, roleNames);

                    companyUser.Roles = roles
                    .Distinct()
                    .Select(roleName => new CompanyUserRole
                    {
                        CompanyUserId = companyUser.Id,
                        RoleId = roleName.Id,

                        CreateDate = DateTime.UtcNow,
                        CreateBy = 1
                    }).ToList();
                }

                await _companyUserRepo.AddAsync(contextDb, companyUser);


                await _transactionManager.SaveChangesAsync(contextDb);
                await _transactionManager.CommitTransactionAsync(contextDb);
                return companyUser;
            }
            catch (Exception ex)
            {
                await _transactionManager.RollbackTransactionAsync(contextDb);
                _logger.LogCritical(ex, "Error crítico al crear usuario.");
                throw;
            }
        }


        public async Task<List<string>> GetUserRolesAsync(CompanyUser companyUser)
        {
            var roles = await _companyUserRepo.GetUserRolesAsync(companyUser.Id, companyUser.CompanyId);
            return roles.ToList();
        }

        public Task<Dictionary<string, string>> HasPermissionTo(Guid userId, Guid companyId)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UserBelongToCompany(Guid userId, int companyId)
        {
            throw new NotImplementedException();
        }
        public async Task<SignInDto> LoginAsync(LoginDTO loginDTO, Guid companyId)
        {
            SignInDto signInDto = new SignInDto();
            var response = await _UserRepo.LoginAsync(loginDTO.Email, loginDTO.Password, loginDTO.KeepLoggedIN, companyId);
            signInDto.Succeeded = response.Succeeded;
            signInDto.IsLockedOut = response.IsLockedOut;
            signInDto.IsNotAllowed = response.IsNotAllowed;
            return signInDto;
        }




        public async Task<CompanyUser> GetUserWithRolesByEmailAsync(Guid companyId, string email)
        {

            var user = await GetUserByEmailAsync(companyId, email);

            if (user == null)
            {
                var eventId = ApiError.GetError(ErrorCodes.Codes.UncreatedResource, $"No se encontró el usuario {email}");
                _logger.LogWarning(eventId, $"No se encontró en {nameof(GetUserWithRolesByEmailAsync)} usando el email: {email}");
                throw new BadRequestUserException($"No se encontró el usuario con email: {email}");
            }

            var roles = await _companyUserRepo.GetUserRolesAsync(user.Id, companyId);

            if (roles == null || !roles.Any())
            {
                _logger.LogWarning($"El usuario {email} no tiene roles asignados en la empresa {companyId}.");
                roles = new List<string>();
            }
            user.Roles = roles
                .Select(roleName => new CompanyUserRole
                {
                    CompanyUser = user,
                    Role = new UserRole { Name = roleName }
                })
                .ToList();

            return user;

        }


        #region password
        public async Task<string> GeneratePasswordResetTokenAsync(CompanyUser companyUser, string scheme, string baseUrlWeb)
        {
            var userIdEncoded = CryptoHelper.Encrypt(companyUser.UserId.ToString());
            var emailEncoded = CryptoHelper.Encrypt(companyUser.User.Email);

            var encodedIdentity = $"{userIdEncoded}:{emailEncoded}";

            var rawToken = await _companyUserRepo.GeneratePasswordResetTokenAsync(companyUser);
            var encryptedToken = CryptoHelper.Encrypt(rawToken);


            var url = LinkBuilderHelper.BuildPasswordRecoveryUrl(
               schema: scheme,
               host: baseUrlWeb,
               userId: encodedIdentity,
               token: encryptedToken);
                    return url;
        }


        public async Task<bool> ResetPasswordAsync(CompanyUser companyUser, string encryptedToken, string newPassword)
        {
            string rawToken;
            try
            {
                rawToken = CryptoHelper.Decrypt(encryptedToken);
            }
            catch
            {
                throw new BadRequestUserException("Token inválido o corrupto.");
            }
            // Generar nuevo hash
            var hashedPassword = _passwordHelper.HashPassword(companyUser, newPassword);
            var result = await _companyUserRepo.ResetPasswordAsync(companyUser, rawToken, hashedPassword);

            if (result != "ok")
            {

                ApiError.AddError(_errors, ErrorCodes.Codes.UncreatedResource, " ");
                return false;
            }

            return true;

            //var result = await _companyUserRepository.ResetPasswordAsync(user, token, password);
            //if (!result.Succeeded)
            //{

            //    foreach (var item in result.Errors)
            //    {
            //        ApiError.AddError(_errors, ErrorCodes.Codes.UncreatedResource, $" {item.Code} - {item.Description}  ");

            //    }
            //    //throw new BadRequestException(_logger, $"Algo Salio mal {user.Email} {token}", _errors, 5);
            //}
            //return result.Succeeded;
        }

        #endregion


        #region ConfirmEmail
        public async Task<bool> ConfirmEmailAsync(UserEmailDto confirmEmailDto)
        {
            if (string.IsNullOrEmpty(confirmEmailDto.UserId) && string.IsNullOrEmpty(confirmEmailDto.Email))
            {
                ApiError.AddError(_errors, ErrorCodes.Codes.FieldNull, $"No puede ser nulo Id Usuario y Email al mismo tiempo ");
                throw new BadRequestException(_logger, "Confirmar Email Error", _errors, 6);
            }
            var hashedToken = confirmEmailDto.Token.ToSHA256Hash();

            confirmEmailDto.Token = confirmEmailDto.Token.Replace(" ", "+");
            confirmEmailDto.Token = Uri.UnescapeDataString(confirmEmailDto.Token);
            confirmEmailDto.Token = Uri.UnescapeDataString(confirmEmailDto.Token);
            CompanyUser companyUser = new CompanyUser();
            if (!string.IsNullOrEmpty(confirmEmailDto.Email))
            {
                companyUser = await GetUserByEmailAsync(confirmEmailDto.CompanyId, confirmEmailDto.Email);
            }
            else
            {
                companyUser = await _companyUserRepo.GetUserByIdAsync(confirmEmailDto.UserId);
            }

            if (companyUser == null)
            {
                ApiError.AddError(_errors, ErrorCodes.Codes.NotFound, $" el usuario en la BD  ");
                throw new BadRequestUserException("Confirmar Email Error", _errors, System.Net.HttpStatusCode.BadRequest);
            }
            var ucompanyUserId = companyUser.Id;
            EmailConfirmation tokenRecord = await _companyUserRepo.EmailConfirmationTokensGet(ucompanyUserId, hashedToken);
            if (tokenRecord == null)
                throw new BadRequestUserException("Token inválido o no encontrado.");

            if (tokenRecord.IsUsed)
                throw new BadRequestUserException("Este token ya fue utilizado.");

            if (tokenRecord.Expiration < DateTime.UtcNow)
                throw new BadRequestUserException("El token ha expirado.");

            tokenRecord.IsUsed = true;

            await _companyUserRepo.EmailConfirmationTokenUpdate(tokenRecord);
            companyUser.EmailConfirmed = true;
            await _companyUserRepo.UpdateAsync(companyUser);
            return true;
        }




        public async Task<string> GenerateEmailConfirmationTokenAsync(CompanyUser companyUser, string scheme, string baseUrlWeb)
        {
            var token = await _companyUserRepo.GenerateEmailConfirmationTokenAsync(companyUser);
            var url = LinkBuilderHelper.BuildEmailConfirmationUrl(
                schema: scheme,
                host: baseUrlWeb,
                companyUserId: companyUser.Id.ToString(),
                token: token);
            return url;
        }

        public async Task<bool> RetryUserJsonAddAsync(Guid Id, Guid companyId, string jsonString)
        {
            var retry = new RetryQueueUser
            {
                Id = Id,
                CompanyId = companyId,
                json_data = jsonString,
                CreateDate = DateTime.UtcNow,
                CreateBy = 1,
                Status = false
            };
            return await _companyUserRepo.AddRetryQueueUserAsync(retry);
        }
        public async Task<bool> RetryUserJsonUpdatesync(Guid Id, bool status)
        {

            var retry = await _companyUserRepo.GetRetryUser(Id);
            if (retry == null)
                throw new BadRequestUserException("No se encontro el registro para actualizar");
            retry.Status = status;
            retry.ModifieBy = 1;
            retry.ModifieDate = DateTime.UtcNow;

            return await _companyUserRepo.UpdateRetryQueueUserAsync(retry);
        }
        #endregion

    }
}
