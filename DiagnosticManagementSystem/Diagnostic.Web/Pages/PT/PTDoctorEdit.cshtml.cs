using Diagnostic.Common;
using Diagnostic.DataAccess;
using Diagnostic.Domain.PT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diagnostic.Web.Pages.PT
{
    [Authorize]
    public class PTDoctorEditModel(IPTPatient patientMangr, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Patients;

        [BindProperty]
        public Doctor Doctor { get; set; } = new();

        public bool IsEdit => Doctor.Id > 0;
        public string ErrorMessage { get; set; } = string.Empty;

        private readonly IPTPatient m_Patient = patientMangr;
        private readonly IDbLogger m_Log = logger;

        public IActionResult OnGet(int? id)
        {
            try
            {
                if (id.HasValue && id.Value > 0)
                {
                    Doctor? existing = m_Patient.GetDoctor(id.Value);
                    if (existing == null)
                    {
                        ErrorMessage = "Doctor not found.";
                        return Page();
                    }
                    Doctor = existing;
                }
                else
                {
                    Doctor.IsActive = true;
                }
                return Page();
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
                if (string.IsNullOrWhiteSpace(Doctor.FirstName))
                    return Fail("First name is required.");
                if (string.IsNullOrWhiteSpace(Doctor.LastName))
                    return Fail("Last name is required.");

                Doctor.FirstName = Doctor.FirstName.Trim();
                Doctor.LastName = Doctor.LastName.Trim();
                Doctor.Degree = string.IsNullOrWhiteSpace(Doctor.Degree) ? null : Doctor.Degree.Trim();
                Doctor.Specialization = string.IsNullOrWhiteSpace(Doctor.Specialization) ? null : Doctor.Specialization.Trim();
                Doctor.CurrentWorkplace = string.IsNullOrWhiteSpace(Doctor.CurrentWorkplace) ? null : Doctor.CurrentWorkplace.Trim();
                Doctor.Designation = string.IsNullOrWhiteSpace(Doctor.Designation) ? null : Doctor.Designation.Trim();
                Doctor.BMDCRegNo = string.IsNullOrWhiteSpace(Doctor.BMDCRegNo) ? null : Doctor.BMDCRegNo.Trim();
                Doctor.Email = string.IsNullOrWhiteSpace(Doctor.Email) ? null : Doctor.Email.Trim();
                Doctor.Phone = (Doctor.Phone ?? string.Empty).Trim();

                if (!PhoneValidator.IsValidOrEmpty(Doctor.Phone))
                    return Fail(PhoneValidator.Message);
                if (Doctor.ConsultationFee < 0)
                    return Fail("Consultation fee cannot be negative.");

                string userName = User.Identity?.Name ?? "system";

                if (IsEdit)
                {
                    Doctor.RecordedBy = string.IsNullOrWhiteSpace(Doctor.RecordedBy) ? userName : Doctor.RecordedBy;
                    if (!m_Patient.UpdateDoctor(Doctor))
                        return Fail("Update failed. Please try again.");
                    TempData["SuccessMessage"] = $"Dr. {Doctor.FirstName} {Doctor.LastName} updated successfully.";
                }
                else
                {
                    Doctor.RecordedBy = userName;
                    Doctor.RecordedOn = DateTime.Now;
                    m_Patient.CreateDoctor(Doctor);
                    TempData["SuccessMessage"] = $"Dr. {Doctor.FirstName} {Doctor.LastName} added successfully.";
                }

                return RedirectToPage(Navigator.PTDoctorList);
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                ErrorMessage = "An error occurred while saving the doctor. Please check the details and try again.";
                return Page();
            }
        }

        private IActionResult Fail(string message)
        {
            ErrorMessage = message;
            return Page();
        }
    }
}
