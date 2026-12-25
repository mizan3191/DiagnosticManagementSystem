using Diagnostic.DataAccess;
using Diagnostic.Domain.DSB;
using Diagnostic.Domain.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Diagnostic.Web.Pages.Security
{
    [Authorize]
    public class ManageUserWidgetsModel(
        IDashboard dashboardMangr,
        ISecurity securityMangr,
        IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Users;

        [BindProperty(SupportsGet = true)]
        public int UserId { get; set; }

        [BindProperty]
        public Widget WidgetData { get; set; } = new();

        public IList<SEC_UserListDTO> AllUsers { get; set; } = new List<SEC_UserListDTO>();
        public SEC_UserListDTO? SelectedUser { get; set; }
        public IList<Widget> UserWidgets { get; set; } = new List<Widget>();
        public IList<SelectListItem> AvailableWidgets { get; set; } = new List<SelectListItem>();

        [TempData]
        public string? SuccessMessage { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        private readonly IDashboard m_Dashboard = dashboardMangr;
        private readonly ISecurity m_Security = securityMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet(int? userId)
        {
            try
            {
                if (userId.HasValue && userId.Value > 0)
                    UserId = userId.Value;

                Load();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        public IActionResult OnPostSwitchUser()
        {
            return RedirectToPage(Navigator.SECManageUserWidgets, new { userId = UserId > 0 ? (int?)UserId : null });
        }

        public IActionResult OnPost()
        {
            try
            {
                if (WidgetData.UserId <= 0)
                {
                    ErrorMessage = "Please select a user first.";
                    return RedirectToPage(Navigator.SECManageUserWidgets);
                }

                if (m_Dashboard.VerifyWidget(WidgetData))
                {
                    ErrorMessage = "Widget is already assigned to this user.";
                }
                else
                {
                    m_Dashboard.CreateWidget(WidgetData);
                    SuccessMessage = $"Widget '{WidgetData.WidgetComponentId.GetDisplayName()}' assigned successfully.";
                }

                return RedirectToPage(Navigator.SECManageUserWidgets, new { userId = WidgetData.UserId });
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        public IActionResult OnGetRemoveWidget(int id, int userId)
        {
            try
            {
                m_Dashboard.RemoveWidget(id);
                SuccessMessage = "Widget removed.";
                return RedirectToPage(Navigator.SECManageUserWidgets, new { userId });
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        public IActionResult OnGetMoveWidget(int id, int userId, string direction)
        {
            try
            {
                m_Dashboard.MoveWidget(id, userId, direction);
                return RedirectToPage(Navigator.SECManageUserWidgets, new { userId });
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        public IActionResult OnPostResetWidgets(int userId)
        {
            try
            {
                var user = m_Security.GetUser(userId);
                var role = user != null ? m_Security.GetRole(user.RoleId) : null;
                if (user != null)
                {
                    m_Dashboard.ResetUserWidgets(userId, role?.RoleName ?? string.Empty);
                    SuccessMessage = $"Widgets reset to {role?.RoleName ?? "role"} defaults.";
                }
                return RedirectToPage(Navigator.SECManageUserWidgets, new { userId });
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        private void Load()
        {
            AllUsers = m_Security.GetAllUsers();
            AvailableWidgets = Enum.GetValues<WidgetComponents>()
                .Select(w => new SelectListItem
                {
                    Value = ((int)w).ToString(),
                    Text = $"{w.GetGroupName()} — {w.GetDisplayName()}"
                })
                .ToList();

            if (UserId > 0)
            {
                SelectedUser = AllUsers.FirstOrDefault(u => u.Id == UserId);
                if (SelectedUser != null)
                {
                    UserWidgets = m_Dashboard.GetUserWidgets(UserId);
                    WidgetData = new Widget { UserId = UserId };
                }
            }
        }
    }
}
