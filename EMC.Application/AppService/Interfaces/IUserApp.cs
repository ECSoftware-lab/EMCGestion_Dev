using EMC.Application.AppService.Models;
using EMC.Application.Common.Dtos;
using EMC.BuildingBlocks.Application;
using EMC.BuildingBlocks.Context;

namespace EMC.Application.AppService.Interfaces
{
    public interface IUserApp
    {
        Task<UserAppModel> GetUserByIdAsync(ICompanyExecutionContext context, Guid id);
        Task<UserConfiAccessDto> GetUserSubsidiariesAsync(ICompanyExecutionContext context, Guid userId, Guid companyId);
        Task<bool> DoesTheUserBelongToTheCompany(Guid userId, int companyId);
        Task<Guid> RegisterUserAsync(ICompanyExecutionContext context, UserAppModel dto, string password, string jsonString);
        Task<TokenDTO> LoginAsync(ICompanyExecutionContext context, LoginDTO loginDTO);
        Task<string?> ResendEmailAsync(ICompanyExecutionContext context, UserEmailDto confirmEmailDto);
        List<ApiError> GetErrors();
        Task<string?> RecoverPassword(ICompanyExecutionContext context, UserEmailDto confirmEmailDto);
        Task<bool> ResetPasswordAsync(ICompanyExecutionContext context, PasswordResetDTO passwordReset);
        Task<Guid> UpdateUserAsync(ICompanyExecutionContext executionContext, UserUpdateDto userDto);
    }

}
