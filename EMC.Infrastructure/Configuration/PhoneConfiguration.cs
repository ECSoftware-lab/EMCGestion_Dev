using EMC.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EMC.Infrastructure.Configuration
{
    public class PhoneConfiguration : IEntityTypeConfiguration<Phone>
    {
        public void Configure(EntityTypeBuilder<Phone> builder)
        {
            builder.ToTable("phone");

            builder.Property(e => e.Id)
                .HasColumnName("idPhone");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Prefix)
                .IsRequired()
                .HasColumnName("prefix")
                .HasMaxLength(5);
            builder.HasIndex(e => e.Prefix).HasDatabaseName("idx_phone_prefix");
            builder.Property(e => e.Number)
                         .IsRequired()
                         .HasColumnName("number")
                         .HasMaxLength(20);
            builder.HasIndex(e => e.Number).HasDatabaseName("idx_phone_number");

            builder.HasIndex(e => new { e.Prefix, e.Number }).HasDatabaseName("idx_prefix_number").IsUnique();
        }
    }
}
