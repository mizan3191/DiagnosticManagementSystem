using Diagnostic.DataAccess;
using Diagnostic.Domain.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Diagnostic.Web.Pages.Security
{
    [Authorize]
    public class ManageUserPermissionsModel(ISecurity security, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Users;

        [BindProperty]
        public int UserId { get; set; }

        [BindProperty]
        public List<string> SelectedModules { get; set; } = new List<string>();

        public IList<SEC_UserListDTO> AllUsers { get; set; } = new List<SEC_UserListDTO>();
        public SEC_UserListDTO? SelectedUser { get; set; }
        public HashSet<string> RoleModuleKeys { get; set; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        public IReadOnlyList<ModuleInfo> Modules => SecurityModules.All;
        public bool HasCustomPermissions { get; set; }
        public bool IsSelf => SelectedUser != null && SelectedUser.Id == CurrentUserId;

        [TempData]
        public string? SuccessMessage { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        private readonly ISecurity m_Security = security;
        private readonly IDbLogger m_Log = logger;

        private int CurrentUserId => int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int id) ? id : 0;

        public IActionResult OnGet(int? userId)
        {
            try
            {
                LoadData(userId ?? 0);
                return Page();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        public IActionResult OnPostSwitchUser()
        {
            return RedirectToPage(Navigator.SECManageUserPermissions, new { userId = UserId > 0 ? UserId : (int?)null });
        }

        public IActionResult OnPostSave()
        {
            try
            {
                if (UserId <= 0)
                {
                    ErrorMessage = "Please select a user first.";
                    return RedirectToPage(Navigator.SECManageUserPermissions);
                }

                SEC_User? user = m_Security.GetUser(UserId);
                if (user == null)
                {
                    ErrorMessage = "User not found.";
                    return RedirectToPage(Navigator.SECManageUserPermissions);
                }

                var roleSet = new HashSet<string>(m_Security.GetPermissionsByRoleId(user.RoleId), StringComparer.OrdinalIgnoreCase);
                var chosen = (SelectedModules ?? new List<string>())
                    .Where(k => roleSet.Contains(k))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                if (user.Id == CurrentUserId && roleSet.Contains(SecurityModules.Users) && !chosen.Contains(SecurityModules.Users))
                {
                    ErrorMessage = "You cannot remove the Users & Roles permission from your own account.";
                    return RedirectToPage(Navigator.SECManageUserPermissions, new { userId = UserId });
                }

                m_Security.SaveUserPermissions(user.Id, chosen);
                SuccessMessage = $"Custom permissions saved for '{user.UserName}' ({chosen.Count} of {roleSet.Count} role modules). Changes apply immediately on their next click.";
                return RedirectToPage(Navigator.SECManageUserPermissions, new { userId = UserId });
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                ErrorMessage = "Failed to save user permissions. Please try again.";
                return RedirectToPage(Navigator.SECManageUserPermissions, new { userId = UserId > 0 ? UserId : (int?)null });
            }
        }

        public IActionResult OnPostResetToRole(int userId)
        {
            try
            {
                SEC_User? user = m_Security.GetUser(userId);
                if (user == null)
                {
                    ErrorMessage = "User not found.";
                    return RedirectToPage(Navigator.SECManageUserPermissions);
                }

                m_Security.ResetUserPermissionsToRole(userId);
                SuccessMessage = $"Permissions for '{user.UserName}' have been reset to inherit their role defaults.";
                return RedirectToPage(Navigator.SECManageUserPermissions, new { userId });
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                ErrorMessage = "Failed to reset permissions. Please try again.";
                return RedirectToPage(Navigator.SECManageUserPermissions, new { userId = userId > 0 ? userId : (int?)null });
            }
        }

        private void LoadData(int userId)
        {
            AllUsers = m_Security.GetAllUsers();
            UserId = userId;

            if (userId <= 0) return;

            SEC_User? user = m_Security.GetUser(userId);
            if (user == null)
            {
                ErrorMessage = "User not found.";
                return;
            }

            SelectedUser = AllUsers.FirstOrDefault(u => u.Id == userId);
            HasCustomPermissions = user.HasCustomPermissions;

            var rolePerms = m_Security.GetPermissionsByRoleId(user.RoleId);
            RoleModuleKeys = new HashSet<string>(rolePerms, StringComparer.OrdinalIgnoreCase);
            SelectedModules = m_Security.GetEffectivePermissionsForUser(user).ToList();
        }
    }
}
