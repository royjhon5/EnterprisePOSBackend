namespace EnterprisePOS.API.Extensions
{
    public static class DateTimeExtensions
    {
        public static DateTimeOffset TimeZone(this DateTime date, string TimeZone = "Singapore Standard Time")
        {
            TimeZoneInfo tz = TimeZoneInfo.FindSystemTimeZoneById(TimeZone);
            return TimeZoneInfo.ConvertTimeFromUtc(date, tz);
        }
    }
}
