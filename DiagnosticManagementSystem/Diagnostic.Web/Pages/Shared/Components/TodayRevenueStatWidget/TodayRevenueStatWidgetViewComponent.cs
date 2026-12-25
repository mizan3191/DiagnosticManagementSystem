using Diagnostic.DataAccess;
using Microsoft.AspNetCore.Mvc;

namespace Diagnostic.Web.Pages.Shared.Components.TodayRevenueStatWidget
{
    public class TodayRevenueStatWidgetViewComponent(IFINTransaction transMangr) : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            decimal total = transMangr.GetDailySummary(DateTime.Today).TotalIncome;
            return View(total);
        }
    }
}
