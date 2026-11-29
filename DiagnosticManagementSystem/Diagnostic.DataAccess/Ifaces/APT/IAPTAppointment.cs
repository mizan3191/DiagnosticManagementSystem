using Diagnostic.Domain.APT;

namespace Diagnostic.DataAccess
{
    public interface IAPTAppointment
    {
        #region Appointment
        IList<APT_AppointmentListDTO> GetAllAppointments();
        IList<APT_AppointmentListDTO> GetAppointments_ByPatientId(int patientId);
        IList<APT_AppointmentListDTO> GetAppointments_ByDate(DateTime date);
        APT_Appointment? GetAppointment(int appointmentId);
        APT_AppointmentDetailDTO? GetAppointmentDetail(int appointmentId);
        int CreateAppointment(APT_Appointment entity);
        bool UpdateAppointment(APT_Appointment entity);
        bool UpdateAppointmentStatus(int appointmentId, int statusId, string updatedBy);
        #endregion Appointment
    }
}
