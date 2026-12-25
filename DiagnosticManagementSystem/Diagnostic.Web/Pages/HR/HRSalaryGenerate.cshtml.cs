using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.HR;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.HR
{
    [Authorize]
    public class HRSalaryGenerateModel(IHRStaff staffMangr, IHRSalary salaryMangr, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Salary;
        public IList<HR_StaffListDTO> StaffList { get; set; } = new List<HR_StaffListDTO>();
        public HashSet<int> AlreadyGenerated { get; set; } = new();
        public int SelectedMonth { get; set; } = DateTime.Today.Month;
        public int SelectedYear { get; set; } = DateTime.Today.Year;
        public string SuccessMessage { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;

        private readonly IHRStaff m_Staff = staffMangr;
        private readonly IHRSalary m_Salary = salaryMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet(int? month, int? year)
        {
            try
            {
                SelectedMonth = month ?? DateTime.Today.Month;
                SelectedYear = year ?? DateTime.Today.Year;
                StaffList = m_Staff.GetAllStaff();
                LoadAlreadyGenerated();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        public IActionResult OnPost(int month, int year,
            List<int> StaffIds, List<decimal> Basics,
            List<decimal> Allowances, List<decimal> Deductions, List<decimal> NetPays)
        {
            try
            {
                SelectedMonth = month;
                SelectedYear = year;
                StaffList = m_Staff.GetAllStaff();
                LoadAlreadyGenerated();

                int generated = 0;
                for (int i = 0; i < StaffIds.Count; i++)
                {
                    if (AlreadyGenerated.Contains(StaffIds[i])) continue;

                    var record = new HR_SalaryRecord
                    {
                        StaffId = StaffIds[i],
                        Month = month,
                        Year = year,
                        BasicSalary = i < Basics.Count ? Basics[i] : 0,
                        Allowances = i < Allowances.Count ? Allowances[i] : 0,
                        Deductions = i < Deductions.Count ? Deductions[i] : 0,
                        NetPay = i < NetPays.Count ? NetPays[i] : 0,
                        RecordedBy = User.Identity?.Name ?? "system"
                    };
                    m_Salary.CreateSalaryRecord(record);
                    generated++;
                }

                LoadAlreadyGenerated();
                SuccessMessage = $"{generated} salary record(s) generated for {new DateTime(year, month, 1):MMMM yyyy}.";
                return Page();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        private void LoadAlreadyGenerated()
        {
            var existing = m_Salary.GetSalaryRecords_ByMonth(SelectedMonth, SelectedYear);
            AlreadyGenerated = existing.Select(r => r.StaffId).ToHashSet();
        }
    }
}
