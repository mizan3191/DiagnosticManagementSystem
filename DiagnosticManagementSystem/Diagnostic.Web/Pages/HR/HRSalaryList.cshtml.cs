using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.HR;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.HR
{
    [Authorize]
    public class HRSalaryListModel(IHRSalary salaryMangr, IDbLogger logger) : SecurityPage
    {
        public IList<HR_SalaryRecordListDTO> SalaryList { get; set; } = new List<HR_SalaryRecordListDTO>();
        public int SelectedMonth { get; set; }
        public int SelectedYear { get; set; }

        private readonly IHRSalary m_Salary = salaryMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet(int month = 0, int year = 0)
        {
            try
            {
                SelectedMonth = month == 0 ? DateTime.Now.Month : month;
                SelectedYear = year == 0 ? DateTime.Now.Year : year;
                SalaryList = m_Salary.GetSalaryRecords_ByMonth(SelectedMonth, SelectedYear);
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }
    }
}
