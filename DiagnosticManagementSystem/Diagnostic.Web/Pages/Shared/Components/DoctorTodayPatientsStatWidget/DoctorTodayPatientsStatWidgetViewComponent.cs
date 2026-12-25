using Diagnostic.DataAccess;
using Microsoft.AspNetCore.Mvc;

namespace Diagnostic.Web.Pages.Shared.Components.DoctorTodayPatientsStatWidget
{
    public class DoctorTodayPatientsStatWidgetViewComponent(ISecurity security, IAPTAppointment aptMangr) : ViewComponent
    {
        public IViewComponentResult Invoke(int userId)
        {
            var user = security.GetUser(userId);
            int count = (user?.DoctorId is > 0)
                ? aptMangr.GetAppointments_ByDoctorId(user.DoctorId.Value)
                    .Count(a => a.AppointmentDate.Date == DateTime.Today)
                : 0;
            return View(count);
        }
    }
}
