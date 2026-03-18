using EnterprisePOS.API.Domain.DatabaseContext;
using EnterprisePOS.API.Services.TenantServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace EnterprisePOS.API.Infrastructure.Persistence
{
    public class EnterprisePOSDbContextFactory : IDesignTimeDbContextFactory<EnterprisePOSDbContext>
    {
        public EnterprisePOSDbContext CreateDbContext(string[] args)
        {
            var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";

            var basePath = AppContext.BaseDirectory;

            var configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: true)
                .AddJsonFile($"appsettings.{environment}.json", optional: true)
                .AddEnvironmentVariables()
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrWhiteSpace(connectionString))
                throw new InvalidOperationException(
                    $"Connection string 'DefaultConnection' is missing. BasePath used: {basePath}");

            var optionsBuilder = new DbContextOptionsBuilder<EnterprisePOSDbContext>();

            optionsBuilder.UseMySql(
                connectionString,
                new MySqlServerVersion(new Version(8, 0, 36)),
                sql => sql.MigrationsAssembly("EnterprisePOS.API")
            );

            return new EnterprisePOSDbContext(optionsBuilder.Options, null);
        }
    }
}