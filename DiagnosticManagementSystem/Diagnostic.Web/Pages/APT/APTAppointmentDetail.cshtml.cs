using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.APT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diagnostic.Web.Pages.APT
{
    [Authorize]
    public class APTAppointmentDetailModel(IAPTAppointment appointmentMangr, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Appointments;
        public APT_AppointmentDetailDTO? Detail { get; set; }
        public string SuccessMessage { get; set; } = string.Empty;

        /// <summary>True right after a new booking was created (redirect from APTAppointmentNew).</summary>
        public bool JustBooked { get; set; }

        private readonly IAPTAppointment m_Appointment = appointmentMangr;
        private readonly IDbLogger m_Log = logger;

        public IActionResult OnGet(int id, bool booked = false)
        {
            try
            {
                Detail = m_Appointment.GetAppointmentDetail(id);
                if (Detail == null)
                {
                    return Page();
                }

                // A doctor login may only open appointments booked under their own name
                if (IsDoctorLogin && Detail.DoctorId != CurrentDoctorId)
                {
                    return RedirectToPage("/Security/AccessDenied", new { module = ModuleKey });
                }

                JustBooked = booked;
                if (booked)
                {
                    SuccessMessage = "Appointment booked successfully.";
                }
                return Page();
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
                Detail = m_Appointment.GetAppointmentDetail(appointmentId);
                if (Detail == null)
                {
                    return Page();
                }

                if (IsDoctorLogin && Detail.DoctorId != CurrentDoctorId)
                {
                    return RedirectToPage("/Security/AccessDenied", new { module = ModuleKey });
                }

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
