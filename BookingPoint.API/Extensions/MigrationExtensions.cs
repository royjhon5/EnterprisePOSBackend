using BookingPoint.API.Domain.DatabaseContext;
using BookingPoint.API.Domain.DataSeed;
using BookingPoint.API.Domain.Entities.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace BookingPoint.API.Extensions
{
    public static class MigrationExtensions
    {
        public static async Task ApplyMigrations(this IApplicationBuilder app)
        {
            using IServiceScope scope = app.ApplicationServices.CreateAsyncScope();
            using BookingPointDbContext context = scope.ServiceProvider.GetRequiredService<BookingPointDbContext>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationUserRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            await Seed.InitializeAsync(context, roleManager, userManager);
        }
    }
}
