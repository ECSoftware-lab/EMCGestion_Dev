using EMC.BuildingBlocks.Repository;

namespace EMC.Domain.Entity
{
    public class Person : BaseDomain, IEntityWithId<Guid>
    {
        public Guid Id { get; set; } 
        public string DNI { get; set; } = null!;
        public ICollection<CompanyPerson> CompanyPersons { get; set; } = new List<CompanyPerson>();
       
    }
}
