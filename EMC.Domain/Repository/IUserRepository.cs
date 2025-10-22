using EMC.BuildingBlocks.Dtos;
using EMC.BuildingBlocks.Repository;
using EMC.Domain.Entity;

namespace EMC.Domain.Repository
{
    public interface IUserRepository : IAsyncRepository<User, Guid>
    {
        Task<User?> GetUserByEmailAsync(  string email);

        Task<SignInDto> LoginAsync(string email, string password, bool keepLoggedIN, Guid companyId);
       

    }
}
