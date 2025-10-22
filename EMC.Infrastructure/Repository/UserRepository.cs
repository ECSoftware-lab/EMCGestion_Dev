using EMC.Application.Services;
using EMC.BuildingBlocks.Dtos;
using EMC.BuildingBlocks.Static;
using EMC.Domain.Entity;
using EMC.Domain.Repository;
using EMC.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Tucu.Common.StringsUtilities;

namespace EMC.Infrastructure.Repository
{
    public class UserRepository : AsyncRepository<User,Guid>, IUserRepository
    {
        private readonly ICompanyUserPasswordHelper _passwordHelper;
         

        public UserRepository(IDbContextFactory<EmcDbContext> portfolioDbContext, ICompanyUserPasswordHelper passwordHelper) : base(portfolioDbContext)
        {
            _passwordHelper = passwordHelper;
        }
   
        
        public async Task<User?> GetUserByEmailAsync(string email) => await GetFirstOrDefaultAsync(u => u.Email == email);   
        

        public async Task<SignInDto> LoginAsync(string email, string password, bool keepLoggedIN, Guid companyId)
        {
            using var context = _contextFactory.CreateDbContext();
            var signInDto = new SignInDto();
            var user = await context.Users
       .Include(u => u.CompanyUsers)
       .ThenInclude(cu => cu.Roles)
       .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());


            if (user == null)
            {
                signInDto.IsNotAllowed = true;
                return signInDto;
            }

            var companyUser = user.CompanyUsers.FirstOrDefault(cu => cu.CompanyId == companyId);
            if (companyUser == null)
            {
                signInDto.IsNotAllowed = true;
                return signInDto;
            }

            var result = _passwordHelper.VerifyPassword(companyUser,  password); 

            if (result == PasswordVerificationResult.Failed)
            {
                return signInDto; // Devuelve sin setear `Succeeded`, ya que tu clase lo calcula
            }

            if (!companyUser.EmailConfirmed)
            {
                signInDto.IsNotAllowed = true;
                return signInDto;
            }

            if (result == PasswordVerificationResult.SuccessRehashNeeded)
            {
                companyUser.PasswordHash = _passwordHelper.HashPassword(companyUser, password);
                await context.SaveChangesAsync();
            }

            signInDto.Succeeded = true;
            return signInDto;
        }



    }
}
