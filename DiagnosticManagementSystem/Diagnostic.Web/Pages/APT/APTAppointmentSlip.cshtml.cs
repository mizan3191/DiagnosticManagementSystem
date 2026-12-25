using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.APT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diagnostic.Web.Pages.APT
{
    [Authorize]
    public class APTAppointmentSlipModel(IAPTAppointment appointmentMangr, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Appointments;
        public APT_AppointmentDetailDTO? Detail { get; set; }

        /// <summary>True when opened with ?print=1 (from a "Print" button in a new tab) — triggers the print dialog on load.</summary>
        public bool AutoPrint { get; set; }

        private readonly IAPTAppointment m_Appointment = appointmentMangr;
        private readonly IDbLogger m_Log = logger;

        public IActionResult OnGet(int id)
        {
            try
            {
                AutoPrint = string.Equals(Request.Query["print"], "1", StringComparison.OrdinalIgnoreCase);
                Detail = m_Appointment.GetAppointmentDetail(id);
                if (Detail != null && IsDoctorLogin && Detail.DoctorId != CurrentDoctorId)
                {
                    return RedirectToPage("/Security/AccessDenied", new { module = ModuleKey });
                }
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
