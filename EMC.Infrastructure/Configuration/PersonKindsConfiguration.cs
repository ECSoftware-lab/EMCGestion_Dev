using EMC.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EMC.Infrastructure.Configuration
{
    public class PersonKindsConfiguration : IEntityTypeConfiguration<PersonKinds>
    {
        public void Configure(EntityTypeBuilder<PersonKinds> builder)
        {
            builder.ToTable("person_kinds");
            builder.Property(e => e.Id).HasColumnName("id");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.CompanyPersonId).HasColumnName("personId").IsRequired();
            builder.Property(e => e.CompanyPersonTypeId).HasColumnName("company_person_type_Id").IsRequired();
            builder.Property(e => e.PIN).HasColumnName("PIN").IsRequired(false).HasMaxLength(10);

            builder.Property(e => e.Status).HasColumnName("status");


            builder.HasOne(pe => pe.CompanyPerson)
                .WithMany(p => p.Kinds)
                .HasForeignKey(pe => pe.CompanyPersonId)
                .HasPrincipalKey(e => e.Id)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_person_kinds_person");

            builder.HasOne(pe => pe.CompanyPersonType)
           .WithMany(p => p.PersonKinds)
           .HasForeignKey(pe => pe.CompanyPersonTypeId)
           .HasPrincipalKey(e => e.Id)
           .OnDelete(DeleteBehavior.Restrict)
           .HasConstraintName("fk_person_kinds_company_person_type");

            // Índice doble para evitar que una persona tenga el mismo tipo  
            builder.HasIndex(pe => new { pe.CompanyPersonId, pe.CompanyPersonTypeId }).HasDatabaseName("idx_person_kinds_company_unique").IsUnique();
        }
    }
}
