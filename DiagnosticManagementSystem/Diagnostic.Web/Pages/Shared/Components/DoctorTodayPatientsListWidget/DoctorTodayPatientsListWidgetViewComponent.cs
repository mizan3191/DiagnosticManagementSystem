using Diagnostic.DataAccess;
using Diagnostic.Domain.APT;
using Microsoft.AspNetCore.Mvc;

namespace Diagnostic.Web.Pages.Shared.Components.DoctorTodayPatientsListWidget
{
    public class DoctorTodayPatientsListWidgetViewComponent(ISecurity security, IAPTAppointment aptMangr) : ViewComponent
    {
        public IViewComponentResult Invoke(int userId)
        {
            var user = security.GetUser(userId);
            IList<APT_AppointmentListDTO> list = (user?.DoctorId is > 0)
                ? aptMangr.GetAppointments_ByDoctorId(user.DoctorId.Value)
                    .Where(a => a.AppointmentDate.Date == DateTime.Today)
                    .ToList()
                : new List<APT_AppointmentListDTO>();
            return View(list);
        }
    }
}
