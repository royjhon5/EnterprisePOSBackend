using EnterprisePOS.API.Services.TenantServices;

namespace EnterprisePOS.API.Middlware
{
    public class TenantMiddleware
    {
        private readonly RequestDelegate _next;

        public TenantMiddleware(RequestDelegate next) => _next = next;

        public async Task InvokeAsync(HttpContext context, ITenantService tenantService)
        {
            var path = context.Request.Path.Value ?? "";
            if (path.StartsWith("/swagger"))
            {
                await _next(context);
                return;
            }

            var host = context.Request.Host.Host;

            try
            {
                await tenantService.SetTenantAsync(host);
            }
            catch
            {
                // fallback tenant
            }

            await _next(context);
        }
    }
}
