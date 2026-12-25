using Diagnostic.Domain.APT;

namespace Diagnostic.DataAccess
{
    public interface IAPTPrescription
    {
        #region Prescription
        APT_Prescription? GetPrescription_ByAppointmentId(int appointmentId);
        APT_PrescriptionDetailDTO? GetPrescriptionDetail(int prescriptionId);
        IList<APT_PrescriptionListDTO> GetPrescriptions_ByPatientId(int patientId);
        IList<APT_PrescriptionItemDTO> GetPrescriptionItems_ByPrescriptionId(int prescriptionId);
        int CreatePrescription(APT_Prescription entity);
        bool UpdatePrescription(APT_Prescription entity);
        int CreatePrescriptionItem(APT_PrescriptionItem entity);
        bool DeletePrescriptionItem(int itemId);
        #endregion Prescription
    }
}
