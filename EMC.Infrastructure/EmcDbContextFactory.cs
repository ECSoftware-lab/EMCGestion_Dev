using EMC.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace EMC.Infrastructure
{
    public class EmcDbContextFactory : IDesignTimeDbContextFactory<EmcDbContext>
    {
        public EmcDbContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory()) // toma desde WebApi
                .AddJsonFile("appsettings.json")
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");

            var optionsBuilder = new DbContextOptionsBuilder<EmcDbContext>();
            optionsBuilder.UseNpgsql(connectionString); // o el provider que uses

            return new EmcDbContext(optionsBuilder.Options);
        }
    }
}
