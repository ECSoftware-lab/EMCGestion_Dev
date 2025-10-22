using EMC.BuildingBlocks.Repository;
using EMC.Domain.Entity;

namespace EMC.Domain.Repository
{
    public interface IPersonRepository : IAsyncRepository<CompanyPerson, Guid>
    {
        Task<Person> ExistOrCreate(string documentNumber);
        Task<Person> GetByDocument(string document, string documentType, int companyId, bool? isFull);
        Task<List<CompanyPersonType>> GetTypeByCompany(Guid companyId);

        #region kind
        Task<Person> GetPersonKindById(int personId);

        Task<List<PersonKinds>> GetPersonKindsByPersonId(int personId, bool? status);
        Task AddPersonKindsRangeAsync(List<PersonKinds> personKindsToAdd);
        #endregion



        #region phone
        Task AddPersonPhoneRangeAsync(List<CompanyPersonPhone> toAdd);
        Task<List<CompanyPersonPhone>> GetPhoneByPersonId(Guid companyPersonId, bool? Favorite, bool? IsValid, bool? IsRegister, bool? status);
        Task<List<CompanyPersonPhone>> GetPhoneByPhoneId(int phoneId, bool? Favorite, bool? IsValid, bool? IsRegister);
 
        Task UpdatePersonPhoneRangeAsync(List<CompanyPersonPhone> listPersonPhone);
        #endregion

        #region addres
        Task UpdatePersonAddressRangue(List<CompanyPersonAddress> personAddress);
        Task AddPersonAddressRangue(List<CompanyPersonAddress> newOnes);
        Task<List<CompanyPersonAddress>> GetPersonAddress(Guid personId);
        Task<CompanyPersonAddress> AddAsyncAddressCustom(CompanyPersonAddress personAddress);
        Task<bool> UpdatePersonAddressAsync(CompanyPersonAddress personAddress);
        #endregion

        #region email
        Task<List<CompanyPersonEmail>> GetEmailByEmailId(int emailId, bool? Favorite, bool? IsValid, bool? IsRegister);
        Task<List<CompanyPersonEmail>> GetEmailByPersonId(Guid companyPersonId, bool? Favorite, bool? IsValid, bool? IsRegister, bool? status);
        Task<int> AddPersonEmailAsync(CompanyPersonEmail personEmail);
        Task UpdatePersonEmailRange(List<CompanyPersonEmail> personEmails);
        #endregion


        Task<List<CompanyPersonAttribute>> GetCompanyPersonAttribute(Guid companyId);
    }
}
