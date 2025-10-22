using EMC.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMC.Infrastructure.Configuration
{
    public class CompanyUserRoleConfiguration : IEntityTypeConfiguration<CompanyUserRole>
    {
        public void Configure(EntityTypeBuilder<CompanyUserRole> builder)
        {
            builder.ToTable("company_user_role");

            builder.Property(e => e.Id).HasColumnName("id");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.CompanyUserId).HasColumnName("companyUserId").IsRequired();
            builder.Property(e => e.RoleId).HasColumnName("roleId").IsRequired(); 

            builder.Property(e => e.CreateBy).HasColumnName("create_By").IsRequired();
            builder.Property(e => e.CreateDate).HasColumnName("create_date").IsRequired();
            builder.Property(e => e.Status).HasColumnName("status"); ;

            builder.Property(e => e.ModifieBy).HasColumnName("modifie_By");
            builder.Property(e => e.ModifieDate).HasColumnName("modifie_date");



            builder.HasOne(x => x.CompanyUser)
                    .WithMany(e => e.Roles)
                    .HasForeignKey(e => e.CompanyUserId)
                    .HasPrincipalKey(e => e.Id)
          .HasConstraintName("fk_company_user_role_company_user");

            builder.HasOne(x => x.Role)
                  .WithMany(e => e.CompanyUserRoles)
                  .HasForeignKey(e => e.RoleId)
                  .HasPrincipalKey(e => e.Id)
        .HasConstraintName("fk_company_user_user");

            builder.HasIndex(e => new { e.CompanyUserId, e.RoleId }).HasDatabaseName("Idx_ccompany_user_role_company_user").IsUnique();
        }
    }
}
