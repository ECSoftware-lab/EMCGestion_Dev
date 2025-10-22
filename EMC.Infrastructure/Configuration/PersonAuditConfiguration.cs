using EMC.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EMC.Infrastructure.Configuration
{
    internal class PersonAuditConfiguration : IEntityTypeConfiguration<PersonAudit>
    {
        public void Configure(EntityTypeBuilder<PersonAudit> builder)
        {
            builder.ToTable("person_audit");
            builder.Property(e => e.Id).HasColumnName("id");
            builder.HasKey(e => e.Id); 

            builder.Property(e => e.ModifieBy).HasColumnName("modifie_By");
            builder.Property(e => e.ModifieDate).HasColumnName("modifie_date"); ;



        }
    }
}
