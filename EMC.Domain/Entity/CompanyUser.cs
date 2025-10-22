using EMC.BuildingBlocks.Repository;

namespace EMC.Domain.Entity
{
    public class CompanyUser : BaseDomain, IEntityWithId<Guid>
    {
        public Guid Id { get; set; }
        public Guid CompanyId { get; set; }
        public Guid UserId { get; set; }

        public string PasswordHash { get; set; } = null!;
        public bool EmailConfirmed { get; set; }

        public User User { get; set; } = null!;
        public Company Company { get; set; } = null!;
        public ICollection<UserPersonLink> CompanyUserPersonLinks { get; set; } = new HashSet<UserPersonLink>();

        public ICollection<CompanyUserRole> Roles { get; set; } = new HashSet<CompanyUserRole>();
        public ICollection<RefreshToken> RefreshTokens { get; set; } = new HashSet<RefreshToken>();
        public ICollection<EmailConfirmation> EmailConfirmations { get; set; } = new HashSet<EmailConfirmation>();
        public ICollection<UserPasswordReset> UserPasswordResets { get; set; } = new HashSet<UserPasswordReset>();
        
    }

}
