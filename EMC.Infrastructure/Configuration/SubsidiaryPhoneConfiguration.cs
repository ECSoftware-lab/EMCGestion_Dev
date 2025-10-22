using EMC.Domain.Entity.SubsidiaryEntity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EMC.Infrastructure.Configuration
{
    public class SubsidiaryPhoneConfiguration : IEntityTypeConfiguration<SubsidiaryPhone>
    {
        public void Configure(EntityTypeBuilder<SubsidiaryPhone> builder)
        {
            builder.ToTable("subsidiary_phone");

            builder.Property(e => e.Id)
               .HasColumnName("id");
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Favorite)
               .HasColumnName("favorite");
            builder.Property(e => e.IsValid)
              .HasColumnName("is_valid");


            builder.HasOne(x => x.Phone)
                   .WithMany(e => e.SubsidiaryPhone)
                   .HasForeignKey(e => e.PhoneId)
                   .HasPrincipalKey(e => e.Id)
         .HasConstraintName("fk_subsidiary_phone_phone");

            builder.HasOne(x => x.Subsidiary)
                    .WithMany(e => e.SubsidiaryPhones)
                    .HasForeignKey(e => e.SubsidiaryId)
                    .HasPrincipalKey(e => e.Id)
          .HasConstraintName("fk_subsidiary_phone_subsidiary");

            builder.HasIndex(e => new { e.SubsidiaryId, e.PhoneId }).HasDatabaseName("idx_sp_subsidiaryId_phoneId").IsUnique();

        }
    }
}
