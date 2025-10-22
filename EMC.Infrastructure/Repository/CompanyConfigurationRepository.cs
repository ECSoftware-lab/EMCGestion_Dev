using EMC.BuildingBlocks.Context;
using EMC.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EMC.Infrastructure.Repository
{
    public class CompanyConfigurationRepository : ICompanyConfigurationRepository
    {
        private readonly EmcDbContext _db;

        public CompanyConfigurationRepository(EmcDbContext db)
        {
            _db = db;
        }

        public async Task<Dictionary<string, string>> GetAllByCompanyAsync(Guid companyId)
        {
            return await _db.CompanyConfigurations
                .Where(c => c.CompanyId == companyId)
                .ToDictionaryAsync(c => c.Clave, c => c.Value);
        }
    }

}
