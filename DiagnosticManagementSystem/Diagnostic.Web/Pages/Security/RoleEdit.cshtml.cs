using Diagnostic.DataAccess;
using Diagnostic.Web.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diagnostic.Web.Pages.Security
{
    [Authorize]
    public class RoleEditModel(ISecurity security, IHRStaff staffMangr, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Users;

        [BindProperty]
        public int? RoleId { get; set; }

        [BindProperty]
        public string RoleName { get; set; } = string.Empty;

        [BindProperty]
        public string Description { get; set; } = string.Empty;

        [BindProperty]
        public bool IsActive { get; set; } = true;

        [BindProperty]
        public List<string> SelectedModules { get; set; } = new List<string>();

        public bool IsEdit => RoleId.HasValue && RoleId.Value > 0;
        public bool IsSelfRole => IsEdit && RoleId == CurrentRoleId;
        public IReadOnlyList<ModuleInfo> Modules => SecurityModules.All;
        public string ErrorMessage { get; set; } = string.Empty;

        private readonly ISecurity m_Security = security;
        private readonly IHRStaff m_Staff = staffMangr;
        private readonly IDbLogger m_Log = logger;

        private int CurrentRoleId => int.TryParse(User.FindFirst(SecurityClaims.RoleIdClaim)?.Value, out int id) ? id : 0;

        public IActionResult OnGet(int? id)
        {
            try
            {
                if (id.HasValue)
                {
                    SEC_Role? role = m_Security.GetRole(id.Value);
                    if (role == null)
                    {
                        ErrorMessage = "Role not found.";
                        return Page();
                    }

                    RoleId = role.Id;
                    RoleName = role.RoleName;
                    Description = role.Description;
                    IsActive = role.IsActive;
                    SelectedModules = m_Security.GetPermissionsByRoleId(role.Id).ToList();
                }
                else
                {
                    IsActive = true;
                    SelectedModules = new List<string> { SecurityModules.Dashboard };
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
                SelectedModules = (SelectedModules ?? new List<string>()).Distinct().ToList();

                if (string.IsNullOrWhiteSpace(RoleName))
                {
                    ErrorMessage = "Role name is required.";
                    return Page();
                }

                string roleName = RoleName.Trim();
                bool isSelfRole = IsEdit && RoleId == CurrentRoleId;

                if (isSelfRole)
                {
                    if (!IsActive)
                    {
                        ErrorMessage = "You cannot deactivate the role you are signed in with.";
                        return Page();
                    }

                    if (!SelectedModules.Contains(SecurityModules.Users))
                    {
                        ErrorMessage = "You cannot remove the Users & Roles permission from your own role.";
                        return Page();
                    }
                }

                IList<SEC_Role> allRoles = m_Security.GetAllRoles();
                if (allRoles.Any(r => r.Id != (RoleId ?? 0) && string.Equals(r.RoleName, roleName, StringComparison.OrdinalIgnoreCase)))
                {
                    ErrorMessage = $"A role named '{roleName}' already exists.";
                    return Page();
                }

                if (IsEdit)
                {
                    SEC_Role? existing = m_Security.GetRole(RoleId!.Value);
                    if (existing == null)
                    {
                        ErrorMessage = "Role not found.";
                        return Page();
                    }

                    var updated = new SEC_Role
                    {
                        Id = existing.Id,
                        RoleName = roleName,
                        Description = Description?.Trim() ?? string.Empty,
                        IsActive = IsActive
                    };

                    bool ok = m_Security.UpdateRole(updated, SelectedModules);
                    if (!ok)
                    {
                        ErrorMessage = "Update failed. Please try again.";
                        return Page();
                    }

                    TempData["SuccessMessage"] = $"Role '{roleName}' updated successfully.";
                    return RedirectToPage(Navigator.SECRoleList);
                }

                var newRole = new SEC_Role
                {
                    RoleName = roleName,
                    Description = Description?.Trim() ?? string.Empty,
                    IsActive = IsActive,
                    RecordedBy = User.Identity?.Name ?? "system"
                };
                m_Security.CreateRole(newRole, SelectedModules);
                if (!string.Equals(roleName, "Admin", StringComparison.OrdinalIgnoreCase))
                    m_Staff.EnsureStaffRoleLookupId(roleName);

                TempData["SuccessMessage"] = $"Role '{roleName}' created successfully.";
                return RedirectToPage(Navigator.SECRoleList);
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                ErrorMessage = "An error occurred while saving the role. Please check the details and try again.";
                return Page();
            }
        }
    }
}
