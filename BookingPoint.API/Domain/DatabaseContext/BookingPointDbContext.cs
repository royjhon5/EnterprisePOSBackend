using EnterprisePOS.API.Domain.Entities.Base;
using EnterprisePOS.API.Domain.Entities.Tenants;
using EnterprisePOS.API.Domain.Entities.User;
using EnterprisePOS.API.Extensions;
using EnterprisePOS.API.Services.TenantServices;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;

namespace EnterprisePOS.API.Domain.DatabaseContext
{
    public class EnterprisePOSDbContext : IdentityDbContext<ApplicationUser>
    {
        private readonly ITenantService _tenantService;

        public EnterprisePOSDbContext(DbContextOptions<EnterprisePOSDbContext> options, ITenantService tenantService)
            : base(options)
        {
            _tenantService = tenantService;
        }
        public DbSet<ApplicationUser> ApplicationUsers { set; get; }
        public DbSet<ApplicationUserRole> ApplicationUserRoles { set; get; }
        public DbSet<Tenant> Tenants { set; get; }
        public DbSet<TenantSetting> TenantSettings { set; get; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }

        public override int SaveChanges()
        {
            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.DateCreated = DateTime.UtcNow.TimeZone();
                    entry.Entity.LastModifiedDate = DateTime.UtcNow.TimeZone();
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.LastModifiedDate = DateTime.UtcNow.TimeZone();
                }
            }
            return base.SaveChanges();
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.DateCreated = DateTime.UtcNow.TimeZone();
                    entry.Entity.LastModifiedDate = DateTime.UtcNow.TimeZone();
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.LastModifiedDate = DateTime.UtcNow.TimeZone();
                }
            }
            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}
