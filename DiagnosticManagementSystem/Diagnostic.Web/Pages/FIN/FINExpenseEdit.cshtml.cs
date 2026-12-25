using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.FIN;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.FIN
{
    [Authorize]
    public class FINExpenseEditModel(IFINExpense expenseMangr, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Finance;
        [BindProperty]
        public FIN_Expense? Expense { get; set; }
        public string SuccessMessage { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;

        private readonly IFINExpense m_Expense = expenseMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet(int id)
        {
            try
            {
                Expense = m_Expense.GetExpense(id);
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        public IActionResult OnPost()
        {
            try
            {
                if (Expense == null) return NotFound();

                bool updated = m_Expense.UpdateExpense(Expense);
                if (updated)
                {
                    SuccessMessage = "Expense updated successfully.";
                    Expense = m_Expense.GetExpense(Expense.Id);
                }
                else
                {
                    ErrorMessage = "Update failed. Please try again.";
                }
                return Page();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }
    }
}
