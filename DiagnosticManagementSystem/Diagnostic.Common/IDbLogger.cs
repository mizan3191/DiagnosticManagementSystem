namespace Diagnostic.Common
{
    public interface IDbLogger
    {
        void CriticalEntry(string username, string message);
        void InfoEntry(string username, string message);
    }
}
