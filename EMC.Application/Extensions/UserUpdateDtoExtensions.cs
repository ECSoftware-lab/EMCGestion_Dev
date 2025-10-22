using EMC.Application.Common.Dtos;

namespace EMC.Application.Extensions
{
    public static class UserUpdateDtoExtensions
    {
        public static PersonUpdateDto ToPerson(this UserUpdateDto user)
        {
            return new PersonUpdateDto
            {
                CompanyId = user.CompanyId,
                PersonId = user.PersonId,
                FirstName = user.FirstName,
                LastName = user.LastName,
                DocumentType = user.DocumentType,
                DocumentNumber = user.DocumentNumber,
                Email = user.Email,
                Phone = user.Phone,
               // UpdateBy = user.UpdateBy,
                Photo = user.Photo,
                Address = user.Address,
                PersonKinds = user.PersonKinds
            };
        }
    }

}
