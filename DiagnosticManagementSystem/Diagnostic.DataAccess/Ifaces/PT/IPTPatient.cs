using Diagnostic.Domain.PT;

namespace Diagnostic.DataAccess
{
    public interface IPTPatient
    {
        #region Patient
        IList<PT_PatientListDTO> GetAllPatients();
        IList<PT_PatientListDTO> SearchPatients(string keyword);
        PT_Patient? GetPatient(int patientId);
        PT_PatientDetailDTO? GetPatientDetail(int patientId);
        int CreatePatient(PT_Patient entity);
        bool UpdatePatient(PT_Patient entity);
        string GetNextPatientCode();
        string PeekNextPatientCode();
        #endregion Patient

        #region Doctor
        IList<DoctorListDTO> GetAllDoctors();
        /// <summary>All doctors including inactive ones (doctor management list).</summary>
        IList<DoctorListDTO> GetDoctorList();
        Doctor? GetDoctor(int doctorId);
        int CreateDoctor(Doctor entity);
        bool UpdateDoctor(Doctor entity);
        #endregion Doctor
    }
}
