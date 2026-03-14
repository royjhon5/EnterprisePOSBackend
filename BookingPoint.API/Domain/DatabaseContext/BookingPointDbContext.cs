using EnterprisePOS.API.Domain.Entities.AppSettings;
using EnterprisePOS.API.Domain.Entities.Base;
using EnterprisePOS.API.Domain.Entities.Bookings;
using EnterprisePOS.API.Domain.Entities.Guests;
using EnterprisePOS.API.Domain.Entities.Inventories;
using EnterprisePOS.API.Domain.Entities.Payments;
using EnterprisePOS.API.Domain.Entities.PricingRules;
using EnterprisePOS.API.Domain.Entities.Rooms;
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
        public DbSet<Guest> Guests { set; get; }
        public DbSet<Room> Rooms { set; get; }
        public DbSet<Payment> Payments { set; get; }
        public DbSet<Booking> Bookings { set; get; }
        public DbSet<RoomPricingRule> RoomPricingRules { set; get; }
        public DbSet<RoomImage> RoomImages { set; get; }
        public DbSet<Facility> Facilities { set; get; }
        public DbSet<Highlight> Highlights { set; get; }    
        public DbSet<Comment> Comments { set; get; }
        public DbSet<MaintenanceRequest> MaintenanceRequests { set; get; }
        public DbSet<HousekeepingTask> HousekeepingTasks { set; get; }
        public DbSet<InventoryItem> InventoryItems { set; get; }
        public DbSet<RoomInventory> RoomInventories { set; get; }
        public DbSet<InventoryUsage> InventoryUsages  { set; get; }
        public DbSet<AppSettings> AppSettings { set; get; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Booking>()
            .HasOne(b => b.Room)
            .WithMany() 
            .HasForeignKey(b => b.RoomId)
            .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Guest)
                .WithMany() 
                .HasForeignKey(b => b.GuestId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Tenant)
                .WithMany()
                .HasForeignKey(b => b.TenantId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<RoomPricingRule>()
                .HasOne(r => r.Room)
                .WithMany() 
                .HasForeignKey(r => r.RoomId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<HousekeepingTask>()
              .HasOne(ht => ht.Room)
              .WithMany(r => r.HousekeepingTasks)
              .HasForeignKey(ht => ht.RoomId)
              .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<MaintenanceRequest>()
                .HasOne(m => m.Room)
                .WithMany(r => r.MaintenanceRequest)
                .HasForeignKey(m => m.RoomId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<InventoryUsage>()
                .HasOne(iu => iu.Room)
                .WithMany(r => r.InventoryUsages)
                .HasForeignKey(iu => iu.RoomId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<RoomInventory>()
                .HasOne(ri => ri.Room)
                .WithMany(r => r.RoomInventories)
                .HasForeignKey(ri => ri.RoomId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Booking>()
                .HasQueryFilter(r => r.TenantId == _tenantService.CurrentTenantId && !r.IsDeleted);

            modelBuilder.Entity<AppSettings>()
            .HasQueryFilter(r => r.TenantId == _tenantService.CurrentTenantId && !r.IsDeleted);

            modelBuilder.Entity<Room>()
                .HasQueryFilter(r => r.TenantId == _tenantService.CurrentTenantId && !r.IsDeleted);

            modelBuilder.Entity<Guest>()
                .HasQueryFilter(r => r.TenantId == _tenantService.CurrentTenantId && !r.IsDeleted);

            modelBuilder.Entity<Payment>()
                 .HasQueryFilter(r => r.TenantId == _tenantService.CurrentTenantId && !r.IsDeleted);

            modelBuilder.Entity<ApplicationUser>()
                 .HasQueryFilter(r => r.TenantId == _tenantService.CurrentTenantId && !r.IsDeleted);

            modelBuilder.Entity<TenantSetting>()
                 .HasQueryFilter(r => r.TenantId == _tenantService.CurrentTenantId && !r.IsDeleted);

            modelBuilder.Entity<RoomPricingRule>()
              .HasQueryFilter(r => r.TenantId == _tenantService.CurrentTenantId && !r.IsDeleted);

            modelBuilder.Entity<InventoryItem>()
             .HasQueryFilter(r => r.TenantId == _tenantService.CurrentTenantId && !r.IsDeleted);

            modelBuilder.Entity<RoomImage>()
             .HasQueryFilter(r => !r.IsDeleted);

            modelBuilder.Entity<Facility>()
             .HasQueryFilter(r => !r.IsDeleted);

            modelBuilder.Entity<Highlight>()
            .HasQueryFilter(r => !r.IsDeleted);

            modelBuilder.Entity<Comment>()
            .HasQueryFilter(r => !r.IsDeleted);

            modelBuilder.Entity<HousekeepingTask>()
            .HasQueryFilter(r => !r.IsDeleted);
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
