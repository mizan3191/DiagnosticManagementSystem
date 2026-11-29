using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.PT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diagnostic.Web.Pages.PT
{
    [Authorize]
    public class PTPatientRegisterModel(IPTPatient patientMangr, IDbLogger logger) : SecurityPage
    {
        [BindProperty]
        public PT_Patient Patient { get; set; } = new();
        public string NextPatientCode { get; set; } = string.Empty;
        public string? SuccessMessage { get; set; }
        public string? ErrorMessage { get; set; }

        private readonly IPTPatient m_Patient = patientMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet()
        {
            try
            {
                NextPatientCode = m_Patient.GetNextPatientCode();
                Patient.DateOfBirth = DateTime.Today.AddYears(-25);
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
                Patient.PatientCode = m_Patient.GetNextPatientCode();
                Patient.RecordedBy = User.Identity?.Name ?? "unknown";
                Patient.RecordedOn = DateTime.Now;
                Patient.IsActive = true;

                int newId = m_Patient.CreatePatient(Patient);
                return RedirectToPage("/PT/PTPatientProfile", new { patientId = newId });
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                ErrorMessage = "An error occurred while saving. Please try again.";
                NextPatientCode = m_Patient.GetNextPatientCode();
                return Page();
            }
        }
    }
}
