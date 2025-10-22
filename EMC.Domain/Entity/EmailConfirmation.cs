using EMC.BuildingBlocks.Repository;

namespace EMC.Domain.Entity
{
    public class EmailConfirmation : IEntityWithId<Guid>
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid CompanyUserId { get; set; }
        public string Token { get; set; } = null!;
        public DateTime Expiration { get; set; } = DateTime.UtcNow.AddHours(24);
        public bool IsUsed { get; set; } = false;

        public CompanyUser CompanyUser { get; set; } = null!;
    }

}
