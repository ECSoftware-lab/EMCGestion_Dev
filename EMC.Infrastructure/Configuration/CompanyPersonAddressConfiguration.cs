using EMC.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EMC.Infrastructure.Configuration
{
    public class CompanyPersonAddressConfiguration : IEntityTypeConfiguration<CompanyPersonAddress>
    {
        public void Configure(EntityTypeBuilder<CompanyPersonAddress> builder)
        {
            builder.ToTable("company_person_address");
            builder.Property(e => e.Id)
                .HasColumnName("id");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.CreateBy).HasColumnName("create_By").IsRequired();
            builder.Property(e => e.CreateDate).HasColumnName("create_date").IsRequired();
            builder.Property(e => e.ModifieBy).HasColumnName("modifie_By");
            builder.Property(e => e.ModifieDate).HasColumnName("modifie_date");
            builder.Property(e => e.Status).HasColumnName("status");  

            builder.Property(e => e.CompanyPersonId).HasColumnName("companyPersonId").IsRequired();
            builder.Property(e => e.AddressId).HasColumnName("address_id");
            builder.Property(e => e.Favorite).HasColumnName("favorite");
            builder.Property(e => e.IsRegister).HasColumnName("is_register");
             

            builder.HasIndex(e =>e.CompanyPersonId).IsUnique(false)
 .HasDatabaseName("idx_company_person_address");


            builder.HasOne(d => d.CompanyPerson)
                  .WithMany(p => p.PersonAddress)
                  .HasForeignKey(d => d.CompanyPersonId)
                  .HasPrincipalKey(e => e.Id)
                  .OnDelete(DeleteBehavior.Restrict)
                  .HasConstraintName("fk_person_address_person");
        }
    }
}
