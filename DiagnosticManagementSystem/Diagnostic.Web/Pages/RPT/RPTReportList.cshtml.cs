using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.RPT;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.RPT
{
    [Authorize]
    public class RPTReportListModel(IRPTReport reportMangr, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Reports;
        public IList<RPT_ReportListDTO> ReportList { get; set; } = new List<RPT_ReportListDTO>();

        private readonly IRPTReport m_Report = reportMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet()
        {
            try
            {
                ReportList = m_Report.GetAllReports();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }
    }
}
