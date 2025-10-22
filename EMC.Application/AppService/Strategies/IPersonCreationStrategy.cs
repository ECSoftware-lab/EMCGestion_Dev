using EMC.BuildingBlocks.Context;
using EMC.Domain.Entity;

namespace EMC.Application.AppService.Strategies
{
    public interface IPersonCreationStrategy
    {
        Task<List<PersonKinds>> BuildPersonKindsAsync(ICompanyExecutionContext context,Guid idPerson);
        Task<bool> UpdatePersonAddressEmty(ICompanyExecutionContext context);
    }
}
