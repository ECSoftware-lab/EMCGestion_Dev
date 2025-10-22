namespace EMC.Application.Common.Behaviours.Modifiers
{
    public class ModifiersDto
    {
        private readonly IModifiersStrategy _strategy;

        public TypeModifiersEnum Tipo { get; }

        public ModifiersDto(TypeModifiersEnum tipo, IModifiersStrategy strategy)
        {
            Tipo = tipo;
            _strategy = strategy;
        }

        public decimal Aplicar(decimal subtotal) => _strategy.Apply(subtotal);
    }
}
