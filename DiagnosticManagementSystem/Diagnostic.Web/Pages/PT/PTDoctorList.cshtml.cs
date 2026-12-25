using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.PT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diagnostic.Web.Pages.PT
{
    [Authorize]
    public class PTDoctorListModel(IPTPatient patientMangr, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Patients;
        public IList<DoctorListDTO> DoctorList { get; set; } = new List<DoctorListDTO>();
        public string SuccessMessage { get; set; } = string.Empty;

        private readonly IPTPatient m_Patient = patientMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet()
        {
            try
            {
                SuccessMessage = TempData["SuccessMessage"] as string ?? string.Empty;
                DoctorList = m_Patient.GetDoctorList();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }
    }
}
