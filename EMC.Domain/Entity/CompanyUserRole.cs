using EMC.BuildingBlocks.Repository;

namespace EMC.Domain.Entity
{
    public class CompanyUserRole : BaseDomain, IEntityWithId<Guid>
    {
        public Guid Id { get; set; }
        public Guid CompanyUserId { get; set; }
        public Guid RoleId { get; set; }

        public CompanyUser CompanyUser { get; set; } = null!;
        public UserRole Role { get; set; } = null!;
    }
}
