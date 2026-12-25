using Diagnostic.DataAccess;
using Microsoft.AspNetCore.Mvc;

namespace Diagnostic.Web.Pages.Shared.Components.TotalPatientsStatWidget
{
    public class TotalPatientsStatWidgetViewComponent(IPTPatient patientMangr) : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            int count = patientMangr.GetAllPatients().Count;
            return View(count);
        }
    }
}
