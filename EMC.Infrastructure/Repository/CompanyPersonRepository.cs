using EMC.Application.Common.Dtos;
using EMC.Domain.Entity;
using EMC.Domain.Repository;
using EMC.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EMC.Infrastructure.Repository
{
    public class CompanyPersonRepository : AsyncRepository<CompanyPerson, Guid>, ICompanyPersonRepository
    {


        public CompanyPersonRepository(IDbContextFactory<EmcDbContext> portfolioDbContext) : base(portfolioDbContext) { }
        
        public async Task AddEmailAsync(CompanyPersonEmail personEmail)
        {
            using var context = _contextFactory.CreateDbContext();
            await context.PersonEmails.AddAsync(personEmail);
            await context.SaveChangesAsync();
        }
        public async Task AddEmailAsync(CompanyPersonEmail personEmail, DbContext context)
        {
            if (context == null) throw new ArgumentNullException(nameof(context));
            await context.Set<CompanyPersonEmail>().AddAsync(personEmail);
            // SaveChangesAsync se realiza fuera por el TransactionManager o UnitOfWork
        }
        
        
        public async Task AddPersonPhoneAsync(CompanyPersonPhone personPhone)
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();
                var result = await context.PersonPhones.AddAsync(personPhone);
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<List<CompanyPersonAttributeValue>> GetAtributs(Guid companyPersonId, string? type = null, bool? isRequired = null)
        {
            using var context = _contextFactory.CreateDbContext();
            var query = context.PersonAttributeValues
                .Include(x => x.AttributeDefinition)
                .Where(x => x.CompanyPerson.Id == companyPersonId);

            if (!string.IsNullOrWhiteSpace(type))
                query = query.Where(x => x.AttributeDefinition.Type.ToLower() == type.ToLower());

            if (isRequired.HasValue)
                query = query.Where(x => x.AttributeDefinition.IsRequired == isRequired.Value);

            return await query.ToListAsync();
        }



        public async Task<CompanyPerson?> GetByDniAsync(Guid companyId, string documentNumber, bool disableTracking)
        {
            using var context = _contextFactory.CreateDbContext();
            IQueryable<CompanyPerson> query = context.CompanyPeople;

            if (disableTracking)
            {
                query = query.AsNoTracking();
            }

            return await query.FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Person.DNI == documentNumber);
        }

        public async Task<List<CompanyPersonEmail>> GetEmailByEmailId(int idEmail, bool? Favorite, bool? IsValid, bool? IsRegister)
        {
            using var context = _contextFactory.CreateDbContext();
            var query = context.PersonEmails.Include(e=>e.Email).Include(c=>c.CompanyPerson).AsQueryable();

            query = query.AsNoTracking().Where(x => x.EmailId == idEmail);

            if (Favorite.HasValue)
                query = query.Where(x => x.Favorite == Favorite.Value);

            if (IsValid.HasValue)
                query = query.Where(x => x.IsValid == IsValid.Value);

            if (IsRegister.HasValue)
                query = query.Where(x => x.IsRegister == IsRegister.Value);

            return await query.ToListAsync();
        }

        public async Task<List<CompanyPersonEmail>> GetEmailByPersonId(Guid companyPersonId, bool? Favorite, bool? IsValid, bool? IsRegister, bool? status)
        {
            using var context = _contextFactory.CreateDbContext();
            var query = context.PersonEmails.Include(e => e.Email).AsQueryable();

            query = query.AsNoTracking().Where(x => x.CompanyPersonId == companyPersonId);

            if (Favorite.HasValue)
                query = query.Where(x => x.Favorite == Favorite.Value);

            if (IsValid.HasValue)
                query = query.Where(x => x.IsValid == IsValid.Value);

            if (IsRegister.HasValue)
                query = query.Where(x => x.IsRegister == IsRegister.Value);

            if (status.HasValue)
                query = query.Where(x => x.Status == status.Value);

            return await query.ToListAsync();
        }

        public async Task<List<CompanyPersonAttribute>> GetPersonAttributeByCompanyIdAsync(Guid companyId)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.PersonAttributes.AsNoTracking().Where(x=>x.CompanyId == companyId).ToListAsync();
        }

        public async Task<CompanyPerson> GetPersonKindById(Guid companyPersonId)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.CompanyPeople
                .AsNoTracking()
                .Include(t => t.Kinds)
                .ThenInclude(t => t.CompanyPersonType).ThenInclude(t => t.PersonType).FirstOrDefaultAsync(p => p.Id == companyPersonId);
        }

        public async Task<List<PersonKinds>?> GetPersonKindsByPersonId(Guid companyPersonId, bool? status)
        {
            using var context = _contextFactory.CreateDbContext();
            var query = context.PersonsKinds.AsQueryable();

            query = query.AsNoTracking().Include(t => t.CompanyPersonType)
                .ThenInclude(t => t.PersonType).Where(x => x.CompanyPersonId == companyPersonId);

            if (status.HasValue)
                query = query.Where(x => x.Status == status.Value);
            return await query.ToListAsync();
        }

        public async Task<List<CompanyPersonPhone>> GetPhoneByPhoneId(int id, bool? Favorite, bool? IsValid, bool? IsRegister)
        {
            using var context = _contextFactory.CreateDbContext();
            var query = context.PersonPhones.Include(e => e.Phone).AsQueryable();

            query = query.AsNoTracking().Where(x => x.PhoneId == id);

            if (Favorite.HasValue)
                query = query.Where(x => x.Favorite == Favorite.Value);

            if (IsValid.HasValue)
                query = query.Where(x => x.IsValid == IsValid.Value);

            if (IsRegister.HasValue)
                query = query.Where(x => x.IsRegister == IsRegister.Value);

            return await query.ToListAsync();
        }
    }
}
