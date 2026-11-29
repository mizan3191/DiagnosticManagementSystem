using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.APT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diagnostic.Web.Pages
{
    [Authorize]
    public class IndexModel(IAPTAppointment aptMangr, IDbLogger logger) : SecurityPage
    {
        public int TotalPatients { get; set; }
        public int TodayAppointments { get; set; }
        public int PendingTests { get; set; }
        public decimal TodayRevenue { get; set; }
        public IList<APT_AppointmentListDTO> TodayAppointmentList { get; set; } = new List<APT_AppointmentListDTO>();

        private readonly IAPTAppointment m_Apt = aptMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet()
        {
            try
            {
                TodayAppointmentList = m_Apt.GetAppointments_ByDate(DateTime.Today);
                TodayAppointments = TodayAppointmentList.Count;
                TotalPatients = 0;
                PendingTests = 0;
                TodayRevenue = 0;
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }
    }
}
