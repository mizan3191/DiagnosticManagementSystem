using Diagnostic.Domain.APT;
using System.Diagnostics;

namespace Diagnostic.DataAccess.Managers.APT
{
    public class APTAppointmentManager : BaseDataManager, IAPTAppointment
    {
        public APTAppointmentManager(DiagnosticDbConModel context) : base(context) { }

        #region Appointment

        public IList<APT_AppointmentListDTO> GetAllAppointments()
        {
            try
            {
                return GetListData<APT_AppointmentListDTO>("EXEC GetAllAppointments");
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public IList<APT_AppointmentListDTO> GetAppointments_ByPatientId(int patientId)
        {
            try
            {
                return GetListData<APT_AppointmentListDTO>($"EXEC GetAppointments_ByPatientId @patientId={patientId}");
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public IList<APT_AppointmentListDTO> GetAppointments_ByDate(DateTime date)
        {
            try
            {
                return GetListData<APT_AppointmentListDTO>($"EXEC GetAppointments_ByDate @date='{date:yyyy-MM-dd}'");
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public APT_Appointment? GetAppointment(int appointmentId)
        {
            try
            {
                return FindEntity<APT_Appointment>(appointmentId);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public APT_AppointmentDetailDTO? GetAppointmentDetail(int appointmentId)
        {
            try
            {
                var result = GetListData<APT_AppointmentDetailDTO>($"EXEC GetAppointmentDetail_ById @appointmentId={appointmentId}");
                return result.FirstOrDefault();
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public int CreateAppointment(APT_Appointment entity)
        {
            try
            {
                AddUpdateEntity<APT_Appointment>(entity);
                return entity.Id;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public bool UpdateAppointment(APT_Appointment entity)
        {
            try
            {
                var toBeArchived = FindEntity<APT_Appointment>(entity.Id);
                return UpdateAndArchiveEntity(entity, toBeArchived);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public bool UpdateAppointmentStatus(int appointmentId, int statusId, string updatedBy)
        {
            try
            {
                var entity = FindEntity<APT_Appointment>(appointmentId);
                if (entity == null) return false;
                entity.StatusLookupId = statusId;
                entity.RecordedBy = updatedBy;
                dbModel.SaveChanges();
                return true;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        #endregion Appointment
    }
}
