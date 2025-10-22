using EMC.BuildingBlocks.Repository;

namespace EMC.Domain.Entity
{
    public class User : BaseDomain, IEntityWithId<Guid>
    {
        public Guid Id { get; set; }
        public int PIN { get; set; }
        public string Email { get; set; } = null!; 
        public ICollection<CompanyUser> CompanyUsers { get; set; } = new HashSet<CompanyUser>();
    }

}
