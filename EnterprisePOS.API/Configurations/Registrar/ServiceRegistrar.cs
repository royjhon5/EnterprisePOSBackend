using EnterprisePOS.API.Configurations;
using EnterprisePOS.API.Services;
using EnterprisePOS.API.Services.BlobStorageServices;
using Microsoft.AspNetCore.Identity;

namespace JobPoint.API.Configurations.Registrar
{
    public class ServiceRegistrar : IRegistrar
    {
        public void RegistrarService(IServiceCollection services, IConfiguration configuration)
        {
            services.Scan(scan => scan
                             .FromAssemblies(
                                 typeof(IService).Assembly)
                             .AddClasses()
                             .AsImplementedInterfaces());

            services.Configure<DataProtectionTokenProviderOptions>(options =>
            {
                options.TokenLifespan = TimeSpan.FromMinutes(10);
            });
            services.AddAuthorization(options =>
            options.AddPolicy("TwoFactorEnabled",
            x => x.RequireClaim("amr", "mfa")));
            services.AddControllers().AddNewtonsoftJson();
            services.AddScoped<IStorageBlobService, StorageBlobService>();
        }
    }
}
