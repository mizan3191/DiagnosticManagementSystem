using Diagnostic.DataAccess.Ifaces.Common;
using System.Diagnostics;

namespace Diagnostic.DataAccess.Managers.Common
{
    public class DbLogger : BaseDataManager, IDbLogger
    {
        public DbLogger(DiagnosticDbConModel context) : base(context) { }


        public void InfoEntry(string username, string message)
        {
            System.Diagnostics.Debug.WriteLine($"[INFO] User:{username} | {message}");
        }

        public void CriticalEntry(string user, string errMessage)
        {
            try
            {
                ErrorLog eLog = new ErrorLog()
                {
                    Error = errMessage,
                    LoggedBy = user,
                    LoggedOn = DateTime.Now
                };

                AddUpdateEntity(eLog);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                throw;
            }
        }



        public IList<ErrorLog> GetAllErrorLogs()
        {
            return dbModel.ErrorLogs
                          .AsNoTracking()
                          .OrderByDescending(e => e.LoggedOn)
                          .ToList();
        }
    }
}
