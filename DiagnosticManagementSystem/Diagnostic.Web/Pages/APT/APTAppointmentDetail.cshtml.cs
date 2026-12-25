using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.APT;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.APT
{
    [Authorize]
    public class APTAppointmentDetailModel(IAPTAppointment appointmentMangr, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Appointments;
        public APT_AppointmentDetailDTO? Detail { get; set; }
        public string SuccessMessage { get; set; } = string.Empty;

        private readonly IAPTAppointment m_Appointment = appointmentMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet(int id)
        {
            try
            {
                Detail = m_Appointment.GetAppointmentDetail(id);
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        public IActionResult OnPost(int appointmentId, int newStatus)
        {
            try
            {
                m_Appointment.UpdateAppointmentStatus(appointmentId, newStatus, User.Identity?.Name ?? "system");
                SuccessMessage = "Status updated successfully.";
                Detail = m_Appointment.GetAppointmentDetail(appointmentId);
                return Page();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }
    }
}
