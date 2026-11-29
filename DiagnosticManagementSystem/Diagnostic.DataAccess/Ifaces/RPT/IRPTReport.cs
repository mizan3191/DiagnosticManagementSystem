using Diagnostic.Domain.RPT;

namespace Diagnostic.DataAccess
{
    public interface IRPTReport
    {
        #region Report
        IList<RPT_ReportListDTO> GetReports_ByPatientId(int patientId);
        IList<RPT_ReportListDTO> GetAllReports();
        RPT_Report? GetReport(int reportId);
        int CreateReport(RPT_Report entity);
        bool UpdateReport(RPT_Report entity);
        #endregion Report
    }
}
