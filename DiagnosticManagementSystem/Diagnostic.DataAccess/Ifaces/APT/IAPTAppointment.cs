using Diagnostic.Domain.APT;

namespace Diagnostic.DataAccess
{
    public interface IAPTAppointment
    {
        #region Appointment
        IList<APT_AppointmentListDTO> GetAllAppointments();
        IList<APT_AppointmentListDTO> GetAppointments_ByPatientId(int patientId);
        IList<APT_AppointmentListDTO> GetAppointments_ByDate(DateTime date);
        IList<APT_AppointmentListDTO> GetAppointments_ByDoctorId(int doctorId);
        APT_Appointment? GetAppointment(int appointmentId);
        APT_AppointmentDetailDTO? GetAppointmentDetail(int appointmentId);
        int CreateAppointment(APT_Appointment entity);
        bool UpdateAppointment(APT_Appointment entity);
        bool UpdateAppointmentStatus(int appointmentId, int statusId, string updatedBy);
        #endregion Appointment

        #region Scheduling & settings
        /// <summary>Global appointment settings (single row Id = 1, created with defaults when missing).</summary>
        APT_Settings GetSettings();
        bool SaveSettings(APT_Settings settings, string updatedBy);

        /// <summary>All doctors with their effective fee / slot length / hours and upcoming off days.</summary>
        IList<APT_DoctorScheduleDTO> GetDoctorSchedules();
        APT_DoctorSchedule? GetDoctorSchedule(int doctorId);
        bool SaveDoctorSchedule(int doctorId, decimal? fee, int? slotMinutes, TimeSpan? startTime, TimeSpan? endTime, string weeklyOffDays, string updatedBy);

        IList<APT_DoctorLeaveDTO> GetDoctorLeaves(int doctorId);
        bool AddDoctorLeave(int doctorId, DateTime leaveDate, string? reason, string updatedBy);
        bool RemoveDoctorLeave(int leaveId);

        /// <summary>Effective appointment fee: doctor schedule override -> doctor consultation fee -> global appointment fee.</summary>
        decimal GetEffectiveFee(int doctorId);

        /// <summary>Dynamic slot grid for one doctor on one date (booked / past / available, off-day reason).</summary>
        APT_DaySlotsDTO GetDaySlots(int doctorId, DateTime date);

        /// <summary>Null when the booking is allowed, otherwise a user-facing error message (off day, invalid slot, already booked, ...).</summary>
        string? ValidateBooking(int doctorId, DateTime date, TimeSpan? time, bool isWalkIn);

        /// <summary>True when an active slot booking already exists for this doctor/date/time (walk-ins ignored).</summary>
        bool IsSlotTaken(int doctorId, DateTime date, TimeSpan time);
        #endregion Scheduling & settings
    }
}
