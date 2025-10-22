using EMC.BuildingBlocks.Repository;

namespace EMC.Domain.Entity
{
    public class CompanyConfiguration: BaseDomain, IEntityWithId<Guid>
    {
        public Guid Id { get; set; }
        public string Clave { get; set; }
        public string Value { get; set; }
        public Guid CompanyId { get; set; }
        public Company Company { get; set; }
    }
}
