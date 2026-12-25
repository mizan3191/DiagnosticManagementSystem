using Diagnostic.DataAccess;
using Microsoft.AspNetCore.Mvc;

namespace Diagnostic.Web.Pages.Shared.Components.DoctorTotalPatientsStatWidget
{
    public class DoctorTotalPatientsStatWidgetViewComponent(ISecurity security, IAPTAppointment aptMangr) : ViewComponent
    {
        public IViewComponentResult Invoke(int userId)
        {
            var user = security.GetUser(userId);
            int count = (user?.DoctorId is > 0)
                ? aptMangr.GetAppointments_ByDoctorId(user.DoctorId.Value)
                    .Select(a => a.PatientCode)
                    .Where(c => !string.IsNullOrWhiteSpace(c))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Count()
                : 0;
            return View(count);
        }
    }
}
