using EMC.Application.Services;
using EMC.Domain.Entity;
using EMC.Domain.Repository;
using EMC.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Tucu.Common.StringsUtilities;

namespace EMC.Infrastructure.Repository
{
    public class CompanyUserRepository : AsyncRepository<CompanyUser, Guid>, ICompanyUserRepository
    {
        private readonly ICompanyUserPasswordHelper _passwordHelper;


        public CompanyUserRepository(IDbContextFactory<EmcDbContext> portfolioDbContext, ICompanyUserPasswordHelper passwordHelper) : base(portfolioDbContext)
        {
            _passwordHelper = passwordHelper;
        }

        public async Task<CompanyUser?> GetUserByEmailAsync(Guid companyId, string email)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.CompanyUsers.AsNoTracking().Include(x => x.User)
                  .Include(x => x.Company)
                  .Include(x => x.Roles)
                  .FirstOrDefaultAsync(u => u.CompanyId == companyId
                  && u.User.Email.ToUpper() == email.ToUpper());
        }
        public async Task<CompanyUser?> GetUserByIdAsync(Guid companyId, Guid id)
        {
            using var context = _contextFactory.CreateDbContext();

            var ttt = await context.CompanyUsers.AsNoTracking().Include(x => x.User)
                  .FirstOrDefaultAsync(u => u.CompanyId == companyId
                  && u.Id == id);

            var rrr = await context.CompanyUsers.AsNoTracking().Include(x => x.User)
                  .Include(x => x.Company)
                  .Include(x => x.Roles)
                  .FirstOrDefaultAsync(u => u.CompanyId == companyId
                  && u.Id == id);


            var rrree = await context.CompanyUsers.AsNoTracking().Include(x => x.User)
                  .FirstOrDefaultAsync(u => u.Id == id);

            return await context.CompanyUsers.AsNoTracking().Include(x => x.User)
                  .Include(x => x.Company)
                  .Include(x => x.Roles).Include(cu => cu.CompanyUserPersonLinks)
                  .FirstOrDefaultAsync(u => u.CompanyId == companyId
                  && u.Id == id);
        }

        public async Task<CompanyUser?> GetByUserAndCompanyAsync(Microsoft.EntityFrameworkCore.DbContext contextDb, Guid userId, Guid companyId)
        {
            if (contextDb == null) throw new ArgumentNullException(nameof(contextDb));
            return await contextDb.Set<CompanyUser>().AsNoTracking().FirstOrDefaultAsync(x => x.UserId == userId && x.CompanyId == companyId);

        }
        public async Task<List<UserRole>?> GetRolesByIds(Microsoft.EntityFrameworkCore.DbContext contextDb, List<string> roles)
        {
            if (contextDb == null) throw new ArgumentNullException(nameof(contextDb));
            if (roles == null || !roles.Any()) return new List<UserRole>();

            return await contextDb.Set<UserRole>()
                .AsNoTracking()
               .Where(x => roles.Any(r => r.ToLower() == x.Name.ToLower()))
                .ToListAsync();

        }
        public async Task<List<string>> GetUserRolesAsync(Guid userId, Guid companyId)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.CompanyUserRoles
        .Where(r => r.CompanyUserId == userId && r.CompanyUser.CompanyId == companyId)
        .Select(r => r.Role.Name)
        .ToListAsync();
        }


        public async Task<string> GeneratePasswordResetTokenAsync(CompanyUser user)
        {
            using var context = _contextFactory.CreateDbContext();
            var rawToken = Guid.NewGuid().ToString("N");
            var token = new UserPasswordReset
            {
                CompanyUserId = user.Id,
                Token = rawToken,
                Expiration = DateTime.UtcNow.AddHours(1),
                Used = false
            };
            await context.UserPasswordResetTokens.AddAsync(token);

            await context.SaveChangesAsync();

            return rawToken;
        }

        public async Task<string> ResetPasswordAsync(CompanyUser companyUser, string token, string password)
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();
                var record = await context.UserPasswordResetTokens
              .FirstOrDefaultAsync(t =>
                  t.CompanyUserId == companyUser.Id &&
                  t.Token == token &&
                  !t.Used &&
                  t.Expiration > DateTime.UtcNow);

                if (record == null)
                {
                    return "Token inválido o expirado.";
                }
                record.Used = true;
                record.Expiration = DateTime.UtcNow;

                await context.SaveChangesAsync();

                companyUser.PasswordHash = password;
                context.CompanyUsers.Update(companyUser);
                await context.SaveChangesAsync();
                return "ok";
            }
            catch (Exception ex)
            {

                throw;
            }

        }


        public Task<CompanyUser> GetUserByIdAsync(string? userId)
        {
            throw new NotImplementedException();
        }

        #region EmailConfirm
        public Task ConfirmEmailAsync(CompanyUser user, string token)
        {
            throw new NotImplementedException();
        }
        public Task<bool> IsEmailConfirmedAsync(CompanyUser user)
        {
            throw new NotImplementedException();
        }

        public async Task EmailConfirmationTokensAddAsync(EmailConfirmation emailConfirmationToken)
        {
            using var context = _contextFactory.CreateDbContext();
            await context.ConfirmationTokens.AddAsync(emailConfirmationToken);
            await context.SaveChangesAsync();
        }

        public async Task<string> GenerateEmailConfirmationTokenAsync(CompanyUser companyUser)
        {
            using var context = _contextFactory.CreateDbContext();
            var rawToken = Guid.NewGuid().ToString("N");
            var hashedToken = rawToken.ToSHA256Hash();

            var tokenEntity = new EmailConfirmation
            {
                CompanyUserId = companyUser.Id,
                Token = hashedToken,
                Expiration = DateTime.UtcNow.AddHours(24),
                IsUsed = false
            };
            await EmailConfirmationTokensAddAsync(tokenEntity);

            return rawToken;
        }

        public async Task<EmailConfirmation> EmailConfirmationTokensGet(Guid userId, string token)
        {
            var now = DateTime.UtcNow;
            using var context = _contextFactory.CreateDbContext();
            return await context.ConfirmationTokens.FirstOrDefaultAsync(t => t.CompanyUserId == userId && t.Token == token && t.Expiration > now && !t.IsUsed);
        }

        public async Task EmailConfirmationTokenUpdate(EmailConfirmation tokenRecord)
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();
                context.ConfirmationTokens.Update(tokenRecord);
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        public async Task<bool> AddRetryQueueUserAsync(RetryQueueUser retry)
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();
                await context.RetryQueueUsers.AddAsync(retry);
                await context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {

                return false;
            }
        }

        public async Task<RetryQueueUser> GetRetryUser(Guid id)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.RetryQueueUsers.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> UpdateRetryQueueUserAsync(RetryQueueUser retry)
        {
            using var context = _contextFactory.CreateDbContext();
            context.RetryQueueUsers.Update(retry);
            var t = context.SaveChangesAsync();
            return t != null;

        }
        #endregion
    }
}
