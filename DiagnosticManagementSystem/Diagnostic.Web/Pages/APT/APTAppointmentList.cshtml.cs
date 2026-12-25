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

        /// <summary>Doctor name when a doctor login is viewing only their own list.</summary>
        public string DoctorFilterName { get; set; } = string.Empty;

        /// <summary>True when the signed-in account is a doctor login (list is filtered to their own patients).</summary>
        public bool DoctorMode => IsDoctorLogin;

        private readonly IAPTAppointment m_Apt = aptMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet()
        {
            try
            {
                if (IsDoctorLogin)
                {
                    // A doctor only ever sees the patients booked under their own name
                    AppointmentList = m_Apt.GetAppointments_ByDoctorId(CurrentDoctorId!.Value);
                    DoctorFilterName = User.FindFirst("fullname")?.Value ?? string.Empty;
                }
                else
                {
                    AppointmentList = m_Apt.GetAllAppointments();
                }
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }
    }
}
