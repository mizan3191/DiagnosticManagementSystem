using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.HR;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.HR
{
    [Authorize]
    public class HRStaffRegisterModel(IHRStaff staffMangr, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Staff;
        [BindProperty]
        public HR_Staff Staff { get; set; } = new();
        public string SuccessMessage { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;

        private readonly IHRStaff m_Staff = staffMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet()
        {
            Staff.JoiningDate = DateTime.Today;
        }

        public IActionResult OnPost()
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    ErrorMessage = "Please fix validation errors.";
                    return Page();
                }

                Staff.Phone = (Staff.Phone ?? string.Empty).Trim();
                if (!PhoneValidator.IsValidOrEmpty(Staff.Phone))
                {
                    ErrorMessage = PhoneValidator.Message;
                    return Page();
                }

                Staff.RecordedBy = User.Identity?.Name ?? "system";
                int newId = m_Staff.CreateStaff(Staff);
                SuccessMessage = $"{Staff.FirstName} {Staff.LastName} registered successfully!";
                Staff = new HR_Staff { JoiningDate = DateTime.Today };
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
