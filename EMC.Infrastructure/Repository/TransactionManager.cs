using EMC.BuildingBlocks.Repository;
using EMC.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;


namespace EMC.Infrastructure.Repository
{
    public  class TransactionManager : ITransactionManager
    {
        private readonly IDbContextFactory<EmcDbContext> _contextFactory;
  
        private DbContext _currentContext;
        public TransactionManager(IDbContextFactory<EmcDbContext> contextFactory)
        {
            _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
        }

        public async Task<DbContext> BeginTransactionAsync()
        {
            if (_currentContext == null)
            {
                _currentContext = _contextFactory.CreateDbContext();
                await _currentContext.Database.BeginTransactionAsync();
            }
            return _currentContext;
        }

        public async Task CommitTransactionAsync(DbContext context)
        {
            if (context != null && context.Database.CurrentTransaction != null)
            {
                await context.Database.CommitTransactionAsync();
                if (context == _currentContext)
                {
                    _currentContext = null; // Limpiar el contexto actual
                }
            }
        }

        public async Task RollbackTransactionAsync(DbContext context)
        {
            if (context != null && context.Database.CurrentTransaction != null)
            {
                await context.Database.RollbackTransactionAsync();
                if (context == _currentContext)
                {
                    _currentContext = null; // Limpiar el contexto actual
                }
            }
        }

        public async Task<int> SaveChangesAsync(DbContext context)
        {
            if (context == null) throw new ArgumentNullException(nameof(context));
            return await context.SaveChangesAsync();
        }
    }

}
