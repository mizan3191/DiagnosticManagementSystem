using Microsoft.AspNetCore.Mvc;

namespace Diagnostic.Web.Pages.Shared.Components.StaffQuickActionsWidget
{
    public class StaffQuickActionsWidgetViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke() => View();
    }
}
