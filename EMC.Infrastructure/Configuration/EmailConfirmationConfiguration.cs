using EMC.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EMC.Infrastructure.Configuration
{
    public class EmailConfirmationConfiguration : IEntityTypeConfiguration<EmailConfirmation>
    {
        public void Configure(EntityTypeBuilder<EmailConfirmation> builder)
        {
            builder.ToTable("email_confirmation");

            builder.Property(e => e.Id).HasColumnName("id");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.CompanyUserId).HasColumnName("companyUserId").IsRequired();
            builder.Property(e => e.Token).HasColumnName("TOKEN").IsRequired();
            builder.Property(e => e.Expiration).HasColumnName("expiration"); ;

            builder.Property(e => e.IsUsed).HasColumnName("is_used");


            builder.HasIndex(e => e.CompanyUserId)
         .HasDatabaseName("idx_email_confirmation");


            builder.HasOne(d => d.CompanyUser)
                  .WithMany(p => p.EmailConfirmations)
                  .HasForeignKey(d => d.CompanyUserId)
                  .HasPrincipalKey(e => e.Id)
                  .OnDelete(DeleteBehavior.Restrict)
                  .HasConstraintName("fk_email_confirmation_company_user");

        }
    }
}
