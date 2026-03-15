using EnterprisePOS.API.Domain.Entities.Tenants;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;
using System;
using EnterprisePOS.API.Domain.DatabaseContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using EnterprisePOS.API.Domain.Entities.User;
using EnterprisePOS.API.Constants;

namespace EnterprisePOS.API.Domain.DataSeed
{
    public static class Seed
    {
        public static async Task InitializeAsync(EnterprisePOSDbContext context,
             RoleManager<ApplicationUserRole> roleManager,
             UserManager<ApplicationUser> userManager)
        {
            await context.Database.EnsureCreatedAsync();

            // --- Seed Roles ---
            string[] roles = new[]
            {
                RoleTypes.ADMIN,
                RoleTypes.STAFF,
                RoleTypes.RECEPTIONIST,
                RoleTypes.MANAGER,
                RoleTypes.HOUSEKEEPING,
                RoleTypes.GUEST,
                RoleTypes.MAINTENANCE,
                RoleTypes.ACCOUNTING
            };

            foreach (var roleName in roles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new ApplicationUserRole()
                    {
                        Name = roleName
                    });
                }
            }
            
            // --- Seed Tenant ---
            if (!await context.Tenants.AnyAsync(t => t.Code == "localhost"))
            {
                var tenant = new Tenant
                {
                    Name = "Localhost Hotel",
                    Code = "localhost",
                    Domain = "localhost",
                    Description = "Local host",
                    Email = "admin@localhost.com",
                    ContactNumber = "09123456789",
                    Address = "Cagayan de Oro City",
                    City = "Cagayan de Oro",
                    Region = "Region 10",
                    IsDeleted = false,
                    DateCreated = DateTimeOffset.UtcNow
                };

                await context.Tenants.AddAsync(tenant);
                await context.SaveChangesAsync();
            }

            var localhostTenant = await context.Tenants
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Code == "localhost");

            if (localhostTenant == null)
                return;

            // --- Seed User ---
            if (!await context.ApplicationUsers.AnyAsync(u => u.TenantId == localhostTenant.Id))
            {
                var defaultUser = new ApplicationUser
                {
                    TenantId = localhostTenant.Id,
                    UserName = "Admin",
                    FirstName = "Admin",
                    LastName = "User",
                    Email = "admin@localhost.com",
                    DateOfBirth = new DateTimeOffset(new DateTime(1995, 1, 1)),
                    Gender = "Male",
                    Nationality = "Filipino",
                    CivilStatus = "Single",
                    Occupation = "Hotel Staff",
                    MobileNumber = "09123456789",
                    PhoneNumber = "09988897771",
                    Address = "Cagayan de Oro City",
                    IsDisabled = false,
                    DateCreated = DateTimeOffset.UtcNow,
                    CreatedBy = "System",
                    CreatedById = "system",
                    IsDeleted = false,
                    IsApproved = true,
                    EmailConfirmed = true
                };

                var user = await userManager.CreateAsync(defaultUser, "R3Point@2025");

                if (!user.Succeeded)
                {
                    var errors = string.Join(", ", user.Errors.Select(e => e.Description));
                    throw new Exception($"Failed to create default user: {errors}");
                }

                if (!await userManager.IsInRoleAsync(defaultUser, RoleTypes.ADMIN))
                {
                    await userManager.AddToRoleAsync(defaultUser, RoleTypes.ADMIN);
                }
            }
                await context.SaveChangesAsync();
            }
        }
    }
