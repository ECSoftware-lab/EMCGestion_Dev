using EMC.Application.AppService.Models;
using EMC.Application.Common.Dtos;
using EMC.Domain.Entity;

namespace EMC.Application.Extensions
{
    public static class PersonExtensions
    {
        public static PersonDto ToDto(this PersonAppModel person)
        {
            if (person is null)
                return new PersonDto();
            return new PersonDto
            {
                PersonId = person.PersonId,
                FirstName = person.FirstName,
                LastName = person.LastName,
                DocumentNumber = person.Document,
                CompanyId=person.CompanyId
            };
        }
    }

}
