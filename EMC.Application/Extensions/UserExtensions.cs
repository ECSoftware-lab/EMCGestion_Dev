using EMC.Application.AppService.Models;
using EMC.Application.Common.Dtos;
using EMC.Domain.Entity;

namespace EMC.Application.Extensions
{
    public static class UserExtensions
    {
        public static UserDto ToDto(this UserAppModel user)
        {
            //TODO sobrecargar par que mapee person y todo lo demas 

            return new UserDto
            {
                UserId = user.UserId,
                EmailConfirmed = user?.EmailCreate?.Status??false,
                CompanyId = user?.CompanyId?? Guid.Empty,
                UserName = user?.UserName??string.Empty, 
                Roles = user?.Roles??new List<string>(),
            };
        }


    }

}
