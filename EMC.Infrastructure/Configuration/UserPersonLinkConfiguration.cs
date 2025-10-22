using EMC.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EMC.Infrastructure.Configuration
{
    public class UserPersonLinkConfiguration : IEntityTypeConfiguration<UserPersonLink>
    {
        public void Configure(EntityTypeBuilder<UserPersonLink> builder)
        {
            builder.ToTable("user_person_link");

            builder.Property(e => e.Id).HasColumnName("id");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.CompanyUserId).HasColumnName("companyUserId").IsRequired();
            builder.Property(e => e.CompanyPersonId).HasColumnName("companyPersonId").IsRequired();
            builder.Property(e => e.CreateBy).HasColumnName("create_By").IsRequired();
            builder.Property(e => e.CreateDate).HasColumnName("create_date").IsRequired();
            builder.Property(e => e.Status).HasColumnName("status"); ;

            builder.Property(e => e.ModifieBy).HasColumnName("modifie_By");
            builder.Property(e => e.ModifieDate).HasColumnName("modifie_date");


            builder.HasOne(d => d.CompanyUser)
               .WithMany(p => p.CompanyUserPersonLinks)
               .HasForeignKey(d => d.CompanyUserId)
               .HasPrincipalKey(e => e.Id)
               .OnDelete(DeleteBehavior.Restrict)
               .HasConstraintName("fk_user_person_link_company_user");


            builder.HasOne(d => d.CompanyPerson)
               .WithMany(p => p.CreatedByUsers)
               .HasForeignKey(d => d.CompanyPersonId)
               .HasPrincipalKey(e => e.Id)
               .OnDelete(DeleteBehavior.Restrict)
               .HasConstraintName("fk_user_person_link_company_person");
        }
    }
}
