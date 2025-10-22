using EMC.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EMC.Infrastructure.Configuration
{
    public class RetryQueueUserConfiguration : IEntityTypeConfiguration<RetryQueueUser>
    {
        public void Configure(EntityTypeBuilder<RetryQueueUser> builder)
        {
            builder.ToTable("retry_queue_user");

            builder.Property(e => e.Id)
                .HasColumnName("id");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.CompanyId)
                .IsRequired()
                .HasColumnName("company_id");

            builder.Property(e => e.json_data)
           .HasColumnName("json_data")
           .HasColumnType("text")  
           .IsRequired();

            builder.HasIndex(e => e.CompanyId)
                .HasDatabaseName("idx_retry_queue_user_companyid")
                .IsUnique(false);
             
        }
    }
}
