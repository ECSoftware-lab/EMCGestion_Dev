using EMC.BuildingBlocks.Repository;

namespace EMC.Domain.Entity
{
    public class UserPasswordReset:  IEntityWithId<Guid>
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid CompanyUserId { get; set; }
        public string Token { get; set; } = null!;
        public DateTime Expiration { get; set; }
        public bool Used { get; set; } = false;

        public CompanyUser CompanyUser { get; set; } = null!;
    }

}
