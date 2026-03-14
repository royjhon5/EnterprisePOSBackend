using EnterprisePOS.API.Domain.Entities.Tenants;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;
using System;
using EnterprisePOS.API.Domain.DatabaseContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using EnterprisePOS.API.Domain.Entities.User;
using EnterprisePOS.API.Constants;
using EnterprisePOS.API.Domain.Entities.Rooms;
using EnterprisePOS.API.Domain.Entities.PricingRules;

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

            // --- Seed Rooms ---
            if (!await context.Rooms.AnyAsync(r => r.TenantId == localhostTenant.Id))
            {
                var rooms = new[]
                {
                    new Room
                    {
                        TenantId = localhostTenant.Id,
                        Name = "Deluxe Room",
                        Number = "101",
                        Type = "Deluxe",
                        Capacity = 2,
                        BasePrice = 2500m,
                        Ratings = 5,
                        Status = RoomStatus.AVAILABLE,
                        PrimaryImageUrl = "https://lh3.googleusercontent.com/p/AF1QipOmTGNsFsbDr0YLGqJnvzA57-H0JhjXkPnC9ona=s1360-w1360-h1020-rw",
                        Description = "Spacious deluxe room with a city view.",
                        Images = new List<RoomImage>
                        {
                            new RoomImage
                            {
                                ImageUrl = "https://lh3.googleusercontent.com/p/AF1QipNjrHt3oO5GfUnr2dktNMZHmWxuc7UbsCSnYKa5=s1360-w1360-h1020-rw"
                            },
                            new RoomImage
                            {
                                ImageUrl = "https://lh3.googleusercontent.com/p/AF1QipN-mfISE1GW-1FTlaIHGHeEZUeoE9rkU30fIDTu=s1360-w1360-h1020-rw"
                            },
                            new RoomImage
                            {
                                ImageUrl = "https://lh3.googleusercontent.com/p/AF1QipNS8NG1tG-XVsG5fubHi_oTLlJX4LyeG5daW1wy=s1360-w1360-h1020-rw"
                            }
                        },
                        Facilities = new List<Facility>
                        {
                            new Facility
                            {
                                Name = "Free Wi-Fi"
                            },
                            new Facility
                            {
                                Name = "Free parking"
                            },
                            new Facility
                            {
                                Name = "Front desk [24-hour]"
                            },
                            new Facility
                            {
                                Name = "Restaurant"
                            },
                            new Facility
                            {
                                Name = "Luggage storage"
                            },
                            new Facility
                            {
                                Name = "Check-in/out [private]"
                            },
                            new Facility
                            {
                                Name = "Non-smoking rooms"
                            }
                        },
                        Highlights = new List<Highlight>
                        {
                            new Highlight
                            {
                                Name = "390 meters to public transportation"
                            },
                            new Highlight
                            {
                                Name = "Front desk [24-hour]"
                            },
                            new Highlight
                            {
                                Name = "Inside city center",
                            },
                            new Highlight
                            {
                                Name = "570 meters to Centrio Mall"
                            },
                            new Highlight
                            {
                                Name = "Free Wi-Fi in all rooms!"
                            }
                        },
                        Comments = new List<Comment>
                        {
                            new Comment
                            {
                                Name = "Very good."
                            },
                            new Comment
                            {
                                Name = "Recommended, clean room."
                            },
                        }
                    },
                    new Room
                    {
                        TenantId = localhostTenant.Id,
                        Name = "Suite Room",
                        Number = "202",
                        Type = "Suite",
                        Capacity = 4,
                        BasePrice = 4500m,
                        Ratings = 5,
                        Status = RoomStatus.AVAILABLE,
                        PrimaryImageUrl = "https://lh3.googleusercontent.com/p/AF1QipNVaBtgw6TkF3HdjFOpUBlWrq602PZUI85XPPW3=s1360-w1360-h1020-rw",
                        Description = "Luxury suite with private balcony and minibar.",
                        Images = new List<RoomImage>
                        {
                            new RoomImage
                            {
                                ImageUrl = "https://lh3.googleusercontent.com/p/AF1QipNiV-PTR7mcD_6AnEmPxRFy6I3ekhqQIYO2Xyxe=s1360-w1360-h1020-rw"
                            },
                            new RoomImage
                            {
                                ImageUrl = "https://lh3.googleusercontent.com/p/AF1QipO7axd4DtIrBpSt4Jqbn1_9KylSKD5Izfl4wHO6=s1360-w1360-h1020-rw"
                            },
                            new RoomImage
                            {
                                ImageUrl = "https://lh3.googleusercontent.com/p/AF1QipPwjhU3JA8XrKjg5jVr45shZCDJULlkogxJUpV-=s1360-w1360-h1020-rw"
                            }
                        },
                        Facilities = new List<Facility>
                        {
                            new Facility
                            {
                                Name = "Free Wi-Fi"
                            },
                            new Facility
                            {
                                Name = "Free parking"
                            },
                            new Facility
                            {
                                Name = "Front desk [24-hour]"
                            },
                            new Facility
                            {
                                Name = "Restaurant"
                            },
                            new Facility
                            {
                                Name = "Luggage storage"
                            },
                            new Facility
                            {
                                Name = "Check-in/out [private]"
                            },
                            new Facility
                            {
                                Name = "Non-smoking rooms"
                            }
                        },
                        Highlights = new List<Highlight>
                        {
                            new Highlight
                            {
                                Name = "390 meters to public transportation"
                            },
                            new Highlight
                            {
                                Name = "Front desk [24-hour]"
                            },
                            new Highlight
                            {
                                Name = "Inside city center",
                            },
                            new Highlight
                            {
                                Name = "570 meters to Centrio Mall"
                            },
                            new Highlight
                            {
                                Name = "Free Wi-Fi in all rooms!"
                            }
                        },
                        Comments = new List<Comment>
                        {
                            new Comment
                            {
                                Name = "Very good."
                            },
                            new Comment
                            {
                                Name = "Recommended, clean room."
                            },
                        }
                    }
                };

                await context.Rooms.AddRangeAsync(rooms);
                await context.SaveChangesAsync();
            }

            // --- Seed Room Pricing Rules ---
            if (!await context.RoomPricingRules.AnyAsync(r => r.TenantId == localhostTenant.Id))
            {
                var rooms = await context.Rooms
                    .Where(r => r.TenantId == localhostTenant.Id)
                    .ToListAsync();

                var rules = new[]
                {
                    new RoomPricingRule
                    {
                        TenantId = localhostTenant.Id,
                        RoomId = rooms.FirstOrDefault(r => r.Name == "Deluxe Room")?.Id,
                        RuleName = "Holiday Promo",
                        Description = "Special discount for holiday season.",
                        DiscountPercentage = 15m,
                        FixedPrice = null,
                        PriceMultiplier = null,
                        StartDate = new DateTimeOffset(new DateTime(2025, 12, 20)),
                        EndDate = new DateTimeOffset(new DateTime(2026, 1, 5)),
                        IsActive = true,
                        IsHolidayPromo = true,
                        DateCreated = DateTimeOffset.UtcNow,
                    },
                    new RoomPricingRule
                    {
                        TenantId = localhostTenant.Id,
                        RoomId = rooms.FirstOrDefault(r => r.Name == "Suite Room")?.Id,
                        RuleName = "Weekend Special",
                        Description = "10% discount every weekend.",
                        DiscountPercentage = 10m,
                        FixedPrice = null,
                        PriceMultiplier = null,
                        StartDate = new DateTimeOffset(new DateTime(2025, 10, 11)),
                        EndDate = new DateTimeOffset(new DateTime(2026, 10, 11)),
                        IsActive = true,
                        IsHolidayPromo = false,
                        DateCreated = DateTimeOffset.UtcNow
                    }
                };

                await context.RoomPricingRules.AddRangeAsync(rules);
                await context.SaveChangesAsync();
            }
        }
    }
}
