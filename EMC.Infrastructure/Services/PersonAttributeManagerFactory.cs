using EMC.Application.AppService.Interfaces;
using EMC.Domain.Entity;
using EMC.Domain.Repository;
using EMC.Infrastructure.Helpers;
using MassTransit;

namespace EMC.Infrastructure.Services
{
    public class PersonAttributeManagerFactory : IPersonAttributeManagerFactory
    {

        private readonly ICompanyPersonRepository _companyPersonRepository;

        public PersonAttributeManagerFactory(ICompanyPersonRepository companyPersonRepository)
        {
            _companyPersonRepository = companyPersonRepository;
        }
          
        public async Task<IPersonAttributeManager> CreateAsync(CompanyPerson person)
        {
            var definitions = await _companyPersonRepository
                .GetPersonAttributeByCompanyIdAsync(person.CompanyId);
            var result= new PersonAttributeManager(person, definitions);
            return result;
        }
    }

}
