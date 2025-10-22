using EMC.BuildingBlocks.Repository;

namespace EMC.Domain.Entity
{
    public class RefreshToken:IEntityWithId<Guid>
    {
        public Guid Id { get; set; }
        public Guid CompanyUserId { get; set; }
        public string Token { get; set; } = null!;
        public DateTime Expires { get; set; }
        public bool Revoked { get; set; }
        public DateTime CreatedAt { get; set; }

        public CompanyUser CompanyUser { get; set; } = null!;
    }
}
