
using BookingPoint.API.Configurations;
using BookingPoint.API.Domain.DatabaseContext;
using BookingPoint.API.Domain.Entities.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace JobPoint.API.Configurations.Registrar
{
    public class DbRegistrar : IRegistrar
    {
        public void RegistrarService(IServiceCollection services, IConfiguration configuration)
        {

            services.AddDbContext<BookingPointDbContext>(options =>
            {
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    sql => sql.MigrationsAssembly("BookingPoint.API")
                );
                options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
            });

            services.AddIdentity<ApplicationUser, ApplicationUserRole>(options =>
            {
                options.SignIn.RequireConfirmedAccount = false;
            })
            .AddEntityFrameworkStores<BookingPointDbContext>()
            .AddDefaultTokenProviders();
        }
    }
}
