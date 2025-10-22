using EMC.BuildingBlocks.Repository;
using EMC.Domain.Entity;
using EMC.Domain.Entity.StockEntity;
using EMC.Domain.Entity.SubsidiaryEntity;
using EMC.Infrastructure.Configuration;
using Microsoft.EntityFrameworkCore;

namespace EMC.Infrastructure.Data
{
    public class EmcDbContext : DbContext
    {
        public EmcDbContext(DbContextOptions<EmcDbContext> options) : base(options)
        {

        }

        public DbSet<RetryQueueUser> RetryQueueUsers { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<CompanyConfiguration> CompanyConfigurations { get; set; }

        #region Person

        public DbSet<CompanyPerson> CompanyPeople { get; set; }
        public DbSet<CompanyPersonAddress> PersonAddresses { get; set; }
        public DbSet<CompanyPersonAttribute> PersonAttributes { get; set; }
        public DbSet<CompanyPersonAttributeValue> PersonAttributeValues { get; set; }
        public DbSet<CompanyPersonEmail> PersonEmails { get; set; }
        public DbSet<CompanyPersonPhone> PersonPhones { get; set; }
        public DbSet<CompanyPersonType> CompanyPersonTypes { get; set; }
        public DbSet<CompanyUser> CompanyUsers { get; set; }
        public DbSet<UserPasswordReset> UserPasswordResetTokens { get; set; }

        public DbSet<UserPersonLink> UserPersonLinks { get; set; }
        public DbSet<CompanyUserRole> CompanyUserRoles { get; set; }
        public DbSet<Email> Emails { get; set; }
        public DbSet<EmailConfirmation> ConfirmationTokens { get; set; }

        public DbSet<Person> Persons { get; set; }

        public DbSet<PersonAudit> PersonAudits { get; set; }
        public DbSet<PersonKinds> PersonsKinds { get; set; }
        public DbSet<PersonType> PersonsTypes { get; set; }

        public DbSet<Phone> Phones { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }

        public DbSet<UserRole> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        #endregion



        #region Company

        public DbSet<Subsidiary> Subsidiaries { get; set; }
        public DbSet<SubsidiaryEmail> SubsidiaryEmails { get; set; }
        public DbSet<SubsidiaryPhone> SubsidiaryPhones { get; set; }
        #endregion

        #region Stock
        public DbSet<StorageName> StorageNames { get; set; }
        public DbSet<Storage> Storages { get; set; }
        public DbSet<StorageProduct> StorageProducts { get; set; }
        #endregion




        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
           // modelBuilder.HasDefaultSchema("gestion");

            modelBuilder.ApplyConfiguration(new RetryQueueUserConfiguration());
            modelBuilder.ApplyConfiguration(new ConfigurationCompany());
            modelBuilder.ApplyConfiguration(new ConfigurationCompanyConfiguration());
            modelBuilder.ApplyConfiguration(new CompanyPersonConfiguration());

            #region ConfigurationPerson
            modelBuilder.ApplyConfiguration(new CompanyPersonAddressConfiguration());
            modelBuilder.ApplyConfiguration(new CompanyPersonAttributeConfiguration());
            modelBuilder.ApplyConfiguration(new CompanyPersonAttributeValueConfiguration());

            modelBuilder.ApplyConfiguration(new CompanyPersonEmailConfiguration());
            modelBuilder.ApplyConfiguration(new CompanyPersonPhoneConfiguration());

            modelBuilder.ApplyConfiguration(new CompanyPersonTypeConfiguration());

            modelBuilder.ApplyConfiguration(new CompanyUserConfiguration());
            modelBuilder.ApplyConfiguration(new CompanyUserRoleConfiguration());

            modelBuilder.ApplyConfiguration(new EmailConfiguration());
            modelBuilder.ApplyConfiguration(new EmailConfirmationConfiguration());

            modelBuilder.ApplyConfiguration(new PersonConfiguration());
            modelBuilder.ApplyConfiguration(new PersonAuditConfiguration());

            modelBuilder.ApplyConfiguration(new PersonKindsConfiguration());

            #endregion


            modelBuilder.ApplyConfiguration(new PersonTypeConfiguration());


            modelBuilder.ApplyConfiguration(new PhoneConfiguration());
            modelBuilder.ApplyConfiguration(new RefreshTokenConfiguration());
            modelBuilder.ApplyConfiguration(new UserConfiguration());
            modelBuilder.ApplyConfiguration(new UserPasswordResetConfiguration());

            modelBuilder.ApplyConfiguration(new UserPersonLinkConfiguration());

            modelBuilder.ApplyConfiguration(new UserRoleConfiguration());

            modelBuilder.ApplyConfiguration(new StorageConfiguration());
            modelBuilder.ApplyConfiguration(new StorageNameConfiguration());
            modelBuilder.ApplyConfiguration(new StorageProductConfiguration());

            modelBuilder.ApplyConfiguration(new SubsidiaryConfiguration());
            modelBuilder.ApplyConfiguration(new SubsidiaryEmailConfiguration());
            modelBuilder.ApplyConfiguration(new SubsidiaryPhoneConfiguration());



        }


        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entry in ChangeTracker.Entries<BaseDomain>())
            {
                switch (entry.State)
                {

                    case EntityState.Added:
                        entry.Entity.CreateDate = DateTime.Now;
                        entry.Entity.CreateBy = entry.Entity.CreateBy;
                        break;
                    case EntityState.Modified:
                        entry.Entity.ModifieDate = DateTime.Now;
                        entry.Entity.ModifieBy = entry.Entity.ModifieBy;
                        break;

                }
            }
            foreach (var entry in ChangeTracker.Entries<User>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreateDate = DateTime.Now;
                        break;
                    case EntityState.Modified:
                        entry.Entity.ModifieDate = DateTime.Now;
                        break;
                }
            }
            return base.SaveChangesAsync(cancellationToken);
        }

    }

}
