using EnterprisePOS.API.Domain.DatabaseContext;
using Microsoft.EntityFrameworkCore;
using System;

namespace EnterprisePOS.API.Services.TenantServices
{
    public class TenantService : ITenantService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private long _tenantId = 1;

        public TenantService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        public long CurrentTenantId => _tenantId;

        public async Task SetTenantAsync(string host)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<EnterprisePOSDbContext>();

            host = host.ToLower() ?? "localhost";
            var tenant = await db.Tenants
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Code.ToLower() == host 
                || t.Name == host);

            if (tenant == null)
                throw new ArgumentNullException($"Tenant not found for host: {host}");

            _tenantId = tenant.Id;
        }
    }
}
