namespace Diagnostic.Common
{
    public static class TimeZoneUtility
    {
        public static string DateTimeNowString => DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
        public static DateTime Now => DateTime.Now;
    }
}
