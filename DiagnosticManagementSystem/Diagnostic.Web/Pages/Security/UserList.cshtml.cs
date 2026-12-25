using Diagnostic.DataAccess;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Diagnostic.Web.Pages.Security
{
    [Authorize]
    public class UserListModel(ISecurity security, IHRStaff staffMangr, IPTPatient patientMangr, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Users;

        public IList<SEC_UserListDTO> Users { get; set; } = new List<SEC_UserListDTO>();

        [TempData]
        public string? SuccessMessage { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        private readonly ISecurity m_Security = security;
        private readonly IHRStaff m_Staff = staffMangr;
        private readonly IPTPatient m_Patient = patientMangr;
        private readonly IDbLogger m_Log = logger;

        private int CurrentUserId => int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int id) ? id : 0;

        public void OnGet()
        {
            try
            {
                Users = m_Security.GetAllUsers();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        public IActionResult OnPostToggle(int id)
        {
            try
            {
                if (id == CurrentUserId)
                {
                    ErrorMessage = "You cannot deactivate your own account.";
                    return RedirectToPage(Navigator.SECUserList);
                }

                SEC_User? user = m_Security.GetUser(id);
                if (user == null)
                {
                    ErrorMessage = "User not found.";
                    return RedirectToPage(Navigator.SECUserList);
                }

                user.IsActive = !user.IsActive;
                m_Security.UpdateUser(user, null);

                var staff = m_Staff.GetStaffByUserId(user.Id);
                if (staff != null)
                {
                    staff.IsActive = user.IsActive;
                    m_Staff.UpdateStaff(staff);
                }

                int? doctorId = user.DoctorId ?? staff?.DoctorId;
                if (doctorId is > 0)
                {
                    var doc = m_Patient.GetDoctor(doctorId.Value);
                    if (doc != null)
                    {
                        doc.IsActive = user.IsActive;
                        m_Patient.UpdateDoctor(doc);
                    }
                }

                SuccessMessage = $"User '{user.UserName}' is now {(user.IsActive ? "active" : "inactive")}.";
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                ErrorMessage = "Could not update the user status.";
            }
            return RedirectToPage(Navigator.SECUserList);
        }

        public IActionResult OnPostDelete(int id)
        {
            try
            {
                if (id == CurrentUserId)
                {
                    ErrorMessage = "You cannot delete your own account.";
                    return RedirectToPage(Navigator.SECUserList);
                }

                SEC_User? user = m_Security.GetUser(id);
                if (user == null)
                {
                    ErrorMessage = "User not found.";
                    return RedirectToPage(Navigator.SECUserList);
                }

                m_Security.DeleteUser(id);
                SuccessMessage = $"User '{user.UserName}' deleted.";
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                ErrorMessage = "Could not delete the user.";
            }
            return RedirectToPage(Navigator.SECUserList);
        }
    }
}
