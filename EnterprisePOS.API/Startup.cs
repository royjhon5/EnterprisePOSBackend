using EnterprisePOS.API.Configurations;
using EnterprisePOS.API.Services.TenantServices;
using System.Globalization;

namespace EnterprisePOS.API
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public virtual void ConfigureServices(IServiceCollection services)
        {
            services.AddSignalR();
            services.AddScoped<ITenantService, TenantService>();
            services.AddCors(options =>
            {
                options.AddPolicy(name: "ClientSideDevelopmentOrigin",
                                  policy =>
                                  {
                                      policy.WithOrigins("http://localhost:3000", "https://localhost:3000")
                                      .AllowAnyOrigin()
                                      .AllowAnyMethod()
                                      .AllowAnyHeader();
                                  });
            });
            services.AddHttpContextAccessor();
            services.InstallerServicesInAssembly(Configuration);
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            var culture = CultureInfo.CreateSpecificCulture("en-PH");
            culture.DateTimeFormat.ShortDatePattern = "dd/MM/yyyy";
            CultureInfo.DefaultThreadCurrentCulture = culture;
            app.UseCors(builder => builder
                .AllowAnyHeader()
                .AllowAnyMethod()
                .SetIsOriginAllowed((host) => true)
                .AllowCredentials());
        }
    }
}
