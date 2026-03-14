using EnterprisePOS.API.Domain.DatabaseContext;
using EnterprisePOS.API.Domain.DataSeed;
using EnterprisePOS.API.Domain.Entities.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace EnterprisePOS.API.Extensions
{
    public static class MigrationExtensions
    {
        public static async Task ApplyMigrations(this IApplicationBuilder app)
        {
            using IServiceScope scope = app.ApplicationServices.CreateAsyncScope();
            using EnterprisePOSDbContext context = scope.ServiceProvider.GetRequiredService<EnterprisePOSDbContext>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationUserRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            await Seed.InitializeAsync(context, roleManager, userManager);
        }
    }
}
