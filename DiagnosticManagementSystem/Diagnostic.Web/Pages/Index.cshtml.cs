using Diagnostic.DataAccess;
using Diagnostic.Domain.DSB;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Diagnostic.Web.Pages
{
    [Authorize]
    public class IndexModel(IDashboard dashboardMangr, IDbLogger logger) : SecurityPage
    {
        // Doctor logins land here after sign-in; they don't need the Dashboard module permission
        protected override string ModuleKey => IsDoctorLogin ? string.Empty : SecurityModules.Dashboard;

        public IList<Widget> WidgetList { get; set; } = new List<Widget>();
        public int UserId { get; set; }
        public bool DoctorMode => IsDoctorLogin;
        public string DoctorName { get; set; } = string.Empty;

        private readonly IDashboard m_Dashboard = dashboardMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet()
        {
            try
            {
                UserId = int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int id) ? id : 0;
                DoctorName = User.FindFirst("fullname")?.Value ?? string.Empty;
                WidgetList = UserId > 0 ? m_Dashboard.GetUserWidgets(UserId) : new List<Widget>();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }
    }
}
