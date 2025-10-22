using EMC.BuildingBlocks.Repository;

namespace EMC.Domain.Entity
{
    public class PersonType : IEntityWithId<int>
    { 
        public int Id { get; set; }
        public string Type { get; set; }
        public ICollection<CompanyPersonType> CompanyPersonTypes { get; set; } = new HashSet<CompanyPersonType>();
    }
}
