using EMC.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EMC.Infrastructure.Configuration
{
    public class ConfigurationCompanyConfiguration : IEntityTypeConfiguration<CompanyConfiguration>
    {
        public void Configure(EntityTypeBuilder<CompanyConfiguration> builder)
        {
            builder.ToTable("company_configuration");
            builder.Property(e => e.Id).HasColumnName("id");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Clave).HasColumnName("clave").IsRequired();
            builder.Property(e => e.Value).HasColumnName("value").IsRequired();
            builder.Property(e => e.CompanyId).HasColumnName("companyId").IsRequired();



            builder.Property(e => e.CreateBy).HasColumnName("create_By").IsRequired();
            builder.Property(e => e.CreateDate).HasColumnName("create_date").IsRequired();
            builder.Property(e => e.Status).HasColumnName("status"); ;

            builder.Property(e => e.ModifieBy).HasColumnName("modifie_By");
            builder.Property(e => e.ModifieDate).HasColumnName("modifie_date");


            builder.HasIndex(e => new { e.CompanyId, e.Clave }).IsUnique(false)
         .HasDatabaseName("idx_company_configuration");


            builder.HasOne(d => d.Company)
                  .WithMany(p => p.CompanyConfigurations)
                  .HasForeignKey(d => d.CompanyId)
                  .HasPrincipalKey(e => e.Id)
                  .OnDelete(DeleteBehavior.Restrict)
                  .HasConstraintName("fk_company_company_configuration");
        }
    }
}
