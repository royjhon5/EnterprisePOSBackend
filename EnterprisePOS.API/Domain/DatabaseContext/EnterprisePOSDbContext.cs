using EnterprisePOS.API.Domain.Entities.AuditLog;
using EnterprisePOS.API.Domain.Entities.Base;
using EnterprisePOS.API.Domain.Entities.Branch;
using EnterprisePOS.API.Domain.Entities.Customer;
using EnterprisePOS.API.Domain.Entities.Inventory;
using EnterprisePOS.API.Domain.Entities.POSDevice;
using EnterprisePOS.API.Domain.Entities.Product;
using EnterprisePOS.API.Domain.Entities.Sale;
using EnterprisePOS.API.Domain.Entities.Subscription;
using EnterprisePOS.API.Domain.Entities.Sync;
using EnterprisePOS.API.Domain.Entities.Tenants;
using EnterprisePOS.API.Domain.Entities.User;
using EnterprisePOS.API.Extensions;
using EnterprisePOS.API.Services.TenantServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EnterprisePOS.API.Domain.DatabaseContext
{
    public class EnterprisePOSDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
    {
        private readonly ITenantService? _tenantService;

        public EnterprisePOSDbContext(
            DbContextOptions<EnterprisePOSDbContext> options,
            ITenantService? tenantService = null)
            : base(options)
        {
            _tenantService = tenantService;
        }

        public DbSet<Tenant> Tenants => Set<Tenant>();
        public DbSet<TenantSetting> TenantSettings => Set<TenantSetting>();
        public DbSet<Branch> Branches => Set<Branch>();

        public DbSet<Permission> Permissions => Set<Permission>();
        public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
        public DbSet<UserBranch> UserBranches => Set<UserBranch>();

        public DbSet<SubscriptionPlan> SubscriptionPlans => Set<SubscriptionPlan>();
        public DbSet<TenantSubscription> TenantSubscriptions => Set<TenantSubscription>();

        public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<ProductBranch> ProductBranches => Set<ProductBranch>();

        public DbSet<InventoryStock> InventoryStocks => Set<InventoryStock>();
        public DbSet<InventoryTransaction> InventoryTransactions => Set<InventoryTransaction>();

        public DbSet<Customer> Customers => Set<Customer>();

        public DbSet<POSDevice> POSDevices => Set<POSDevice>();
        public DbSet<CashRegister> CashRegisters => Set<CashRegister>();
        public DbSet<CashierShift> CashierShifts => Set<CashierShift>();

        public DbSet<Sale> Sales => Set<Sale>();
        public DbSet<SaleItem> SaleItems => Set<SaleItem>();
        public DbSet<SalePayment> SalePayments => Set<SalePayment>();

        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
        public DbSet<SyncQueue> SyncQueues => Set<SyncQueue>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ApplicationUser>().ToTable("ApplicationUsers");
            builder.Entity<ApplicationRole>().ToTable("ApplicationRoles");
            builder.Entity<IdentityUserRole<string>>().ToTable("ApplicationUserRoles");
            builder.Entity<IdentityUserClaim<string>>().ToTable("ApplicationUserClaims");
            builder.Entity<IdentityUserLogin<string>>().ToTable("ApplicationUserLogins");
            builder.Entity<IdentityRoleClaim<string>>().ToTable("ApplicationRoleClaims");
            builder.Entity<IdentityUserToken<string>>().ToTable("ApplicationUserTokens");

            builder.ApplyConfigurationsFromAssembly(typeof(EnterprisePOSDbContext).Assembly);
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