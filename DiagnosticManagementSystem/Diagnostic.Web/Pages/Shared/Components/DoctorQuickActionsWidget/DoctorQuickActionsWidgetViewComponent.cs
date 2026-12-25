using Microsoft.AspNetCore.Mvc;

namespace Diagnostic.Web.Pages.Shared.Components.DoctorQuickActionsWidget
{
    public class DoctorQuickActionsWidgetViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(int userId) => View();
    }
}
