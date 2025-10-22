using EMC.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EMC.Infrastructure.Configuration
{
    public class CompanyPersonAttributeConfiguration : IEntityTypeConfiguration<CompanyPersonAttribute>
    {
        public void Configure(EntityTypeBuilder<CompanyPersonAttribute> builder)
        {
            builder.ToTable("company_person_attribute");
            builder.Property(e => e.Id)
                .HasColumnName("id");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Key).HasColumnName("key");
            builder.Property(e => e.Label).HasColumnName("label");
            builder.Property(e => e.Type).HasColumnName("type");
            builder.Property(e => e.CompanyId).HasColumnName("companyId");
            builder.Property(e => e.IsRequired).HasColumnName("is_required");

            //builder.Property(e => e.CreateBy).HasColumnName("create_By").IsRequired();
            //builder.Property(e => e.CreateDate).HasColumnName("create_date").IsRequired();
            //builder.Property(e => e.ModifieBy).HasColumnName("modifie_By");
            //builder.Property(e => e.ModifieDate).HasColumnName("modifie_date");
            //builder.Property(e => e.Status).HasColumnName("status");

            //builder.Property(e => e.CompanyPersonId).HasColumnName("companyPersonId").IsRequired();
            //builder.Property(e => e.AddressId).HasColumnName("address_id");
            //builder.Property(e => e.Favorite).HasColumnName("favorite");
            //builder.Property(e => e.IsRegister).HasColumnName("is_register");


            builder.HasIndex(e => e.CompanyId).IsUnique(false)
 .HasDatabaseName("idx_company_person_attribute");


            builder.HasOne(d => d.Company)
                  .WithMany(p => p.CompanyPersonAttributes)
                  .HasForeignKey(d => d.CompanyId)
                  .HasPrincipalKey(e => e.Id)
                  .OnDelete(DeleteBehavior.Restrict)
                  .HasConstraintName("fk_company_company_person_attribute");
        }
    }
}
