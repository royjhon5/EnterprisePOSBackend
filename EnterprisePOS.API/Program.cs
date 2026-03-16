using Hangfire;
using Hangfire.Dashboard;
using EnterprisePOS.API.HangfireDashboard;
using EnterprisePOS.API.Extensions;
using EnterprisePOS.API.Middlware;

namespace EnterprisePOS.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";

            var builder = WebApplication.CreateBuilder(args);

            builder.Host.ConfigureAppConfiguration((context, config) =>
            {
                config.Sources.Clear();
                config.AddJsonFile("appsettings.json", optional: true, reloadOnChange: false);
                config.AddJsonFile($"appsettings.{env}.json", optional: true, reloadOnChange: false);
                config.AddEnvironmentVariables();
            }).UseDefaultServiceProvider((_, options) =>
            {
                options.ValidateScopes = false;
            });

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.WebHost.ConfigureKestrel(serverOptions =>
            {
                var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
                serverOptions.ListenAnyIP(int.Parse(port));
            });

            var startup = new Startup(builder.Configuration);
            startup.ConfigureServices(builder.Services);

            builder.Services.AddAuthorization();

            var app = builder.Build();

            app.UseCors("ClientSideDevelopmentOrigin");
            app.UseHttpsRedirection();
            app.UseMiddleware<TenantMiddleware>();
            app.UseMiddleware<GlobalExceptionMiddleware>();
            //app.ApplyMigrations().GetAwaiter().GetResult();
            app.UseRouting();
            app.UseCookiePolicy();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseSwagger();
            app.UseSwaggerUI();

            //app.UseEndpoints(endpoints =>
            //{
            //    endpoints.MapControllers();
            //    endpoints.MapHangfireDashboard("/hangfire", new DashboardOptions
            //    {
            //        Authorization = new List<IDashboardAuthorizationFilter>
            //        {
            //            new EnterprisePOSHangfireDashboard()
            //        }
            //    });
            //});

            app.Run();
        }
    }
}