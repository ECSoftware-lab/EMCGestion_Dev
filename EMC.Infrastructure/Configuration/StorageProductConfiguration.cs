using EMC.Domain.Entity.StockEntity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EMC.Infrastructure.Configuration
{
    public class StorageProductConfiguration : IEntityTypeConfiguration<StorageProduct>
    {
        public void Configure(EntityTypeBuilder<StorageProduct> builder)
        {
            builder.ToTable("storage_product");

            // Configuración de la clave primaria
            builder.Property(e => e.Id)
                .HasColumnName("id");


            builder.Property(e => e.ProductId).HasColumnName("product_id");

            builder.Property(e => e.StorageId).HasColumnName("storage_id");


            builder.HasIndex(e => e.ProductId).HasDatabaseName("idx_storage_product_product_id");
            builder.HasIndex(e => e.StorageId).HasDatabaseName("idx_storage_product_storage_id");

            builder
         .HasIndex(p => new { p.StorageId, p.ProductId }).HasDatabaseName("idx_storage_product_unique")
         .IsUnique();

            builder.Property(e => e.TotalEntered)
                 .HasColumnName("total_entered")
                 .HasColumnType("numeric(30,6)");

            builder.Property(e => e.TotalUsed)
                .HasColumnName("total_used")
                .HasColumnType("numeric(30,6)");



            builder.Property(e => e.Reserved)
                            .HasColumnName("reserved")
                            .HasColumnType("numeric(30,6)");

            builder.Property(e => e.CurrentStock)
                            .HasColumnName("current_Stock")
                            .HasColumnType("numeric(30,6)");

            builder.Property(e => e.IsLocked)
           .HasColumnName("is_locked")
           .HasDefaultValue(true);



            builder.HasOne(d => d.Storage)
                .WithMany(p => p.StorageProducts)
                .HasForeignKey(d => d.StorageId)
                .HasPrincipalKey(e => e.Id)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_storage_product_storage");

            //builder.HasOne(d => d.Product)
            //  .WithMany(p => p.StorageProducts)
            //  .HasForeignKey(d => d.ProductId)
            //   .HasPrincipalKey(e => e.Id)
            //  .OnDelete(DeleteBehavior.Restrict)
            //  .HasConstraintName("fk_storage_product_product");

            //builder.HasOne(d => d.StorageName)
            //  .WithMany(p => p.StorageProducts)
            //  .HasForeignKey(d => d.StorageNameId)
            //   .HasPrincipalKey(e => e.Id)
            //  .OnDelete(DeleteBehavior.Restrict)
            //  .HasConstraintName("fk_storage_product_storage_name");


        }
    }
}
