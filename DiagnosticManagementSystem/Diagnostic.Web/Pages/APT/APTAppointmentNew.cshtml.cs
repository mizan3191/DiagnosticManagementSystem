using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.APT;
using Diagnostic.Domain.PT;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.APT
{
    [Authorize]
    public class APTAppointmentNewModel(
        IAPTAppointment appointmentMangr,
        IPTPatient patientMangr,
        IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Appointments;
        [BindProperty]
        public APT_Appointment Appointment { get; set; } = new();
        public IList<PT_PatientListDTO> PatientList { get; set; } = new List<PT_PatientListDTO>();
        public IList<DoctorListDTO> DoctorList { get; set; } = new List<DoctorListDTO>();
        public string SuccessMessage { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;

        private readonly IAPTAppointment m_Appointment = appointmentMangr;
        private readonly IPTPatient m_Patient = patientMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet(int? patientId)
        {
            try
            {
                LoadDropdowns();
                Appointment.AppointmentDate = DateTime.Today;
                if (patientId.HasValue)
                    Appointment.PatientId = patientId.Value;
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        public IActionResult OnPost()
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    LoadDropdowns();
                    ErrorMessage = "Please fix validation errors.";
                    return Page();
                }

                Appointment.StatusLookupId = 1; // Pending
                Appointment.RecordedBy = User.Identity?.Name ?? "system";
                int newId = m_Appointment.CreateAppointment(Appointment);

                return RedirectToPage("/APT/APTAppointmentDetail", new { id = newId });
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        private void LoadDropdowns()
        {
            PatientList = m_Patient.GetAllPatients();
            DoctorList = m_Patient.GetAllDoctors();
        }
    }
}
