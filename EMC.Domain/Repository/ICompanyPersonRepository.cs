using EMC.BuildingBlocks.Repository;
using EMC.Domain.Entity;
using Microsoft.EntityFrameworkCore;

namespace EMC.Domain.Repository
{ 
    public interface ICompanyPersonRepository : IAsyncRepository<CompanyPerson, Guid>
    {
        Task AddEmailAsync(CompanyPersonEmail personEmail); 
        Task AddEmailAsync(CompanyPersonEmail personEmail, DbContext context);
        Task AddPersonPhoneAsync(CompanyPersonPhone personPhone);
        Task<List<CompanyPersonAttributeValue>> GetAtributs(Guid companyPersonId, string? type = null, bool? isRequired = null);
        Task<CompanyPerson?> GetByDniAsync(Guid companyId, string documentNumber, bool disableTracking);
        Task<List<CompanyPersonEmail>> GetEmailByEmailId(int idEmail, bool? Favorite, bool? IsValid, bool? IsRegister);
        Task<List<CompanyPersonEmail>> GetEmailByPersonId(Guid companyPersonId, bool? Favorite, bool? IsValid, bool? IsRegister, bool? status);
        Task<List<CompanyPersonAttribute>> GetPersonAttributeByCompanyIdAsync(Guid companyId);
        Task<CompanyPerson> GetPersonKindById(Guid companyPersonId);
        Task<List<PersonKinds>?> GetPersonKindsByPersonId(Guid companyPersonId, bool? status);
        Task<List<CompanyPersonPhone>> GetPhoneByPhoneId(int id, bool? Favorite, bool? IsValid, bool? IsRegister);
    }
}
 