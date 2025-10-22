using EMC.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EMC.Infrastructure.Configuration
{
    public class UserPasswordResetConfiguration : IEntityTypeConfiguration<UserPasswordReset>
    {
        public void Configure(EntityTypeBuilder<UserPasswordReset> builder)
        {

            builder.ToTable("user_password_reset");

            builder.Property(e => e.Id).HasColumnName("id");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.CompanyUserId).HasColumnName("companyUserId").IsRequired();
            builder.Property(e => e.Token).HasColumnName("TOKEN").IsRequired();
            builder.Property(e => e.Expiration).HasColumnName("expiration"); ;

            builder.Property(e => e.Used).HasColumnName("used");

            builder.HasOne(d => d.CompanyUser)
               .WithMany(p => p.UserPasswordResets)
               .HasForeignKey(d => d.CompanyUserId)
               .HasPrincipalKey(e => e.Id)
               .OnDelete(DeleteBehavior.Restrict)
               .HasConstraintName("fk_user_password_reset");

        }
    }
}
