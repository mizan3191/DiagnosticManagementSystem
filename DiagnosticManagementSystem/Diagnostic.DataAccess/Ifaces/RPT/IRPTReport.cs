using Diagnostic.Domain.RPT;

namespace Diagnostic.DataAccess
{
    public interface IRPTReport
    {
        #region Report
        IList<RPT_ReportListDTO> GetReports_ByPatientId(int patientId);
        IList<RPT_ReportListDTO> GetAllReports();
        RPT_Report? GetReport(int reportId);
        /// <summary>Latest active report saved for a lab order item (null when the test has no report yet).</summary>
        RPT_Report? GetReport_ByTestOrderItemId(int testOrderItemId);
        /// <summary>All active reports whose order item belongs to the given lab order.</summary>
        IList<RPT_Report> GetReports_ByOrderId(int orderId);
        int CreateReport(RPT_Report entity);
        bool UpdateReport(RPT_Report entity);
        #endregion Report

        #region Report Images
        IList<RPT_ReportImage> GetImages_ByReportId(int reportId);
        RPT_ReportImage? GetReportImage(int imageId);
        int AddReportImage(RPT_ReportImage entity);
        bool RemoveReportImage(int imageId);
        #endregion Report Images
    }
}
