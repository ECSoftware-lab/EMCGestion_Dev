using EMC.Domain.Entity.SubsidiaryEntity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EMC.Infrastructure.Configuration
{
    public class SubsidiaryEmailConfiguration : IEntityTypeConfiguration<SubsidiaryEmail>
    {
        public void Configure(EntityTypeBuilder<SubsidiaryEmail> builder)
        {
            builder.ToTable("subsidiary_email");

            builder.Property(e => e.Id)
                .HasColumnName("id");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Favorite)
               .HasColumnName("favorite");
            builder.Property(e => e.IsValid)
              .HasColumnName("is_valid");

            builder.Property(e => e.EmailId)
              .HasColumnName("email_Id");
            builder.Property(e => e.SubsidiaryId)
              .HasColumnName("subsidiary_Id");

            builder.HasOne(x => x.Email)
            .WithMany(e => e.SubsidiariesEmails)
            .HasForeignKey(e => e.EmailId)
            .HasPrincipalKey(e => e.Id)
            .HasConstraintName("fk_subsidiary_email_email");

            builder.HasOne(x => x.Subsidiary)
            .WithMany(e => e.SubsidiaryEmails)
            .HasForeignKey(e => e.SubsidiaryId)
            .HasPrincipalKey(e => e.Id)
            .HasConstraintName("fk_subsidiary_email_subsidiary");

            builder.HasIndex(e => new { e.SubsidiaryId, e.EmailId })
            .HasDatabaseName("idx_se_subsidiaryId_emailId").IsUnique();

        }
    }
}
