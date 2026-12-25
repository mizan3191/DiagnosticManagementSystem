using Diagnostic.DataAccess;
using Microsoft.AspNetCore.Mvc;

namespace Diagnostic.Web.Pages.Shared.Components.TodayAppointmentsListWidget
{
    public class TodayAppointmentsListWidgetViewComponent(IAPTAppointment aptMangr) : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var list = aptMangr.GetAppointments_ByDate(DateTime.Today);
            return View(list);
        }
    }
}
