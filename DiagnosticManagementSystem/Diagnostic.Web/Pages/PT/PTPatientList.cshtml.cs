using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.PT;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.PT
{
    [Authorize]
    public class PTPatientListModel(IPTPatient patientMangr, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Patients;
        public IList<PT_PatientListDTO> PatientList { get; set; } = new List<PT_PatientListDTO>();

        private readonly IPTPatient m_Patient = patientMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet()
        {
            try
            {
                PatientList = m_Patient.GetAllPatients();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }
    }
}
