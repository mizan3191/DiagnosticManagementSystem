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
        public FIN_RangeSummaryDTO Summary { get; set; } = new();
        public IList<FIN_ExpenseListDTO> Expenses { get; set; } = new List<FIN_ExpenseListDTO>();
        public IList<FIN_DailySummaryDTO> DailyBreakdown { get; set; } = new List<FIN_DailySummaryDTO>();
        public DateTime FromDate { get; set; } = DateTime.Today.AddDays(-6);
        public DateTime ToDate { get; set; } = DateTime.Today;
        public int DayCount => (ToDate.Date - FromDate.Date).Days + 1;

        private readonly IFINTransaction m_Trans = transMangr;
        private readonly IFINExpense m_Expense = expenseMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet(DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var today = DateTime.Today;
                var to = (toDate ?? today).Date;
                var from = (fromDate ?? to.AddDays(-6)).Date;
                if (from > to)
                {
                    (from, to) = (to, from);
                }

                FromDate = from;
                ToDate = to;

                Summary = m_Trans.GetRangeSummary(FromDate, ToDate);
                Expenses = m_Expense.GetExpenses_ByRange(FromDate, ToDate);
                DailyBreakdown = m_Trans.GetDailySummaries(FromDate, ToDate);
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }
    }
}
