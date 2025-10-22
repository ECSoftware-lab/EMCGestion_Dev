using EMC.BuildingBlocks.Context;

namespace EMC.Application.AppService.Strategies
{
    public interface IPersonStrategyResolver
    {
        IPersonCreationStrategy ResolveCreateKindPerson(ICompanyExecutionContext context); 
    }
}
