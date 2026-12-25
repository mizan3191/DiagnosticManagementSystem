using Diagnostic.Domain.APT;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Diagnostic.DataAccess.Managers.APT
{
    public class APTPrescriptionManager : BaseDataManager, IAPTPrescription
    {
        public APTPrescriptionManager(DiagnosticDbConModel context) : base(context) { }

        #region Prescription

        public APT_Prescription? GetPrescription_ByAppointmentId(int appointmentId)
        {
            try
            {
                return GetEntityFirstRowData<APT_Prescription>(x => x.AppointmentId == appointmentId && x.IsActive);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public APT_PrescriptionDetailDTO? GetPrescriptionDetail(int prescriptionId)
        {
            try
            {
                var result = GetListData<APT_PrescriptionDetailDTO>($"EXEC GetPrescriptionDetail_ById @prescriptionId={prescriptionId}");
                return result.FirstOrDefault();
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public IList<APT_PrescriptionItemDTO> GetPrescriptionItems_ByPrescriptionId(int prescriptionId)
        {
            try
            {
                return GetListData<APT_PrescriptionItemDTO>($"EXEC GetPrescriptionItems_ByPrescriptionId @prescriptionId={prescriptionId}");
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public IList<APT_PrescriptionListDTO> GetPrescriptions_ByPatientId(int patientId)
        {
            try
            {
                return dbModel.Set<APT_PrescriptionListDTO>()
                    .FromSqlRaw("EXEC GetPrescriptions_ByPatientId @patientId={0}", patientId)
                    .AsNoTracking()
                    .ToList();
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public int CreatePrescription(APT_Prescription entity)
        {
            try
            {
                AddUpdateEntity<APT_Prescription>(entity);
                return entity.Id;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public bool UpdatePrescription(APT_Prescription entity)
        {
            try
            {
                var toBeArchived = FindEntity<APT_Prescription>(entity.Id);
                return UpdateAndArchiveEntity(entity, toBeArchived);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public int CreatePrescriptionItem(APT_PrescriptionItem entity)
        {
            try
            {
                AddUpdateEntity<APT_PrescriptionItem>(entity);
                return entity.Id;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public bool DeletePrescriptionItem(int itemId)
        {
            try
            {
                var entity = FindEntity<APT_PrescriptionItem>(itemId);
                if (entity == null) return false;
                entity.IsActive = false;
                dbModel.SaveChanges();
                return true;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        #endregion Prescription
    }
}
