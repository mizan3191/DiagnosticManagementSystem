using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.PT;
using Microsoft.AspNetCore.Authorization;
using System.Text.RegularExpressions;

namespace Diagnostic.Web.Pages.PT
{
    [Authorize]
    public class PTPatientEditModel(IPTPatient patientMangr, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Patients;
        public PT_Patient? Patient { get; set; }

        /// <summary>Single "Name" field typed on the form; split into FirstName / LastName when saved.</summary>
        [BindProperty]
        public string FullName { get; set; } = string.Empty;

        public string SuccessMessage { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;

        private readonly IPTPatient m_Patient = patientMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet(int id)
        {
            try
            {
                Patient = m_Patient.GetPatient(id);
                if (Patient != null) FullName = $"{Patient.FirstName} {Patient.LastName}".Trim();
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

                string name = Regex.Replace(FullName ?? string.Empty, @"\s+", " ").Trim();
                if (name.Length == 0)
                {
                    Patient = patient;
                    FullName = name;
                    ErrorMessage = "Patient name is required.";
                    return Page();
                }

                patient.Phone = (patient.Phone ?? string.Empty).Trim();
                if (!PTPatientRegisterModel.IsValidPhone(patient.Phone))
                {
                    Patient = patient;
                    FullName = name;
                    ErrorMessage = "Phone number must start with 0 and be exactly 11 digits (e.g. 01712345678).";
                    return Page();
                }

                PTPatientRegisterModel.SplitName(name, out string first, out string last);
                patient.FirstName = first;
                patient.LastName = last;

                // Email and photo are no longer on the edit form — keep whatever is already stored
                PT_Patient? existing = m_Patient.GetPatient(patient.Id);
                if (existing != null)
                {
                    patient.Email = existing.Email;
                    patient.Photo = existing.Photo;
                }

                patient.RecordedBy = User.Identity?.Name ?? "system";
                bool updated = m_Patient.UpdatePatient(patient);

                if (updated)
                {
                    SuccessMessage = "Patient updated successfully.";
                    Patient = m_Patient.GetPatient(patient.Id);
                    FullName = Patient != null ? $"{Patient.FirstName} {Patient.LastName}".Trim() : name;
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
