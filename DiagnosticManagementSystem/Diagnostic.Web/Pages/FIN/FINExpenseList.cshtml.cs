using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.FIN;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.FIN
{
    [Authorize]
    public class FINExpenseListModel(IFINExpense expenseMangr, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Finance;
        public IList<FIN_ExpenseListDTO> ExpenseList { get; set; } = new List<FIN_ExpenseListDTO>();

        private readonly IFINExpense m_Expense = expenseMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet()
        {
            try
            {
                ExpenseList = m_Expense.GetAllExpenses();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }
    }
}
