namespace Diagnostic.Common
{
    public class DbLogger : IDbLogger
    {
        public void CriticalEntry(string username, string message)
        {
            // Write to DB log table or file
            System.Diagnostics.Debug.WriteLine($"[CRITICAL] User:{username} | {message}");
        }
        public void InfoEntry(string username, string message)
        {
            System.Diagnostics.Debug.WriteLine($"[INFO] User:{username} | {message}");
        }
    }
}
