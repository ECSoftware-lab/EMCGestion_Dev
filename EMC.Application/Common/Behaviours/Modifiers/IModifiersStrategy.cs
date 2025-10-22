namespace EMC.Application.Common.Behaviours.Modifiers
{
    //patron strategy 
    public enum TypeModifiersEnum
    {
        Descuento,
        Incremento
    }
    public interface IModifiersStrategy
    {
        decimal Apply(decimal subtotal);
    }

    public class DiscountByAmount : IModifiersStrategy
    {
        private readonly decimal _valor;

        public DiscountByAmount(decimal valor) => _valor = valor;

        public decimal Apply(decimal subtotal) => subtotal - _valor;
    }

    public class DiscountByPercentage : IModifiersStrategy
    {
        private readonly decimal _porcentaje;

        public DiscountByPercentage(decimal porcentaje) => _porcentaje = porcentaje;

        public decimal Apply(decimal subtotal) => subtotal * (1 - _porcentaje / 100m);
    }

    public class SurchargeByAmount : IModifiersStrategy
    {
        private readonly decimal _valor;

        public SurchargeByAmount(decimal valor) => _valor = valor;

        public decimal Apply(decimal subtotal) => subtotal + _valor;
    }

    public class SurchargeByPercentage : IModifiersStrategy
    {
        private readonly decimal _porcentaje;

        public SurchargeByPercentage(decimal porcentaje) => _porcentaje = porcentaje;

        public decimal Apply(decimal subtotal) => subtotal * (1 + _porcentaje / 100m);
    }
}
