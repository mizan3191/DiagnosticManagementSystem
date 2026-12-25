using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.APT;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.APT
{
    [Authorize]
    public class APTPrescriptionViewModel(IAPTPrescription prescriptionMangr, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Appointments;
        public APT_PrescriptionDetailDTO? Detail { get; set; }

        private readonly IAPTPrescription m_Prescription = prescriptionMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet(int id)
        {
            try
            {
                Detail = m_Prescription.GetPrescriptionDetail(id);
                if (Detail != null)
                {
                    Detail.Items = m_Prescription.GetPrescriptionItems_ByPrescriptionId(id);
                }
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }
    }
}
