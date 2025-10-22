using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using EMC.Domain.Entity;

namespace EMC.Infrastructure.Configuration
{
    public class PersonTypeConfiguration : IEntityTypeConfiguration<PersonType>
    {
        public void Configure(EntityTypeBuilder<PersonType> builder)
        {
            builder.ToTable("person_type");
            builder.Property(e => e.Id).HasColumnName("id");
            builder.Property(e => e.Type).HasColumnName("type");

        }
    }
}
