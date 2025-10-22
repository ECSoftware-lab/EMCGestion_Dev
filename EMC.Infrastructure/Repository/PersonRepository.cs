using EMC.Domain.Entity;
using EMC.Domain.Repository;
using EMC.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EMC.Infrastructure.Repository
{
    public class PersonRepository : AsyncRepository<CompanyPerson,Guid>, IPersonRepository
    {


        public PersonRepository(IDbContextFactory<EmcDbContext> portfolioDbContext) : base(portfolioDbContext) { }

        public async Task<Person> ExistOrCreate(string documentNumber)
        {
            using var context = _contextFactory.CreateDbContext();
            var person = await context.Persons
                              .AsNoTracking()
                              .FirstOrDefaultAsync(x => x.DNI == documentNumber);

            if (person != null)
                return person;

            person = new Person
            {
                DNI = documentNumber,
                CreateDate = DateTime.UtcNow, // mejor usar UTC
                CreateBy = 1, // revisar si este valor se setea correctamente
                Status = true
            };

            await context.Persons.AddAsync(person);
            await context.SaveChangesAsync(); // ¡No olvides guardar cambios!

            return person;
        }

        #region email

        public async Task<List<CompanyPersonEmail>> GetEmailByPersonId(
                                                                         Guid companyPersonId,
                                                                         bool? favorite = null,
                                                                         bool? isValid = null,
                                                                         bool? isRegister = null,
                                                                         bool? status = null)
        {
            using var context = _contextFactory.CreateDbContext();
            if (companyPersonId == Guid.Empty)
                throw new ArgumentException("CompanyPersonId inválido", nameof(companyPersonId));

            var query = context.PersonEmails
                                .AsQueryable()
                                .AsNoTracking()
                                .Include(e => e.Email)
                                .Where(x => x.CompanyPersonId == companyPersonId);

            if (favorite.HasValue)
                query = query.Where(x => x.Favorite == favorite.Value);

            if (isValid.HasValue)
                query = query.Where(x => x.IsValid == isValid.Value);

            if (isRegister.HasValue)
                query = query.Where(x => x.IsRegister == isRegister.Value);

            if (status.HasValue)
                query = query.Where(x => x.Status == status.Value);

            return await query.ToListAsync();
        }

        public async Task<int> AddPersonEmailAsync(CompanyPersonEmail personEmail)
        {
            using var context = _contextFactory.CreateDbContext();
            var result = await context.PersonEmails.AddAsync(personEmail);
            await context.SaveChangesAsync();
            return 1;
           
        }

        public async Task UpdatePersonEmailRange(List<CompanyPersonEmail> personEmails)
        {
            using var context = _contextFactory.CreateDbContext();
            context.PersonEmails.UpdateRange(personEmails);
            await context.SaveChangesAsync();
        }



        public Task<List<CompanyPersonEmail>> GetEmailByEmailId(int emailId, bool? Favorite, bool? IsValid, bool? IsRegister)
        {
            throw new NotImplementedException();
        }

        #endregion

        #region phone 
        public async Task<List<CompanyPersonPhone>> GetPhoneByPersonId(Guid personId, bool? Favorite, bool? IsValid, bool? IsRegister, bool? status)
        {
            using var context = _contextFactory.CreateDbContext();
            var query = context.PersonPhones.AsQueryable();

            query = query.AsNoTracking().Include(p => p.Phone).Where(x => x.CompanyPersonId == personId);

            if (Favorite.HasValue)
                query = query.Where(x => x.Favorite == Favorite.Value);

            if (IsValid.HasValue)
                query = query.Where(x => x.IsValid == IsValid.Value);

            if (IsRegister.HasValue)
                query = query.Where(x => x.IsRegister == IsRegister.Value);
            if (status.HasValue)
                query = query.Where(x => x.Status == status.Value);

            return await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.ToListAsync(query);
            // return await query.ToListAsync();
        }

        public async Task<List<CompanyPersonPhone>> GetPhoneByPhoneId(int phoneId, bool? Favorite, bool? IsValid, bool? IsRegister)
        {
            using var context = _contextFactory.CreateDbContext();
            var query = context.PersonPhones.AsQueryable();

            query = query.AsNoTracking().Where(x => x.PhoneId == phoneId);

            if (Favorite.HasValue)
                query = query.Where(x => x.Favorite == Favorite.Value);

            if (IsValid.HasValue)
                query = query.Where(x => x.IsValid == IsValid.Value);

            if (IsRegister.HasValue)
                query = query.Where(x => x.IsRegister == IsRegister.Value);

            return await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.ToListAsync(query);
            // return await query.ToListAsync();
        }
        public async Task UpdatePersonPhoneRangeAsync(List<CompanyPersonPhone> listPersonPhone)
        {
            using var context = _contextFactory.CreateDbContext();
            context.PersonPhones.UpdateRange(listPersonPhone);
            await context.SaveChangesAsync();
        }
        public async Task AddPersonPhoneRangeAsync(List<CompanyPersonPhone> toAdd)
        {
            using var context = _contextFactory.CreateDbContext();
            await context.PersonPhones.AddRangeAsync(toAdd);
            await context.SaveChangesAsync();
        }
       


        #endregion


        public Task<Person> GetByDocument(string document, string documentType, int companyId, bool? isFull)
        {
            throw new NotImplementedException();
        }



        public async Task<List<CompanyPersonType>> GetTypeByCompany(Guid companyId)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.CompanyPersonTypes.AsNoTracking().Include(t => t.PersonType)
                .Where(x => x.CompanyId == companyId).ToListAsync();
        }

        #region addres
        public async Task<CompanyPersonAddress> AddAsyncAddressCustom(CompanyPersonAddress personAddress)
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();
                var result = await context.PersonAddresses.AddAsync(personAddress);
                await context.SaveChangesAsync();
                return result.Entity;
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        public async Task<bool> UpdatePersonAddressAsync(CompanyPersonAddress personAddress)
        {
            using var context = _contextFactory.CreateDbContext(); 
            context.Entry(personAddress).State = EntityState.Modified;
            return await context.SaveChangesAsync() > 0;
        } 
        /*  public async Task<CompanyPersonAddress> AddAsyncAddressCustom(CompanyPersonAddress personAddress, DbContext context)
        {
            try
            {
                if (context == null) throw new ArgumentNullException(nameof(context));
                var result = await context.Set<CompanyPersonAddress>().AddAsync(personAddress); 
                return result.Entity;
            }
            catch (Exception ex)
            {

                throw;
            }

        } 
        public  bool UpdatePersonAddressAsync(CompanyPersonAddress personAddress, DbContext context)
        {
            if (context == null) throw new ArgumentNullException(nameof(context));
              context.Set<CompanyPersonAddress>().Update(personAddress);

            return true;
        }*/
        public async Task<List<CompanyPersonAddress>> GetPersonAddress(Guid personId)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.PersonAddresses.AsNoTracking().Where(x => x.CompanyPersonId == personId).ToListAsync();
        }



        public async Task UpdatePersonAddressRangue(List<CompanyPersonAddress> personAddress)
        {
            using var context = _contextFactory.CreateDbContext();
            context.PersonAddresses.UpdateRange(personAddress);
            await context.SaveChangesAsync();
        }

        public async Task AddPersonAddressRangue(List<CompanyPersonAddress> newOnes)
        {
            using var context = _contextFactory.CreateDbContext();
            await context.PersonAddresses.AddRangeAsync(newOnes);
            await context.SaveChangesAsync();
        }

        #endregion


        public async Task AddPersonKindsRangeAsync(List<PersonKinds> personKindsToAdd)
        {
            var toAdd = personKindsToAdd
     .Select(x => new PersonKinds
     {
         CompanyPersonId = x.CompanyPersonId,
         CompanyPersonTypeId = x.CompanyPersonTypeId,
         PIN = x.PIN,
         Status = true // o el valor que corresponda
     })
     .ToList();
            try
            {
                using var context = _contextFactory.CreateDbContext();
                context.ChangeTracker.Clear();
                await context.PersonsKinds.AddRangeAsync(toAdd);
                await context.SaveChangesAsync();
            }
            catch (Exception)
            {

                throw;
            }

        }
 
        public Task<Person> GetPersonKindById(int personId)
        {
            throw new NotImplementedException();
        }

        public Task<List<PersonKinds>> GetPersonKindsByPersonId(int personId, bool? status)
        {
            throw new NotImplementedException();
        }

        public async Task<List<CompanyPersonAttribute>> GetCompanyPersonAttribute(Guid companyId)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.PersonAttributes.Where(a=>a.CompanyId == companyId).ToListAsync();
        }
    }
}
