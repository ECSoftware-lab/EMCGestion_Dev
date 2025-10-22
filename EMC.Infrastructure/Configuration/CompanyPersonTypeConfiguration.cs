using EMC.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EMC.Infrastructure.Configuration
{
    public class CompanyPersonTypeConfiguration : IEntityTypeConfiguration<CompanyPersonType>
    {
        public void Configure(EntityTypeBuilder<CompanyPersonType> builder)
        {
            builder.ToTable("company_person_type");

            builder.Property(e => e.Id)
              .HasColumnName("id");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.CompanyId).HasColumnName("companyId").IsRequired();
            builder.Property(e => e.PersonTypeId).HasColumnName("person_type_id").IsRequired();
            builder.Property(e => e.Status).HasColumnName("status");
             
            builder.HasOne(x => x.Company)
                    .WithMany(e => e.CompanyPersonTypes)
                    .HasForeignKey(e => e.CompanyId)
                    .HasPrincipalKey(e => e.Id)
          .HasConstraintName("fk_company_person_type_company");

            builder.HasOne(x => x.PersonType)
                  .WithMany(e => e.CompanyPersonTypes)
                  .HasForeignKey(e => e.PersonTypeId)
                  .HasPrincipalKey(e => e.Id)
        .HasConstraintName("fk_company_person_type_person_type");

            builder.HasIndex(e => new { e.CompanyId, e.PersonTypeId }).HasDatabaseName("Idx_company_person_type_unique").IsUnique();

        }
    }
}
