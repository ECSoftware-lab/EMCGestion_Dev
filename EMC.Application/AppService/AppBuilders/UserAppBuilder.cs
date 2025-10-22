using EMC.Application.AppService.Interfaces;
using EMC.Application.AppService.Models;
using EMC.Application.Feature.User.Commands.CommandCreateUser;
using EMC.BuildingBlocks.Static;
using EMC.Domain.Entity;

namespace EMC.Application.AppService.AppBuilders
{
    public class UserAppBuilder : IUserAppBuilder
    {
        private readonly IPersonAppBuilder _personAppBuilder;

        public UserAppBuilder(IPersonAppBuilder personAppBuilder)
        {
            _personAppBuilder = personAppBuilder;
        }
        public async Task<UserAppModel> MapToUserAppModelAsync(CreateUserCommand command)
        {
            var person = await _personAppBuilder.MapToPersonAppModelAsync(command.CompanyId, command.Person);

            return new UserAppModel
            {
               // CompanyId = command.CompanyId,
                Person = person
            };
        }

        public async Task<UserAppModel> Build(CompanyUser user, CompanyPerson? companyPerson, bool? IsCreateByUser=null, List<string>? roles = null)
        {
            if (user.User == null)
                throw new ArgumentException("El objeto CompanyUser.User no está cargado.");

            PersonAppModel? personAppModel = null;

            if (companyPerson != null)
                personAppModel = await _personAppBuilder.Build(companyPerson);

            var model = new UserAppModel
            {
                Person = personAppModel,
                UserId = user.Id,
                UserName = user.User.Email,  
                Roles = user.Roles != null
                    ? user.Roles.Where(r => r.Role != null).Select(r => r.Role.Name).ToList()
                    : roles ?? new List<string>(),
                Photo = personAppModel?.Attributes?.FirstOrDefault(a => a.Key == "photo")?.Value ?? string.Empty
            };

            return model;

        }

        public async Task<PersonAppModel?> BuildPerson(UserAppModel? dto)
        {
            PersonAppModel? person = dto?.Person != null
                      ? dto.Person
                      : null;
return person;
        }

        public async Task<UserAppModel?> LoadAsync(Guid userId)
        {
            //var user = await _userService.GetByIdAsync(userId);
            //if (user == null) return null;

            //var person = await _personAppFactory.LoadAsync(user.PersonId);

            //return new UserAppModel
            //{
            //    Id = user.Id,
            //    UserName = user.UserName,
            //    Email = user.Email,
            //    Person = person
            //};
            throw new NotImplementedException();
        }

        
    }

}
