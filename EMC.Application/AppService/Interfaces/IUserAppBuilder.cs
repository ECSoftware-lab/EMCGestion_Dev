using EMC.Application.AppService.Models;
using EMC.Application.Common.Dtos;
using EMC.Application.Feature.User.Commands.CommandCreateUser;
using EMC.BuildingBlocks.Context;
using EMC.Domain.Entity;

namespace EMC.Application.AppService.Interfaces
{
    public interface IUserAppBuilder
    { 
           
        Task<UserAppModel> Build(CompanyUser user, CompanyPerson? companyPerson, bool? IsCreateByUser=null, List<string>? roles = null);
        Task<PersonAppModel?> BuildPerson(UserAppModel? dto);
        Task<UserAppModel?> LoadAsync(Guid userId);
        Task<UserAppModel> MapToUserAppModelAsync(CreateUserCommand command);
    }

}
