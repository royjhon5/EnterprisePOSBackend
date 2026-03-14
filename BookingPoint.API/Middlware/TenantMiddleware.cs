using BookingPoint.API.Services.TenantServices;

namespace BookingPoint.API.Middlware
{
    public class TenantMiddleware
    {
        private readonly RequestDelegate _next;

        public TenantMiddleware(RequestDelegate next) => _next = next;

        public async Task InvokeAsync(HttpContext context, 
            ITenantService tenantService)
        {
            var host = context.Request.Host.Host;
            await tenantService.SetTenantAsync(host);
            await _next(context);
        }
    }
}
