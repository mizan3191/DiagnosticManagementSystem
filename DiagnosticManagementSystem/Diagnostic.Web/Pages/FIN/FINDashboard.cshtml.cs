using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.FIN;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.FIN
{
    [Authorize]
    public class FINDashboardModel(IFINTransaction transMangr, IFINExpense expenseMangr, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Finance;
        public FIN_DailySummaryDTO DailySummary { get; set; } = new();
        public IList<FIN_ExpenseListDTO> TodayExpenses { get; set; } = new List<FIN_ExpenseListDTO>();
        public IList<FIN_MonthlySummaryDTO> MonthlySummary { get; set; } = new List<FIN_MonthlySummaryDTO>();
        public DateTime SelectedDate { get; set; } = DateTime.Today;

        private readonly IFINTransaction m_Trans = transMangr;
        private readonly IFINExpense m_Expense = expenseMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet(DateTime? date)
        {
            try
            {
                SelectedDate = date ?? DateTime.Today;
                DailySummary = m_Trans.GetDailySummary(SelectedDate);
                TodayExpenses = m_Expense.GetExpenses_ByDate(SelectedDate);
                MonthlySummary = m_Trans.GetMonthlySummary(SelectedDate.Month, SelectedDate.Year);
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }
    }
}
