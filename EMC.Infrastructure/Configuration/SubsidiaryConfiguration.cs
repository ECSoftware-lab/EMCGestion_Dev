using EMC.Domain.Entity.SubsidiaryEntity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EMC.Infrastructure.Configuration
{
    public class SubsidiaryConfiguration : IEntityTypeConfiguration<Subsidiary>
    {
        public void Configure(EntityTypeBuilder<Subsidiary> builder)
        {
            builder.ToTable("subsidiary");

            builder.Property(e => e.Id).HasColumnName("id");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.CreateBy).HasColumnName("create_By").IsRequired();
            builder.Property(e => e.CreateDate).HasColumnName("create_date").IsRequired();
            builder.Property(e => e.Status).HasColumnName("status"); ;
            builder.Property(e => e.CompanyId).HasColumnName("company_id").IsRequired();

            builder.Property(e => e.ModifieBy).HasColumnName("modifie_By");
            builder.Property(e => e.ModifieDate).HasColumnName("modifie_date"); ;
          

            builder.Property(e => e.Name)
                        .IsRequired()
                        .HasColumnName("name")
                        .HasMaxLength(20);

            builder.HasIndex(e => new { e.Name, e.CompanyId }).IsUnique()
         .HasDatabaseName("idx_subsidiary_name");


            builder.HasOne(d => d.Company)
                  .WithMany(p => p.Subsidiaries)
                  .HasForeignKey(d => d.CompanyId)
                  .HasPrincipalKey(e => e.Id)
                  .OnDelete(DeleteBehavior.Restrict)
                  .HasConstraintName("fk_company_subsidiary");



        }
    }
}
