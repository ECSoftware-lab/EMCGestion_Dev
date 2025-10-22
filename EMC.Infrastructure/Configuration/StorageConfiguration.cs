using EMC.Domain.Entity.StockEntity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EMC.Infrastructure.Configuration
{
    public class StorageConfiguration : IEntityTypeConfiguration<Storage>
    {
        public void Configure(EntityTypeBuilder<Storage> builder)
        {
            builder.ToTable("storage");

            builder.Property(e => e.Id).HasColumnName("id");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.CreateBy).HasColumnName("create_By").IsRequired();
            builder.Property(e => e.CreateDate).HasColumnName("create_date").IsRequired();
            builder.Property(e => e.Status).HasColumnName("status"); ;
            builder.Property(e => e.CompanyId).HasColumnName("company_id").IsRequired();


            builder.Property(e => e.IsLocked)
         .HasColumnName("is_locked")
         .HasDefaultValue(false);

            builder.Property(e => e.SubsidiaryId)
             .HasColumnName("subsidiary_id");

            builder.Property(e => e.StorageNameId)
            .HasColumnName("storage_name_id");
            ;

            builder
           .HasIndex(p => new { p.SubsidiaryId, p.StorageNameId })
           .HasDatabaseName("idx_sn_subsidiaryId_name")
           .IsUnique();

            builder.HasOne(x => x.Subsidiary)
                   .WithMany(e => e.Storages)
                   .HasForeignKey(e => e.SubsidiaryId)
                   .HasPrincipalKey(e => e.Id)
         .HasConstraintName("fk_storage_subsidiary");

            builder.HasOne(x => x.StorageName)
                .WithMany(e => e.Storages)
                .HasForeignKey(e => e.StorageNameId)
                .HasPrincipalKey(e => e.Id)
      .HasConstraintName("fk_storage_storage_name");

        }
    }
}
