using Diagnostic.Domain.PT;
using System.Diagnostics;

namespace Diagnostic.DataAccess.Managers.PT
{
    public class PTPatientManager : BaseDataManager, IPTPatient
    {
        public PTPatientManager(DiagnosticDbConModel context) : base(context) { }

        #region Patient

        public IList<PT_PatientListDTO> GetAllPatients()
        {
            try
            {
                return GetListData<PT_PatientListDTO>("EXEC GetAllPatients");
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public IList<PT_PatientListDTO> SearchPatients(string keyword)
        {
            try
            {
                return GetListData<PT_PatientListDTO>($"EXEC SearchPatients @keyword=N'{keyword}'");
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public PT_Patient? GetPatient(int patientId)
        {
            try
            {
                return FindEntity<PT_Patient>(patientId);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public PT_PatientDetailDTO? GetPatientDetail(int patientId)
        {
            try
            {
                var result = GetListData<PT_PatientDetailDTO>($"EXEC GetPatient_ById @patientId={patientId}");
                return result.FirstOrDefault();
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public int CreatePatient(PT_Patient entity)
        {
            try
            {
                AddUpdateEntity<PT_Patient>(entity);
                return entity.Id;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public bool UpdatePatient(PT_Patient entity)
        {
            try
            {
                var toBeArchived = FindEntity<PT_Patient>(entity.Id);
                return UpdateAndArchiveEntity(entity, toBeArchived);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public string GetNextPatientCode()
        {
            try
            {
                var result = GetListData<PT_PatientCodeDTO>("EXEC GetNextPatientCode");
                return result.FirstOrDefault()?.PatientCode ?? "DX-0001";
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public string PeekNextPatientCode()
        {
            try
            {
                var result = GetListData<PT_PatientCodeDTO>("EXEC GetNextPatientCode @increment=0");
                return result.FirstOrDefault()?.PatientCode ?? "DX-0001";
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        #endregion Patient

        #region Doctor

        public IList<DoctorListDTO> GetAllDoctors()
        {
            try
            {
                return GetListData<DoctorListDTO>("EXEC GetAllDoctors");
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public IList<DoctorListDTO> GetDoctorList()
        {
            try
            {
                return GetListData<DoctorListDTO>("EXEC GetAllDoctors_Admin");
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public Doctor? GetDoctor(int doctorId)
        {
            try
            {
                return FindEntity<Doctor>(doctorId);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public int CreateDoctor(Doctor entity)
        {
            try
            {
                AddUpdateEntity<Doctor>(entity);
                return entity.Id;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public bool UpdateDoctor(Doctor entity)
        {
            try
            {
                var toBeArchived = FindEntity<Doctor>(entity.Id);
                return UpdateAndArchiveEntity(entity, toBeArchived);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        #endregion Doctor
    }

    internal class PT_PatientCodeDTO
    {
        public string PatientCode { get; set; } = string.Empty;
    }
}
