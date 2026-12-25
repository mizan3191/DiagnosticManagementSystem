using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.PT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;

namespace Diagnostic.Web.Pages.PT
{
    [Authorize]
    public class PTPatientRegisterModel(IPTPatient patientMangr, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Patients;

        [BindProperty]
        public PT_Patient Patient { get; set; } = new();

        /// <summary>Single "Name" field typed on the form; split into FirstName / LastName when saved.</summary>
        [BindProperty]
        public string FullName { get; set; } = string.Empty;

        /// <summary>Age given at registration (years + months). Date of Birth is derived from it.</summary>
        [BindProperty]
        public int? AgeYears { get; set; }

        [BindProperty]
        public int? AgeMonths { get; set; }

        public string NextPatientCode { get; set; } = string.Empty;
        public string SuccessMessage { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;

        private readonly IPTPatient m_Patient = patientMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet()
        {
            try
            {
                NextPatientCode = m_Patient.PeekNextPatientCode();
                // Default age 25 years 0 months (Date of Birth = today − 25 years), same default as before
                AgeYears = 25;
                AgeMonths = 0;
                Patient.DateOfBirth = AgeToDateOfBirth(25, 0, DateTime.Today);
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
                FullName = Regex.Replace(FullName ?? string.Empty, @"\s+", " ").Trim();
                Patient.Phone = (Patient.Phone ?? string.Empty).Trim();
                Patient.Address = (Patient.Address ?? string.Empty).Trim();

                NextPatientCode = m_Patient.PeekNextPatientCode();

                // Date of Birth is calculated from the entered age (years + months)
                int years = AgeYears ?? 0;
                int months = AgeMonths ?? 0;
                if (years < 0 || years > 130 || months < 0 || months > 11)
                {
                    ErrorMessage = "Enter a valid age — years 0 to 130 and months 0 to 11.";
                    Patient.DateOfBirth = AgeToDateOfBirth(Math.Clamp(years, 0, 130), Math.Clamp(months, 0, 11), DateTime.Today);
                    return Page();
                }
                Patient.DateOfBirth = AgeToDateOfBirth(years, months, DateTime.Today);

                if (FullName.Length == 0)
                {
                    ErrorMessage = "Patient name is required.";
                    return Page();
                }

                if (!IsValidPhone(Patient.Phone))
                {
                    ErrorMessage = "Phone number must start with 0 and be exactly 11 digits (e.g. 01712345678).";
                    return Page();
                }

                SplitName(FullName, out string first, out string last);
                Patient.FirstName = first;
                Patient.LastName = last;
                Patient.Email = null; // email is not collected at registration
                Patient.PatientCode = m_Patient.GetNextPatientCode();
                Patient.RecordedBy = User.Identity?.Name ?? "unknown";
                Patient.RecordedOn = DateTime.Now;
                Patient.IsActive = true;

                int newId = m_Patient.CreatePatient(Patient);
                return RedirectToPage("/PT/PTPatientProfile", new { id = newId });
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                ErrorMessage = "An error occurred while saving. Please try again.";
                NextPatientCode = m_Patient.PeekNextPatientCode();
                return Page();
            }
        }

        /// <summary>Converts "X years Y months" (as of <paramref name="asOf"/>) into a Date of Birth.</summary>
        public static DateTime AgeToDateOfBirth(int years, int months, DateTime asOf)
        {
            int totalMonths = Math.Max(0, years) * 12 + Math.Max(0, months);
            int currentTotal = asOf.Year * 12 + (asOf.Month - 1);
            int target = currentTotal - totalMonths;
            int targetYear = target / 12;
            int targetMonth = target % 12 + 1;
            int day = Math.Min(asOf.Day, DateTime.DaysInMonth(targetYear, targetMonth));
            return new DateTime(targetYear, targetMonth, day);
        }

        /// <summary>Phone must be 11 digits starting with 0.</summary>
        public static bool IsValidPhone(string? phone) => PhoneValidator.IsValid(phone);

        /// <summary>"Rahim Uddin" → First "Rahim", Last "Uddin"; a single word stays as the first name.</summary>
        public static void SplitName(string fullName, out string firstName, out string lastName)
        {
            string name = (fullName ?? string.Empty).Trim();
            int idx = name.IndexOf(' ');
            if (idx < 0)
            {
                firstName = name;
                lastName = string.Empty;
                return;
            }
            firstName = name[..idx].Trim();
            lastName = name[(idx + 1)..].Trim();
        }
    }
}
