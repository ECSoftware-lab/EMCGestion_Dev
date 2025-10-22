using EMC.BuildingBlocks.Repository;

namespace EMC.Domain.Entity
{
    public class CompanyPersonAttribute:IEntityWithId<Guid>
    {
        public Guid Id { get; set; }
        public Guid CompanyId { get; set; }
        public string Key { get; set; } = null!; // ejemplo: "FirstName", "CellPhone", "Address"
        public string Label { get; set; } = null!; // texto visible en UI, ej: "Nombre", "Teléfono celular"
        public string Type { get; set; } = "string"; // string, date, number, email, etc.
        public bool IsRequired { get; set; } = false;

        public Company Company { get; set; } = null!;
        public ICollection<CompanyPersonAttributeValue> PersonAttributes { get; set; } = new HashSet<CompanyPersonAttributeValue>();
        

    }
}
