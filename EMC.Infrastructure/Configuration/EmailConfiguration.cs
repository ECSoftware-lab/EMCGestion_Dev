using EMC.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EMC.Infrastructure.Configuration
{
    public class EmailConfiguration : IEntityTypeConfiguration<Email>
    {
        public void Configure(EntityTypeBuilder<Email> builder)
        {
            builder.ToTable("email");

            builder.Property(e => e.Id)
                .HasColumnName("IdEmail");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Domain)
                .IsRequired()
                .HasColumnName("domain")
                .HasMaxLength(100);
            builder.HasIndex(e => e.Domain);

            builder.Property(e => e.EmailName)
                .IsRequired()
                .HasColumnName("enailName")
                .HasMaxLength(500);
            builder.HasIndex(e => e.EmailName);

            builder.HasIndex(e => new { e.Domain, e.EmailName }).IsUnique();
        }
    }
}
