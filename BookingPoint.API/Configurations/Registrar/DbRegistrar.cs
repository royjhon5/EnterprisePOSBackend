
using EnterprisePOS.API.Configurations;
using EnterprisePOS.API.Domain.DatabaseContext;
using EnterprisePOS.API.Domain.Entities.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace JobPoint.API.Configurations.Registrar
{
    public class DbRegistrar : IRegistrar
    {
        public void RegistrarService(IServiceCollection services, IConfiguration configuration)
        {

            services.AddDbContext<EnterprisePOSDbContext>(options =>
            {
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    sql => sql.MigrationsAssembly("EnterprisePOS.API")
                );
                options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
            });

            services.AddIdentity<ApplicationUser, ApplicationUserRole>(options =>
            {
                options.SignIn.RequireConfirmedAccount = false;
            })
            .AddEntityFrameworkStores<EnterprisePOSDbContext>()
            .AddDefaultTokenProviders();
        }
    }
}
