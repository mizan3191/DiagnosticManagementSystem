using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.HR;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.HR
{
    [Authorize]
    public class HRStaffEditModel(IHRStaff staffMangr, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Staff;
        [BindProperty]
        public HR_Staff? Staff { get; set; }
        public string SuccessMessage { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;

        private readonly IHRStaff m_Staff = staffMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet(int id)
        {
            try
            {
                Staff = m_Staff.GetStaff(id);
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
                if (Staff == null) return NotFound();

                Staff.Phone = (Staff.Phone ?? string.Empty).Trim();
                if (!PhoneValidator.IsValidOrEmpty(Staff.Phone))
                {
                    ErrorMessage = PhoneValidator.Message;
                    return Page();
                }

                bool updated = m_Staff.UpdateStaff(Staff);
                if (updated)
                {
                    SuccessMessage = "Staff updated successfully.";
                    Staff = m_Staff.GetStaff(Staff.Id);
                }
                else
                {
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
