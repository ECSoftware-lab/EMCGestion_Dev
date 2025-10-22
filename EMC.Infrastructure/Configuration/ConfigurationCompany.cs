using EMC.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EMC.Infrastructure.Configuration
{
    public class ConfigurationCompany : IEntityTypeConfiguration<Company>
    {
        public void Configure(EntityTypeBuilder<Company> builder)
        {
            builder.ToTable("company");

            builder.Property(e => e.CompanyNumber).HasColumnName("company_number").IsRequired();
            builder.Property(e => e.Name).HasColumnName("name").IsRequired();
            builder.Property(e => e.DeleteBy).HasColumnName("delete_by").IsRequired(false);


            builder.Property(e => e.Id).HasColumnName("id");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.CreateBy).HasColumnName("create_By").IsRequired();
            builder.Property(e => e.CreateDate).HasColumnName("create_date").IsRequired();
            builder.Property(e => e.Status).HasColumnName("status"); ;

            builder.Property(e => e.ModifieBy).HasColumnName("modifie_By");
            builder.Property(e => e.ModifieDate).HasColumnName("modifie_date"); 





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


           // builder.HasIndex(e => e.DNI);


            //builder.HasIndex(e => new { e.DocumentType, e.Document, e.CompanyId }).HasDatabaseName("idx_person_identifier_idcompany").IsUnique();

        }
    }
}
