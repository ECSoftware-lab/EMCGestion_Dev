using EMC.Application.AppService.Interfaces;
using EMC.Application.AppService.Models;
using EMC.Application.Common.Dtos;
using EMC.Application.Services;
using EMC.BuildingBlocks.Application;
using EMC.BuildingBlocks.Context;
using EMC.BuildingBlocks.EventBus;
using EMC.BuildingBlocks.EventBus.IntegrationEvents.UserEvents;
using EMC.BuildingBlocks.Exceptions;
using EMC.BuildingBlocks.Model;
using EMC.BuildingBlocks.Static;
using EMC.Domain.Entity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace EMC.Application.AppService
{
    public class UserApp : IUserApp
    {
        private readonly IUserService _userService;
        private readonly IPersonApp _personApp;
        private readonly IUserAppBuilder _userAppFactory;
        private readonly IEventBus _eventBus;
        private readonly IConfiguration _configuration;
        private readonly ILogger<UserApp> _logger;

        private List<ApiError> _errors;

        public UserApp(IUserService userService, IPersonApp personApp
            , IUserAppBuilder userAppFactory, IEventBus eventBus
            , IConfiguration configuration, ILogger<UserApp> logger)
        {
            _userService = userService;
            _personApp = personApp;
            _userAppFactory = userAppFactory;
            _eventBus = eventBus;
            _configuration = configuration;
            _logger = logger;
            _errors = new List<ApiError>();
        }

        public List<ApiError> GetErrors()
        {
            return _errors;
        }
        public async Task<Guid> RegisterUserAsync(ICompanyExecutionContext context, UserAppModel dto, string password, string jsonString)
        {
            var idRetry = Guid.NewGuid();
            if (context.CompanyId == Guid.Empty)
            {
                ApiError.AddError(_errors, ErrorCodes.Codes.FieldNull, " No define N° Empresa");
                throw new ExceptionCompany("Registro de usuario", _errors);
            }
            if (!await _userService.RetryUserJsonAddAsync(idRetry, context.CompanyId, jsonString))
            {
                ApiError.AddError(_errors, ErrorCodes.Codes.UncreatedResource, "No pudo registrar el Json del usuario");
                return Guid.Empty;
            }
            Console.WriteLine($"UserApp Instance: {context.GetHashCode()}");
            var email = dto?.Person?.Emails?.FirstOrDefault(r => r.IsRegister);
            if (email is null || string.IsNullOrWhiteSpace(email.Email))
            {
                ApiError.AddError(_errors, ErrorCodes.Codes.UncreatedResource, "No definio email de registro");
                return Guid.Empty;
            }

            email.Email.Trim()?.ToLowerInvariant();


            var existUser = await _userService.GetUserByEmailAsync(context.CompanyId, email.Email);
            if (existUser is not null)
                ApiError.AddError(_errors, ErrorCodes.Codes.UncreatedResource, "Ya Existe este Email");
            if (!existUser.EmailConfirmed)
                ApiError.AddError(_errors, ErrorCodes.Codes.UncreatedResource, "Ya Existe este Email no confimado");
            
            if (_errors.Any())
                return Guid.Empty;


            var personResult = await _personApp.CreateAsync(context, IsCreateByUser: true, dto.Person);

            if (!personResult.Success)
            {
                _logger.LogCritical("No pudo crear la persona: {Errors}", string.Join(", ", _personApp.GetErrors().Select(e => e.Message)));
                throw new BadRequestUserException("Registro de usuario no pudo crear la persona");
            }


            var KindsPerson = personResult.PersonTypeId;
            if (KindsPerson != null && KindsPerson.Count > 0)
            {
                dto.Roles ??= new List<string>();
                foreach (var PersonTypeId in KindsPerson)
                {
                    if (PersonTypeId == EMCConstants.PersonTypeConst.Empleado)
                    {
                        dto.Roles.Add(UserTypeList.GetUserTypeString(UserType.EMPLEADO_T1));
                    }
                    if (PersonTypeId == EMCConstants.PersonTypeConst.Cliente)
                    {
                        dto.Roles.Add(UserTypeList.GetUserTypeString(UserType.CLIENTE_T1));
                    }
                    if (PersonTypeId == EMCConstants.PersonTypeConst.Visitante)
                    {
                        dto.Roles.Add(UserTypeList.GetUserTypeString(UserType.VISITANTE));
                    }
                }
            }
            dto.Person.CompanyId = context.CompanyId;
            dto.PersonId = personResult.CompanyPersonId;
            var user = await _userService.CreateUserAsync(dto, password);
            if (user == null)
            {
                ApiError.AddError(_errors, ErrorCodes.Codes.UncreatedResource, "Registro de usuario");
                _logger.LogCritical("No pudo crear el usuario: {Errors} pero se creo la persona", string.Join(", ", _userService.GetErrors().Select(e => e.Message)));
                return Guid.Empty;
            }

            var rolesList = await _userService.GetUserRolesAsync(user);

            await _userService.RetryUserJsonUpdatesync(idRetry, true);

            string link = await SendEmailConfirm(context, user);

            return user.Id;
        }

        private async Task<string> SendEmailConfirm(ICompanyExecutionContext context, CompanyUser? user)
        {
            // var config = await _configRepo.GetAllByCompanyAsync(context.CompanyId);
            if (!context.Configurations.TryGetValue("UrlBaseFrontEnd", out var urlBase))
            {
                throw new Exception("UrlBaseFrontEnd not found");
            }
            if (!context.Configurations.TryGetValue("schema", out var schema))
            {
                throw new Exception("Schema not found");
            }
            var link = await _userService.GenerateEmailConfirmationTokenAsync(user, schema, urlBase);

            var emailTemplate = context.Configurations.GetValueOrDefault("EmailTemplate", "<html>Plantilla</html>");

            await _eventBus.PublishAsync(new UserRegisteredIntegrationEvent
            {
                Email = user?.User.Email ?? string.Empty,
                FullName = $"{"MAL user?.UserName" ?? string.Empty}  ",
                ConfirmationLink = link,
                Template = emailTemplate,
                CompanyId = context.CompanyId,

            });
            return user?.User.Email ?? string.Empty;
        }

        public async Task<UserConfiAccessDto> GetUserSubsidiariesAsync(ICompanyExecutionContext context, Guid userId, Guid companyId)
        {
            var toReturn = new UserConfiAccessDto();
            toReturn.UserId = userId;
            toReturn.CompanyId = companyId;
            toReturn.CompanyConfiguration.CompanyConfigurations = context.Configurations;
            toReturn.Claims = await _userService.HasPermissionTo(userId, companyId);
            return toReturn;
        }

        public Task<bool> DoesTheUserBelongToTheCompany(Guid userId, int companyId)
        {
            return _userService.UserBelongToCompany(userId, companyId);
        }

        public async Task<TokenDTO> LoginAsync(ICompanyExecutionContext context, LoginDTO loginDTO)
        {
            var result = await _userService.LoginAsync(loginDTO, context.CompanyId);
            if (!result.Succeeded)
            {
                ApiError.AddError(_errors, ErrorCodes.Codes.LoguinError, result.Menssage);
                throw new BadRequestException("Login Error", _errors, statusCode: System.Net.HttpStatusCode.Unauthorized);
            }

            var companyUser = await _userService.GetUserWithRolesByEmailAsync(context.CompanyId, loginDTO.Email);
            if (companyUser == null /*|| user.CompanyId != context.CompanyId*/)
            {
                EventId eventId = ApiError.GetError(ErrorCodes.Codes.LoguinError, $"El usuario {loginDTO.Email} no pertenece a {context.CompanyId}");
                _logger.LogCritical(eventId, $" No se pudo validar el usuario");

                //ApiError.AddError(_errors, ErrorCodes.Codes.LoguinError, $"El usuario {loginDTO.Email} no pertenece la empresa");
                throw new BadRequestException(_logger, "Login Error", _errors, 6);
            }

            var roles = companyUser.Roles.Select(r => r.Role.Name).ToList();


            TokenDTO tokenDTO = await BuildToken(companyUser, roles);
            return tokenDTO;
        }

        private async Task<TokenDTO> BuildToken(CompanyUser companyUser, List<string> roles)
        {
            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, companyUser.Id.ToString()),
        new Claim(ClaimTypes.Email, companyUser.User.Email),
        new Claim("CompanyId", companyUser.CompanyId.ToString()),
        new Claim("UserPIN", companyUser.User.PIN.ToString()),
        new Claim("NEmployees", "10")
    };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Authentication:jwtKey"]!));
            var issuer = _configuration["Authentication:Issuer"]!;
            var audience = _configuration["Authentication:Audience"]!;

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expiration = DateTime.UtcNow.AddMinutes(60);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: expiration,
                signingCredentials: credentials
            );

            var accessToken = new JwtSecurityTokenHandler().WriteToken(token);
            var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

            // Si usás una tabla RefreshTokens, podés guardarlo acá
            // await _refreshTokenRepository.SaveAsync(companyUser.Id, refreshToken, expiration);

            return new TokenDTO
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpireAt = expiration
            };

        }

        public async Task<string?> ResendEmailAsync(ICompanyExecutionContext context, UserEmailDto confirmEmailDto)
        {
            confirmEmailDto.Email?.Trim()?.ToLowerInvariant();

            if (context.CompanyId == Guid.Empty)
            {
                ApiError.AddError(_errors, ErrorCodes.Codes.FieldNull, " No define N° Empresa");
                throw new ExceptionCompany("Registro de usuario", _errors);
            }
            var user = await _userService?.GetUserByEmailAsync(context.CompanyId, confirmEmailDto?.Email);
            if (user == null)
            {
                ApiError.AddError(_errors, ErrorCodes.Codes.NotFound, $" No se encontre el usuario ");
                throw new BadRequestUserException("Error reenvio de email de confirmacion", _errors, System.Net.HttpStatusCode.BadRequest);
            }
            if (user.EmailConfirmed)
            {
                ApiError.AddError(_errors, ErrorCodes.Codes.AlreadyReported, $" el email ya fue confirmado no necesita volver a confirmar ");
                throw new BadRequestUserException("Error reenvio de email de confirmacion", _errors, System.Net.HttpStatusCode.AlreadyReported);
            }
            string email = await SendEmailConfirm(context, user);
            return email;

        }

        public async Task<string?> RecoverPassword(ICompanyExecutionContext context, UserEmailDto confirmEmailDto)
        {
            confirmEmailDto.Email?.Trim()?.ToLowerInvariant();

            if (context.CompanyId == Guid.Empty)
            {
                ApiError.AddError(_errors, ErrorCodes.Codes.FieldNull, " No define N° Empresa");
                throw new ExceptionCompany("Registro de usuario", _errors);
            }
            var user = await _userService?.GetUserByEmailAsync(context.CompanyId, confirmEmailDto?.Email);
            if (user == null)
            {
                ApiError.AddError(_errors, ErrorCodes.Codes.NotFound, $" No se encontre el usuario ");
                throw new BadRequestUserException("Error Recuperar Clave", _errors, System.Net.HttpStatusCode.BadRequest);
            }
            if (!user.EmailConfirmed)
            {
                ApiError.AddError(_errors, ErrorCodes.Codes.UserNotConfirm, $" para poder recuperar el password deber confirmar el email  ");
                throw new BadRequestUserException("Error Recuperar Clave", _errors, System.Net.HttpStatusCode.AlreadyReported);
            }

            var email = await SendEmailRecoverPassword(context, user);
            return email;

        }


        private async Task<string> SendEmailRecoverPassword(ICompanyExecutionContext context, CompanyUser user)
        {
            var urlBase = context.Configurations.GetValueOrDefault("UrlBaseFrontEnd", "default");
            var schema = context.Configurations.GetValueOrDefault("schema", "http");

            string link = await _userService.GeneratePasswordResetTokenAsync(user, schema, urlBase);

            var person = await _personApp.GetPersonById(context, user.Id);

            //var link = uriBuilder.ToString();

            var emailTemplate = context.Configurations.GetValueOrDefault("EmailTemplate", "<html>Plantilla</html>");

            await _eventBus.PublishAsync(new UserRecoverPasswordIntegrationEvent
            {
                Email = user?.User.Email ?? string.Empty,
                FirstName = $"{person?.FirstName ?? string.Empty}  ",
                LastName = $"{person?.LastName ?? string.Empty}  ",
                Link = link,
                Template = emailTemplate,
                CompanyId = context.CompanyId,
                //CreateDate = DateTime.Now,
                //CreateBy = "RecoverPassword"

            });
            return user?.User.Email ?? string.Empty;
        }

        public async Task<bool> ResetPasswordAsync(ICompanyExecutionContext context, PasswordResetDTO passwordReset)
        {



            var userId = Uri.UnescapeDataString(passwordReset.UserId);
            var us = userId.Split(':');
            var userIdCodificado = us[0];
            var userCodificado = us[1];


            passwordReset.UserId = CryptoHelper.Decrypt(userIdCodificado);

            passwordReset.Token = Uri.UnescapeDataString(passwordReset.Token);
            // passwordReset.Token = CryptoHelper.Decrypt(passwordReset.Token);

            if (context.CompanyId == Guid.Empty)
            {
                ApiError.AddError(_errors, ErrorCodes.Codes.FieldNull, " No define N° Empresa");
                throw new ExceptionCompany("Registro de usuario", _errors);
            }
            var companyUser = await _userService?.GetUserByEmailAsync(context.CompanyId, passwordReset.Email);
            if (companyUser == null)
            {
                ApiError.AddError(_errors, ErrorCodes.Codes.NotFound, $" No se encontre el usuario ");
                return false;
            }
            if (!companyUser.EmailConfirmed)
            {
                ApiError.AddError(_errors, ErrorCodes.Codes.UserNotConfirm, $" para poder recuperar el password deber confirmar el email  ");
                return false;
            }

            if (companyUser.CompanyId != context.CompanyId)
            {
                ApiError.AddError(_errors, ErrorCodes.Codes.DontMatch, $" el usuario no pertenece a la empresa  ");
                return false;

            }
            //if (user.Id != passwordReset.UserId)
            //{
            //    ApiError.AddError(_errors, ErrorCodes.Codes.DontMatch, $" el UserId no coincide  ");
            //    return false;
            //}
            bool result = await _userService.ResetPasswordAsync(companyUser, passwordReset.Token, passwordReset.Password);
            if (!result)
            {
                _errors.AddRange(_userService.GetErrors());
            }
            return result;
        }

        public async Task<Guid> UpdateUserAsync(ICompanyExecutionContext context, UserAppModel userDto)
        {
            var user = await _userService.GetUserByIdAsync(context.CompanyId, userDto.UserId);
            if (user is null)
            {
                ApiError.AddError(_errors, ErrorCodes.Codes.FieldNotValid, $"N° de usuario {userDto.UserId.ToString()} ");
                throw new BadRequestException(_logger, "Fatal: Al modificar el usuario", _errors, 6);
            }
            //if (user.PersonId != userDto.PersonId)

            //    {
            //        ApiError.AddError(_errors, ErrorCodes.Codes.FieldNotValid, $"N° de persona {userDto.PersonId.ToString()} ");
            //        throw new BadRequestException(_logger, "Fatal: Al modificar el usuario", _errors, 6);
            //    } 
            //var dto = userDto.ToPerson();
            _ = await _personApp.UpdateAsync(context, userDto.Person, IsModifyByUser: true);
            _errors.AddRange(_personApp.GetErrors());
            if (_errors.Any())
                return Guid.Empty;

            return userDto.UserId;
            // return user.Id;

            // PersonAppModel? personAppModel = await _personApp.UpdateAsync(context, dto, IsModifyByUser: true);

            //var userModel= await _userAppFactory.Build(user, true, null);
            // if (personAppModel != null)
            // {
            //     userModel.Person=personAppModel;
            // }

        }

        public async Task<UserAppModel> GetUserByIdAsync(ICompanyExecutionContext context, Guid id)
        {

            var companyUser = await _userService.GetUserByIdAsync(context.CompanyId, id);
            if (companyUser is null)
            {
                ApiError.AddError(_errors, ErrorCodes.Codes.FieldNotValid, $"N° de usuario {id.ToString()} ");
                throw new BadRequestException(_logger, "Fatal: Al modificar el usuario", _errors, 6);
            }
            var personLink = companyUser.CompanyUserPersonLinks.FirstOrDefault();
            if (personLink == null)
                throw new NotFoundException("No hay persona asociada al usuario");
            var companyPersonId = personLink.CompanyPersonId;
            var person = await _personApp.GetPersonById(context, companyPersonId);
            //if (person is null)
            //    throw new NotFoundException("No hay persona asociada al usuario");

            var personf = await _personApp.GetPersoNFullById(companyPersonId);
            UserAppModel userAppModel = await _userAppFactory.Build(user: companyUser, null);
            userAppModel.Person = person;
            return userAppModel;
        }

        public Task<Guid> UpdateUserAsync(ICompanyExecutionContext executionContext, UserUpdateDto userDto)
        {
            throw new NotImplementedException();
        }
    }

}
