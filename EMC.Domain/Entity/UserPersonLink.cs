using EMC.BuildingBlocks.Repository;

namespace EMC.Domain.Entity
{
    public class UserPersonLink : BaseDomain, IEntityWithId<Guid>
    {
        public Guid Id { get; set; }
        public Guid CompanyUserId { get; set; }
        public Guid CompanyPersonId { get; set; }

        public CompanyUser CompanyUser { get; set; } = null!;
        public CompanyPerson CompanyPerson { get; set; } = null!;
    }
}
