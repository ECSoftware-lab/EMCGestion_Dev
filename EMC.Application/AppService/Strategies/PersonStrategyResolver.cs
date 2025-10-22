using EMC.BuildingBlocks.Context;
using Microsoft.Extensions.DependencyInjection;

namespace EMC.Application.AppService.Strategies
{
    public class PersonStrategyResolver : IPersonStrategyResolver
    {
        private readonly IServiceProvider _provider;

        public PersonStrategyResolver(IServiceProvider provider)
        {
            _provider = provider;
        }

        public IPersonCreationStrategy ResolveCreateKindPerson(ICompanyExecutionContext context)
        {
            var logic = context.Configurations.GetValueOrDefault("Logica_Crear_Persona", "Logica1");
            return logic switch
            {
                "Logica1" => _provider.GetRequiredService<Logica1PersonCreationStrategy>(),
                "Logica2" => _provider.GetRequiredService<Logica2PersonCreationStrategy>(),
                _ => throw new NotSupportedException($"Estrategia de creación de persona no soportada: {logic}")
            };
        }

        
    }

}
