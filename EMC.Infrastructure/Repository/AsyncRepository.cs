using EMC.BuildingBlocks.Application.Pagination;
using EMC.BuildingBlocks.Repository;
using EMC.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace EMC.Infrastructure.Repository
{
    public class AsyncRepository<T, TId> : IAsyncRepository<T, TId> where T : class, IEntityWithId<TId>
    {


        protected readonly IDbContextFactory<EmcDbContext> _contextFactory;

        public AsyncRepository(IDbContextFactory<EmcDbContext> contextFactory)
        {
            _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
        }
        protected async Task<TResult> WithContextAsync<TResult>(
        DbContext? ctx,
        Func<EmcDbContext, Task<TResult>> action,
        bool saveChangesIfOwned,
        CancellationToken ct)
        {
            if (ctx is EmcDbContext owned == false && ctx is not null)
                throw new InvalidOperationException("El DbContext debe ser EmcDbContext.");

            if (ctx is EmcDbContext shared) 
                return await action(shared);

            await using var local = await _contextFactory.CreateDbContextAsync(ct);
            var result = await action(local);
            if (saveChangesIfOwned)
                await local.SaveChangesAsync(ct);
            return result;
        }

        protected Task WithContextAsync(
                DbContext? ctx,
                Func<EmcDbContext, Task> action,
                bool saveChangesIfOwned,
                CancellationToken ct)
                => WithContextAsync<object?>(ctx, async db => { await action(db); return null; }, saveChangesIfOwned, ct);

        public async Task<IReadOnlyList<T>> GetAllAsync(bool disableTracking = true)
        {
            using var context = _contextFactory.CreateDbContext();
            var query = context.Set<T>().AsQueryable();
            if (disableTracking) query = query.AsNoTracking();
            return await query.ToListAsync();
        }
        public async Task<IReadOnlyList<T>> GetAsync(Expression<Func<T, bool>> predicate = null,
                                              Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null,
                                              List<Expression<Func<T, object>>> includes = null,
                                              bool disableTracking = true)
        {
            using var context = _contextFactory.CreateDbContext();
            var query = context.Set<T>().AsQueryable();
            if (disableTracking) query = query.AsNoTracking();
            if (includes != null) query = includes.Aggregate(query, (current, include) => current.Include(include));
            if (predicate != null) query = query.Where(predicate);
            if (orderBy != null) query = orderBy(query);
            return await query.ToListAsync();
        }
        public async Task<T> GetByIdAsync(TId id, bool disableTracking = true)
        {
            using var context = _contextFactory.CreateDbContext();
            var query = context.Set<T>().AsQueryable();
            if (disableTracking) query = query.AsNoTracking();
            return await query.FirstOrDefaultAsync(e => e.Id.Equals(id));
        }
        public async Task<List<T>> GetAllFilt(Expression<Func<T, bool>> filter = null)
        {
            using var context = _contextFactory.CreateDbContext();
            var query = context.Set<T>().AsNoTracking().AsQueryable();
            if (filter != null) query = query.Where(filter);
            return await query.ToListAsync();
        }

        public async Task<T> GetFirstOrDefaultAsync(
        Expression<Func<T, bool>> predicate = null,
        List<Expression<Func<T, object>>> includes = null,
        bool disableTracking = true)
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();
                var query = context.Set<T>().AsQueryable();
                if (disableTracking) query = query.AsNoTracking();
                if (includes != null) query = includes.Aggregate(query, (current, include) => current.Include(include));
                if (predicate != null) query = query.Where(predicate);
                return await query.FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        #region agregacion
        public async Task<T> AddAsync(T entity)
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();
                await context.Set<T>().AddAsync(entity);
                await context.SaveChangesAsync();
                return entity;
            }
            catch (Exception ex)
            {

                throw;
            }
           
        }
        public async Task<T> AddAsync(DbContext context, T entity)
        {
            if (context == null) throw new ArgumentNullException(nameof(context));
            await context.Set<T>().AddAsync(entity);
            return entity; // SaveChangesAsync se realiza fuera por el TransactionManager
        }


        public async Task<bool> UpdateAsync(T entity)
        {
            using var context = _contextFactory.CreateDbContext();
            context.Set<T>().Update(entity);
            var changes = await context.SaveChangesAsync();
            return changes > 0;
        }
        public Task UpdateAsync(DbContext context, T entity)
        {
            if (context == null) throw new ArgumentNullException(nameof(context));
            context.Set<T>().Update(entity);
            return Task.CompletedTask;
        }


        public async Task DeleteAsync(T entity)
        {
            using var context = _contextFactory.CreateDbContext();
            context.Set<T>().Remove(entity);
            await context.SaveChangesAsync();
        }


        public Task DeleteAsync(T entity, DbContext context)
        {
            if (context == null) throw new ArgumentNullException(nameof(context));
            context.Set<T>().Remove(entity);
            return Task.CompletedTask;
            // SaveChangesAsync se realiza fuera por el TransactionManager
        }

        #endregion


        public async Task<PaginatedResult<T>> ToPaginatedResultAsync(IQueryable<T> query, BasePaginationRequest request, string observation, CancellationToken cancellationToken = default)
        {
            return await PaginationHelper.ToPaginatedResultAsync(query, request, observation, cancellationToken);
        }
        protected IQueryable<T> Ordering(BasePaginationRequest request, IQueryable<T> query, bool pagination)
        {
            var propertyName = request.Sort ?? "Id";
            var parameter = Expression.Parameter(typeof(T), "x");
            var property = Expression.Property(parameter, propertyName);
            var lambda = Expression.Lambda<Func<T, object>>(Expression.Convert(property, typeof(object)), parameter);

            return request.Order?.ToLower() == "desc"
                ? query.OrderByDescending(lambda)
                : query.OrderBy(lambda);
        }
    }
}
