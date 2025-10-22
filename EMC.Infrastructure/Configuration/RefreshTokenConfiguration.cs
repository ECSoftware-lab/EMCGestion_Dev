using EMC.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EMC.Infrastructure.Configuration
{
    public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.ToTable("refresh_token");
            builder.Property(e => e.Id).HasColumnName("id");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.CompanyUserId).HasColumnName("companyUserId").IsRequired();
            builder.Property(e => e.Token).HasColumnName("TOKEN").IsRequired();
            builder.Property(e => e.Expires).HasColumnName("expires"); ;

            builder.Property(e => e.Revoked).HasColumnName("revoked");
            builder.Property(e => e.CreatedAt).HasColumnName("createdAt");
            builder.HasOne(d => d.CompanyUser)
               .WithMany(p => p.RefreshTokens)
               .HasForeignKey(d => d.CompanyUserId)
               .HasPrincipalKey(e => e.Id)
               .OnDelete(DeleteBehavior.Restrict)
               .HasConstraintName("fk_refresh_token");

        }
    }
}
