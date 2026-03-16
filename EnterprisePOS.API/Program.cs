
using Hangfire.Dashboard;
using Hangfire;
using EnterprisePOS.API.HangfireDashboard;
using EnterprisePOS.API.Extensions;
using EnterprisePOS.API.Middlware;

namespace EnterprisePOS.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
            if (string.IsNullOrEmpty(env)) throw new ArgumentNullException("Environment not found!");

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Host.ConfigureAppConfiguration(config =>
            {
                config.AddJsonFile("appsettings.json", true);
                config.AddJsonFile($"appsettings.{env}.json", true);
                config.AddEnvironmentVariables();
            }).UseDefaultServiceProvider(
                   (_, options) => { options.ValidateScopes = false; });
            //builder.WebHost.ConfigureKestrel(serverOptions =>
            //{
            //    var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
            //    serverOptions.ListenAnyIP(int.Parse(port));
            //});
            var startup = new Startup(builder.Configuration);
            startup.ConfigureServices(builder.Services);
            builder.Services.AddAuthorization();
            var app = builder.Build();
            app.UseCors("ClientSideDevelopmentOrigin");
            app.UseHttpsRedirection();
            app.UseMiddleware<TenantMiddleware>();
            app.UseMiddleware<GlobalExceptionMiddleware>();
            app.ApplyMigrations().GetAwaiter().GetResult();
            app.UseRouting();
            app.UseHttpsRedirection();
            app.UseCookiePolicy();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseSwagger();
            app.UseSwaggerUI();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapHangfireDashboard("/hangfire", new DashboardOptions()
                {
                    Authorization = new List<IDashboardAuthorizationFilter> { new EnterprisePOSHangfireDashboard() }
                });
            });

            app.Run();
        }
    }
}
