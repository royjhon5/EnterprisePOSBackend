using Hangfire.Dashboard;

namespace EnterprisePOS.API.HangfireDashboard
{
    public class EnterprisePOSHangfireDashboard : IDashboardAuthorizationFilter
    {
        public bool Authorize(DashboardContext context) => true;
    }
}
