using EMC.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EMC.Infrastructure.Configuration
{
    public class CompanyPersonPhoneConfiguration : IEntityTypeConfiguration<CompanyPersonPhone>
    {
        public void Configure(EntityTypeBuilder<CompanyPersonPhone> builder)
        {


            builder.ToTable("person_phone");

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
            builder.Property(e => e.PhoneId).HasColumnName("phone_id");

            builder.HasOne(d => d.CompanyPerson)
           .WithMany(p => p.PersonPhones)
           .HasForeignKey(d => d.CompanyPersonId)
           .HasPrincipalKey(e => e.Id)
           .OnDelete(DeleteBehavior.Restrict)
           .HasConstraintName("fk_person_phone_phones");

            builder.HasOne(d => d.Phone)
                  .WithMany(p => p.CompanyPersonPhones)
                  .HasForeignKey(d => d.PhoneId)
                  .HasPrincipalKey(e => e.Id)
                  .OnDelete(DeleteBehavior.Restrict)
                  .HasConstraintName("fk_person_phone_persons");

             

            builder.HasIndex(pe => new { pe.CompanyPersonId, pe.PhoneId }).HasDatabaseName("idx_personid_phoneid").IsUnique();
        }
    }
}
