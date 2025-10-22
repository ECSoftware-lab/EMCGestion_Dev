using EMC.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EMC.Infrastructure.Configuration
{
    public class CompanyPersonAttributeValueConfiguration : IEntityTypeConfiguration<CompanyPersonAttributeValue>
    {
        public void Configure(EntityTypeBuilder<CompanyPersonAttributeValue> builder)
        {
            builder.ToTable("company_person_attribute_value");
            builder.Property(e => e.Id)
                .HasColumnName("id");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.CompanyPersonId).HasColumnName("companyPersonId");
            builder.Property(e => e.AttributeDefinitionId).HasColumnName("attributeDefinitionId");
            builder.Property(e => e.Value).HasColumnName("value");

            //builder.Property(e => e.CreateBy).HasColumnName("create_By").IsRequired();
            //builder.Property(e => e.CreateDate).HasColumnName("create_date").IsRequired();
            //builder.Property(e => e.ModifieBy).HasColumnName("modifie_By");
            //builder.Property(e => e.ModifieDate).HasColumnName("modifie_date");
            //builder.Property(e => e.Status).HasColumnName("status");

            //builder.Property(e => e.CompanyPersonId).HasColumnName("companyPersonId").IsRequired();
            //builder.Property(e => e.AddressId).HasColumnName("address_id");
            //builder.Property(e => e.Favorite).HasColumnName("favorite");
            //builder.Property(e => e.IsRegister).HasColumnName("is_register");


            builder.HasIndex(e => new { e.CompanyPersonId, e.AttributeDefinitionId }).IsUnique(false)
 .HasDatabaseName("idx_company_person_attribute_value");


            builder.HasOne(d => d.CompanyPerson)
                  .WithMany(p => p.PersonAttributes)
                  .HasForeignKey(d => d.CompanyPersonId)
                  .HasPrincipalKey(e => e.Id)
                  .OnDelete(DeleteBehavior.Restrict)
                  .HasConstraintName("fk_company_person_attribute_value_company_person");

            builder.HasOne(d => d.AttributeDefinition)
                  .WithMany(p => p.PersonAttributes)
                  .HasForeignKey(d => d.AttributeDefinitionId)
                  .HasPrincipalKey(e => e.Id)
                  .OnDelete(DeleteBehavior.Restrict)
                  .HasConstraintName("fk_company_person_attribute_value_CompanyPersonAttribute");
        }
    }
}
