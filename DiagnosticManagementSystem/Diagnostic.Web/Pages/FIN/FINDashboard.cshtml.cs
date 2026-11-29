using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.FIN;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.FIN
{
    [Authorize]
    public class FINDashboardModel(IFINTransaction transMangr, IFINExpense expenseMangr, IDbLogger logger) : SecurityPage
    {
        public FIN_DailySummaryDTO DailySummary { get; set; } = new();
        public IList<FIN_ExpenseListDTO> TodayExpenses { get; set; } = new List<FIN_ExpenseListDTO>();
        public IList<FIN_MonthlySummaryDTO> MonthlySummary { get; set; } = new List<FIN_MonthlySummaryDTO>();

        private readonly IFINTransaction m_Trans = transMangr;
        private readonly IFINExpense m_Expense = expenseMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet()
        {
            try
            {
                DailySummary = m_Trans.GetDailySummary(DateTime.Today);
                TodayExpenses = m_Expense.GetExpenses_ByDate(DateTime.Today);
                MonthlySummary = m_Trans.GetMonthlySummary(DateTime.Today.Month, DateTime.Today.Year);
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }
    }
}
