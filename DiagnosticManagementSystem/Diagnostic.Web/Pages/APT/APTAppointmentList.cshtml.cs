using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.APT;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.APT
{
    [Authorize]
    public class APTAppointmentListModel(IAPTAppointment aptMangr, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Appointments;
        public IList<APT_AppointmentListDTO> AppointmentList { get; set; } = new List<APT_AppointmentListDTO>();

        private readonly IAPTAppointment m_Apt = aptMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet()
        {
            try
            {
                AppointmentList = m_Apt.GetAllAppointments();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }
    }
}
