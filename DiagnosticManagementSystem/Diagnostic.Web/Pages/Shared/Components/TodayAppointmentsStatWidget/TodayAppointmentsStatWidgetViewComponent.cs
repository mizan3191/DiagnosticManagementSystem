using Diagnostic.DataAccess;
using Microsoft.AspNetCore.Mvc;

namespace Diagnostic.Web.Pages.Shared.Components.TodayAppointmentsStatWidget
{
    public class TodayAppointmentsStatWidgetViewComponent(IAPTAppointment aptMangr) : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            int count = aptMangr.GetAppointments_ByDate(DateTime.Today).Count;
            return View(count);
        }
    }
}
