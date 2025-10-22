using EMC.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EMC.Infrastructure.Configuration
{
    public class CompanyPersonConfiguration : IEntityTypeConfiguration<CompanyPerson>
    {
        public void Configure(EntityTypeBuilder<CompanyPerson> builder)
        {
            builder.ToTable("company_person");

            builder.Property(e => e.Id).HasColumnName("id");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.CreateBy).HasColumnName("create_By").IsRequired();
            builder.Property(e => e.CreateDate).HasColumnName("create_date").IsRequired();
            builder.Property(e => e.Status).HasColumnName("status"); ;

            builder.Property(e => e.ModifieBy).HasColumnName("modifie_By");
            builder.Property(e => e.ModifieDate).HasColumnName("modifie_date");



            builder.Property(e => e.CompanyId).HasColumnName("companyId").IsRequired();
            builder.Property(e => e.PersonId).HasColumnName("personId").IsRequired();

            builder.HasIndex(e => new { e.CompanyId, e.PersonId }).IsUnique()
         .HasDatabaseName("idx_companyId_personId");


            builder.HasOne(d => d.Company)
                  .WithMany(p => p.CompanyPersons)
                  .HasForeignKey(d => d.CompanyId)
                  .HasPrincipalKey(e => e.Id)
                  .OnDelete(DeleteBehavior.Restrict)
                  .HasConstraintName("fk_company_person_company");

            builder.HasOne(d => d.Person)
               .WithMany(p => p.CompanyPersons)
               .HasForeignKey(d => d.PersonId)
               .HasPrincipalKey(e => e.Id)
               .OnDelete(DeleteBehavior.Restrict)
               .HasConstraintName("fk_company_person_person");
        }
    }
}
