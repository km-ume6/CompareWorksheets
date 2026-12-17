using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MesWEB.Data
{
    // Keep a single design-time factory in the startup project to avoid duplicate discovery.
    public class AppDbContextFactory : IDesignTimeDbContextFactory<MesWEB.Shared.Data.AppDbContext>
    {
        public MesWEB.Shared.Data.AppDbContext CreateDbContext(string[] args)
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true)
                .AddJsonFile("appsettings.Production.json", optional: true)
                .AddEnvironmentVariables()
                .Build();

            var connectionString = SqlServerConnectionStringFactory.Create(config);
            var optionsBuilder = new DbContextOptionsBuilder<MesWEB.Shared.Data.AppDbContext>();
            optionsBuilder.UseSqlServer(connectionString, sqlOptions => sqlOptions.EnableRetryOnFailure());

            return new MesWEB.Shared.Data.AppDbContext(optionsBuilder.Options);
        }
    }
}
