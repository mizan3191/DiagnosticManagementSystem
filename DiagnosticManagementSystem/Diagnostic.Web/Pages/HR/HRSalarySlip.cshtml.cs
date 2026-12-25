using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.HR;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.HR
{
    [Authorize]
    public class HRSalarySlipModel(IHRSalary salaryMangr, IHRStaff staffMangr, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Salary;
        public HR_SalaryRecord? Record { get; set; }
        public HR_Staff? Staff { get; set; }

        /// <summary>True when opened with ?print=1 (from a "Print" button in a new tab) — triggers the print dialog on load.</summary>
        public bool AutoPrint { get; set; }

        private readonly IHRSalary m_Salary = salaryMangr;
        private readonly IHRStaff m_Staff = staffMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet(int id)
        {
            try
            {
                AutoPrint = string.Equals(Request.Query["print"], "1", StringComparison.OrdinalIgnoreCase);
                Record = m_Salary.GetSalaryRecord(id);
                if (Record != null)
                    Staff = m_Staff.GetStaff(Record.StaffId);
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        public string GetRoleName(int roleLookupId)
        {
            return roleLookupId switch
            {
                1 => "Admin",
                2 => "Doctor",
                3 => "Receptionist",
                4 => "Lab Technician",
                5 => "Accountant",
                _ => "—"
            };
        }
    }
}
