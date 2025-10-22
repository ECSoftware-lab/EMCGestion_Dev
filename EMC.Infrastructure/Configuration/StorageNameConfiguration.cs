using EMC.Domain.Entity.StockEntity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EMC.Infrastructure.Configuration
{
    public class StorageNameConfiguration : IEntityTypeConfiguration<StorageName>
    {
        public void Configure(EntityTypeBuilder<StorageName> builder)
        {
            builder.ToTable("storage_name");


            builder.Property(e => e.Id).HasColumnName("id");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.CreateBy).HasColumnName("create_By").IsRequired();
            builder.Property(e => e.CreateDate).HasColumnName("create_date").IsRequired();
            builder.Property(e => e.Status).HasColumnName("status"); ;
            builder.Property(e => e.CompanyId).HasColumnName("company_id").IsRequired();

            builder.Property(e => e.Name)
             .HasColumnName("name")
             .HasMaxLength(50);

            builder.HasIndex(e => new { e.CompanyId, e.Name }).HasDatabaseName("idx_storage_name_name").IsUnique();

        }
    }
}
