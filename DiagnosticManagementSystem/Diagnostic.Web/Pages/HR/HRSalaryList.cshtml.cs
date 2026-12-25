using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.HR;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.HR
{
    [Authorize]
    public class HRSalaryListModel(IHRSalary salaryMangr, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Salary;
        public IList<HR_SalaryRecordListDTO> SalaryList { get; set; } = new List<HR_SalaryRecordListDTO>();
        public int SelectedMonth { get; set; }
        public int SelectedYear { get; set; }
        public int StaffId { get; set; }
        public string StaffName { get; set; } = string.Empty;

        private readonly IHRSalary m_Salary = salaryMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet(int staffId = 0, int month = 0, int year = 0)
        {
            try
            {
                StaffId = staffId;
                SelectedMonth = month == 0 ? DateTime.Now.Month : month;
                SelectedYear = year == 0 ? DateTime.Now.Year : year;

                if (StaffId > 0)
                {
                    // Salary history for a single staff member (all months)
                    SalaryList = m_Salary.GetSalaryRecords_ByStaffId(StaffId);
                    StaffName = SalaryList.FirstOrDefault()?.StaffName ?? string.Empty;
                }
                else
                {
                    SalaryList = m_Salary.GetSalaryRecords_ByMonth(SelectedMonth, SelectedYear);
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
