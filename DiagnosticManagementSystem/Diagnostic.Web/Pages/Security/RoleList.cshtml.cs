using Diagnostic.DataAccess;
using Diagnostic.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diagnostic.Web.Pages.Security
{
    [Authorize]
    public class RoleListModel(ISecurity security, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Users;

        public IList<SEC_RoleListDTO> Roles { get; set; } = new List<SEC_RoleListDTO>();

        [TempData]
        public string? SuccessMessage { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        private readonly ISecurity m_Security = security;
        private readonly IDbLogger m_Log = logger;

        private int CurrentRoleId => int.TryParse(User.FindFirst(SecurityClaims.RoleIdClaim)?.Value, out int id) ? id : 0;

        public void OnGet()
        {
            try
            {
                Roles = m_Security.GetAllRolesWithCounts();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        public IActionResult OnPostDelete(int id)
        {
            try
            {
                if (id == CurrentRoleId)
                {
                    ErrorMessage = "You cannot delete the role you are signed in with.";
                    return RedirectToPage(Navigator.SECRoleList);
                }

                SEC_Role? role = m_Security.GetRole(id);
                if (role == null)
                {
                    ErrorMessage = "Role not found.";
                    return RedirectToPage(Navigator.SECRoleList);
                }

                if (m_Security.GetUserCountByRoleId(id) > 0)
                {
                    ErrorMessage = $"Role '{role.RoleName}' cannot be deleted because users are assigned to it.";
                    return RedirectToPage(Navigator.SECRoleList);
                }

                m_Security.DeleteRole(id);
                SuccessMessage = $"Role '{role.RoleName}' deleted.";
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                ErrorMessage = "Could not delete the role.";
            }
            return RedirectToPage(Navigator.SECRoleList);
        }
    }
}
