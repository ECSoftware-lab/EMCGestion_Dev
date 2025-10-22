using EMC.BuildingBlocks.Repository;
using EMC.Domain.Entity.SubsidiaryEntity;

namespace EMC.Domain.Entity
{
    public class Company: BaseDomain, IEntityWithId<Guid>
    {
        public Guid Id { get; set; }
        public int CompanyNumber { get; set; }  
       
        public string Name { get; set; }
        public string? DeleteBy { get; set; }

        public ICollection<CompanyUser> CompanyUsers { get; set; } = new HashSet<CompanyUser>();
        public ICollection<CompanyPerson> CompanyPersons { get; set; } = new HashSet<CompanyPerson>();
        public ICollection<Subsidiary> Subsidiaries { get; set; }=   new HashSet<Subsidiary>();
        public ICollection<CompanyConfiguration> CompanyConfigurations { get; set; } = new HashSet<CompanyConfiguration>();
        public ICollection<CompanyPersonType> CompanyPersonTypes { get; set; } = new HashSet<CompanyPersonType>();
        public ICollection<CompanyPersonAttribute> CompanyPersonAttributes { get; set; } = new HashSet<CompanyPersonAttribute>();
        
    }
}
