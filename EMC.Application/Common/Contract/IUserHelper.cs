using EMC.Domain.Entity;
using Microsoft.AspNetCore.Identity;

namespace EMC.Application.Common.Contract
{
    public interface IUserHelper
    {
        Task<IdentityResult> AddUserAsync(User user, string password);

        Task<SignInResult> LoginAsync(string Email, string Password, bool KeepLoggedIN);
        Task LogoutAsync();

        Task<User> GetUserByEmailAsync(string email);



        Task<IdentityResult> ChangePasswordAsync(User user, string currentPassword, string newPassword);
        Task<bool> CheckPasswordAsync(User user, string password);



        Task AddUserToRoleAsync(User user, string roleName);
        Task<IList<string>> GetUserRolesAsync(User user);
        Task CheckRoleAsync(string roleName);
        Task<bool> IsUserInRoleAsync(User user, string roleName);
        Task<User> GetUserByIdAsync(string userId);
        Task<IdentityResult> UpdateUserAsync(User user);
        Task<string> GenerateEmailConfirmationTokenAsync(User user);
        Task<IdentityResult> ConfirmEmailAsync(User user, string token);
        Task<string> GeneratePasswordResetTokenAsync(User user);
        Task<IdentityResult> ResetPasswordAsync(User user, string token, string password);
        Task<bool> IsEmailConfirmedAsync(User user);
    }
}
