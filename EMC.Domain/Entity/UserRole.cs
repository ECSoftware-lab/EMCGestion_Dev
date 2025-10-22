using EMC.BuildingBlocks.Repository;

namespace EMC.Domain.Entity
{
    public class UserRole:  IEntityWithId<Guid>
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public ICollection<CompanyUserRole> CompanyUserRoles { get; set; } = new HashSet<CompanyUserRole>();

    }
}
