using Hangfire.Dashboard;

namespace BookingPoint.API.HangfireDashboard
{
    public class BookingPointHangfireDashboard : IDashboardAuthorizationFilter
    {
        public bool Authorize(DashboardContext context) => true;
    }
}
