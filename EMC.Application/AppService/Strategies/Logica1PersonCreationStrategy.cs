using EMC.BuildingBlocks.Context;
using EMC.Domain.Entity;
using EMC.Domain.Repository;

namespace EMC.Application.AppService.Strategies
{
    public class Logica1PersonCreationStrategy : IPersonCreationStrategy
    {
        private readonly IPersonRepository _personRepo;

        public Logica1PersonCreationStrategy(IPersonRepository personRepo)
        {
            _personRepo = personRepo;
        }

        public async Task<List<PersonKinds>> BuildPersonKindsAsync(ICompanyExecutionContext context, Guid idPerson)
        {
            var result = await _personRepo.GetTypeByCompany(companyId: context.CompanyId);
            var visitant = result.FirstOrDefault(x => x.PersonType.Type.ToUpper() == "VISITANTE");
            return visitant != null
                       ? new List<PersonKinds>
                                { new PersonKinds
                                    {
                                    CompanyPersonTypeId = visitant.Id,
                                    PIN = "",
                                    Status = true,
                                    CompanyPersonId = idPerson,

                                    CompanyPersonType = new CompanyPersonType
                                                        {
                                                            PersonTypeId = visitant.PersonTypeId
                                                            ,
                                                            PersonType = new PersonType
                                                            {
                                                                Id = visitant.PersonTypeId,
                                                                Type= visitant.PersonType.Type,
                                                            }
                                    }
                                }
                       }
                       : new List<PersonKinds>();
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
