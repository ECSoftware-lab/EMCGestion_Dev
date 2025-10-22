using EMC.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EMC.Infrastructure.Configuration
{
    public class PersonConfiguration : IEntityTypeConfiguration<Person>
    {
        public void Configure(EntityTypeBuilder<Person> builder)
        {
            builder.ToTable("person");
            builder.Property(e => e.Id).HasColumnName("id");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.CreateBy).HasColumnName("create_By").IsRequired();
            builder.Property(e => e.CreateDate).HasColumnName("create_date").IsRequired();
            builder.Property(e => e.Status).HasColumnName("status");
            builder.Property(e => e.DNI).HasColumnName("dni").HasMaxLength(20).IsRequired();

            builder.Property(e => e.ModifieBy).HasColumnName("modifie_By");
            builder.Property(e => e.ModifieDate).HasColumnName("modifie_date"); ;





            //builder.Property(e => e.LastName)
            //.HasColumnName("last_name")
            //.IsRequired()
            //.HasMaxLength(50);
            //builder.Property(e => e.FirstName)
            //    .HasColumnName("first_name")
            //    .IsRequired()
            //    .HasMaxLength(50);
            //builder.Property(e => e.Document)
            //    .HasColumnName("document")
            //    .IsRequired()
            //    .HasMaxLength(30);
            //builder.Property(e => e.DocumentType)
            //  .HasColumnName("document_type")
            //  .IsRequired()
            //  .HasMaxLength(10);


            builder.HasIndex(e => e.DNI);


            //builder.HasIndex(e => new { e.DocumentType, e.Document, e.CompanyId }).HasDatabaseName("idx_person_identifier_idcompany").IsUnique();
        }
    }
}
