using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.PT;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.PT
{
    [Authorize]
    public class PTPatientEditModel(IPTPatient patientMangr, IDbLogger logger) : SecurityPage
    {
        public PT_Patient? Patient { get; set; }
        public string SuccessMessage { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;

        private readonly IPTPatient m_Patient = patientMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet(int id)
        {
            try
            {
                Patient = m_Patient.GetPatient(id);
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        public IActionResult OnPost(PT_Patient patient)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    Patient = patient;
                    ErrorMessage = "Please fix validation errors.";
                    return Page();
                }

                patient.RecordedBy = User.Identity?.Name ?? "system";
                bool updated = m_Patient.UpdatePatient(patient);

                if (updated)
                {
                    SuccessMessage = "Patient updated successfully.";
                    Patient = m_Patient.GetPatient(patient.Id);
                }
                else
                {
                    Patient = patient;
                    ErrorMessage = "Update failed. Please try again.";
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
