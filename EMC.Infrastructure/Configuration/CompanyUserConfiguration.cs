using EMC.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EMC.Infrastructure.Configuration
{
    public class CompanyUserConfiguration : IEntityTypeConfiguration<CompanyUser>
    {
        public void Configure(EntityTypeBuilder<CompanyUser> builder)
        {
            builder.ToTable("company_user");

            builder.Property(e => e.Id).HasColumnName("id");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.CompanyId).HasColumnName("companyId").IsRequired();
            builder.Property(e => e.UserId).HasColumnName("userId").IsRequired();
            builder.Property(e => e.PasswordHash).HasColumnName("password_hash").IsRequired();
            builder.Property(e => e.EmailConfirmed).HasColumnName("email_confirmed");

            builder.Property(e => e.CreateBy).HasColumnName("create_By").IsRequired();
            builder.Property(e => e.CreateDate).HasColumnName("create_date").IsRequired();
            builder.Property(e => e.Status).HasColumnName("status"); ;

            builder.Property(e => e.ModifieBy).HasColumnName("modifie_By");
            builder.Property(e => e.ModifieDate).HasColumnName("modifie_date");



            builder.HasOne(x => x.Company)
                    .WithMany(e => e.CompanyUsers)
                    .HasForeignKey(e => e.CompanyId)
                    .HasPrincipalKey(e => e.Id)
          .HasConstraintName("fk_company_user_company");

            builder.HasOne(x => x.User)
                  .WithMany(e => e.CompanyUsers)
                  .HasForeignKey(e => e.UserId)
                  .HasPrincipalKey(e => e.Id)
        .HasConstraintName("fk_company_user_user");

            builder.HasIndex(e => new { e.CompanyId, e.UserId }).HasDatabaseName("Idx_company_user_user_unique").IsUnique();

        }
    }
}
