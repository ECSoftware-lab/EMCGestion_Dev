using EMC.BuildingBlocks.Dtos;
using EMC.BuildingBlocks.Repository;
using EMC.Domain.Entity;
using Microsoft.EntityFrameworkCore;

namespace EMC.Domain.Repository
{
    public interface ICompanyUserRepository : IAsyncRepository<CompanyUser, Guid>
    {
        Task ConfirmEmailAsync(CompanyUser user, string token);
        Task<string> GenerateEmailConfirmationTokenAsync(CompanyUser companyUser);
        Task<string> GeneratePasswordResetTokenAsync(CompanyUser user);
        Task<CompanyUser?> GetUserByEmailAsync(Guid companyId, string email);
        Task<CompanyUser?> GetUserByIdAsync(Guid companyId, Guid id);
        Task<CompanyUser> GetUserByIdAsync(string? userId);
        Task<List<string>> GetUserRolesAsync(Guid userId, Guid companyId);
        Task<bool> IsEmailConfirmedAsync(CompanyUser user); 
        Task<string> ResetPasswordAsync(CompanyUser user, string token, string password);
       
        #region email
        Task EmailConfirmationTokensAddAsync(EmailConfirmation emailConfirmationToken);
        Task<EmailConfirmation> EmailConfirmationTokensGet(Guid userId, string token);
        Task EmailConfirmationTokenUpdate(EmailConfirmation tokenRecord);
        Task<CompanyUser?> GetByUserAndCompanyAsync(Microsoft.EntityFrameworkCore.DbContext contextDb, Guid userId, Guid companyId);
        Task<List<UserRole>?> GetRolesByIds(DbContext contextDb, List<string> roles);
        Task<bool> AddRetryQueueUserAsync(RetryQueueUser retry);
        Task<RetryQueueUser> GetRetryUser(Guid id);
        Task<bool> UpdateRetryQueueUserAsync(RetryQueueUser retry);
        #endregion
    }
}
