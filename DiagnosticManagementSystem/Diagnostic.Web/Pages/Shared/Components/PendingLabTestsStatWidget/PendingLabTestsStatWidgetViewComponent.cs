using Diagnostic.DataAccess;
using Microsoft.AspNetCore.Mvc;

namespace Diagnostic.Web.Pages.Shared.Components.PendingLabTestsStatWidget
{
    public class PendingLabTestsStatWidgetViewComponent(ILABTestOrder testOrderMangr) : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            int count = testOrderMangr.GetPendingTestCount();
            return View(count);
        }
    }
}
