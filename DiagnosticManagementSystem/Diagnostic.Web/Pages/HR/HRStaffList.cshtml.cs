using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.HR;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.HR
{
    [Authorize]
    public class HRStaffListModel(IHRStaff staffMangr, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Staff;
        public IList<HR_StaffListDTO> StaffList { get; set; } = new List<HR_StaffListDTO>();

        private readonly IHRStaff m_Staff = staffMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet()
        {
            try
            {
                StaffList = m_Staff.GetAllStaff();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }
    }
}
