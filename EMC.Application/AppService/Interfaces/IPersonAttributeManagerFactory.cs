using EMC.Domain.Entity;

namespace EMC.Application.AppService.Interfaces
{
    public interface IPersonAttributeManagerFactory
    {
        Task<IPersonAttributeManager> CreateAsync(CompanyPerson person);
      //  IPersonAttributeManager Create(CompanyPerson companyPerson, IEnumerable<CompanyPersonAttribute> definitions);
    }

}
