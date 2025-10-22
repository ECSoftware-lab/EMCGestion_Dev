using EMC.BuildingBlocks.Context;
using EMC.Domain.Entity;
using EMC.Domain.Repository;

namespace EMC.Application.AppService.Strategies
{
    public class Logica2PersonCreationStrategy : IPersonCreationStrategy
    {
        private readonly IPersonRepository _personRepo;

        public Logica2PersonCreationStrategy(IPersonRepository personRepo)
        {
            _personRepo = personRepo;
        }

        public async Task<List<PersonKinds>> BuildPersonKindsAsync(ICompanyExecutionContext context, Guid idPerson)
        {
            var result = await _personRepo.GetTypeByCompany(companyId: context.CompanyId);
            var visitant = result.Where(x => x.PersonType.Type.Equals("VISITANTE", StringComparison.OrdinalIgnoreCase) ||
                                             x.PersonType.Type.Equals("CLIENTE", StringComparison.OrdinalIgnoreCase)).ToList();

            return visitant.Select(x => new PersonKinds
            {
                CompanyPersonTypeId = x.Id,
                PIN = "",
                Status = true,
                CompanyPersonId = idPerson,
                CompanyPersonType = new CompanyPersonType
                {
                    PersonTypeId = x.PersonTypeId,
                    PersonType = new PersonType
                    {
                        Id = x.PersonTypeId,
                        Type = x.PersonType.Type,
                    }
                }
            }).ToList();


        }

        public async Task<bool> UpdatePersonAddressEmty(ICompanyExecutionContext context)
        {
            if (!context.Configurations.TryGetValue("UpdatePersonAddressEmty", out var updateAddress))
            {
                throw new Exception("UpdatePersonAddressEmty not found");
            }
            if (string.IsNullOrEmpty(updateAddress))
                return false;
            if (updateAddress.ToUpperInvariant() == "TRUE")
            {
                return true;
            }
            return false;
        }
    
    }
}
