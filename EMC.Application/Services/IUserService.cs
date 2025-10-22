using EMC.Application.AppService.Models;
using EMC.Application.Common.Dtos;
using EMC.BuildingBlocks.Application;
using EMC.BuildingBlocks.Dtos;
using EMC.Domain.Entity;

namespace EMC.Application.Services
{
    public interface IUserService
    {
        Task<bool> ConfirmEmailAsync(UserEmailDto confirmEmailDto);
        Task<CompanyUser> CreateUserAsync(UserAppModel dto, string password);
        Task<string> GenerateEmailConfirmationTokenAsync(CompanyUser companyUser, string scheme, string BaseUrlWeb);
        Task<string> GeneratePasswordResetTokenAsync(CompanyUser companyUser, string scheme, string baseUrlWeb);
        List<ApiError> GetErrors();
        Task<CompanyUser?> GetUserByEmailAsync(Guid companyId, string email);
        Task<CompanyUser?> GetUserByIdAsync(Guid companyId,Guid idUser);
        Task<List<string>> GetUserRolesAsync(CompanyUser companyUser);
        Task<CompanyUser> GetUserWithRolesByEmailAsync(Guid companyId, string email);
        Task<Dictionary<string, string>> HasPermissionTo(Guid userId, Guid companyId);
        Task<SignInDto> LoginAsync(LoginDTO loginDTO, Guid companyId);
        Task<bool> ResetPasswordAsync(CompanyUser user, string token, string password);
        Task<bool> RetryUserJsonAddAsync(Guid Id, Guid companyId, string jsonString);
        Task<bool> RetryUserJsonUpdatesync(Guid Id, bool status);
        Task<bool> UserBelongToCompany(Guid userId, int companyId);
    }

}
