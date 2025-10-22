using EMC.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EMC.Infrastructure.Configuration
{
    public class CompanyPersonEmailConfiguration : IEntityTypeConfiguration<CompanyPersonEmail>
    {
        public void Configure(EntityTypeBuilder<CompanyPersonEmail> builder)
        {


            builder.ToTable("person_email");

            builder.Property(e => e.Id)
               .HasColumnName("id");
            builder.HasKey(e => e.Id);

            //builder.Property(e => e.CreateBy).HasColumnName("create_By").IsRequired();
            //builder.Property(e => e.CreateDate).HasColumnName("create_date").IsRequired();
            //builder.Property(e => e.State).HasColumnName("status"); ;
            //builder.Property(e => e.CompanyId).HasColumnName("company_id").IsRequired();

            //builder.Property(e => e.ModifieBy).HasColumnName("modifie_By");
            //builder.Property(e => e.ModifieDate).HasColumnName("modifie_date"); ;
            //builder.Property(e => e.DeleteBy).HasColumnName("delete_By");

            builder.Property(e => e.Favorite).HasColumnName("favorite").IsRequired();
            builder.Property(e => e.IsValid).HasColumnName("is_valid").IsRequired();
            builder.Property(e => e.IsRegister).HasColumnName("is_register").IsRequired();
            builder.Property(e => e.CompanyPersonId).HasColumnName("personId");
            builder.Property(e => e.EmailId).HasColumnName("email_id");
            builder.Property(e => e.EmailId).HasColumnName("status");
            // Relación uno a uno con Person

            builder.HasOne(d => d.CompanyPerson)
                 .WithMany(p => p.PersonEmails)
                 .HasForeignKey(d => d.CompanyPersonId)
                 .HasPrincipalKey(e => e.Id)
                 .OnDelete(DeleteBehavior.Restrict)
                 .HasConstraintName("fk_person_email_person");

            builder.HasOne(d => d.Email)
                  .WithMany(p => p.CompanyPersonEmails)
                  .HasForeignKey(d => d.EmailId)
                  .HasPrincipalKey(e => e.Id)
                  .OnDelete(DeleteBehavior.Restrict)
                  .HasConstraintName("fk_person_email_emails");
             
             

            // Índice doble para evitar que una persona tenga el mismo correo electrónico más de una vez
            builder.HasIndex(pe => new { pe.CompanyPersonId, pe.EmailId }).HasDatabaseName("idx_personid_emailid").IsUnique();
        }
    }
}
