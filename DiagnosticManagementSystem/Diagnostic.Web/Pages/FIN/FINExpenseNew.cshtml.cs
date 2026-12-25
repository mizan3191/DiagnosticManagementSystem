using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.FIN;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.FIN
{
    [Authorize]
    public class FINExpenseNewModel(IFINExpense expenseMangr, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Finance;
        [BindProperty]
        public FIN_Expense Expense { get; set; } = new();
        public string SuccessMessage { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;

        private readonly IFINExpense m_Expense = expenseMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet()
        {
            Expense.ExpenseDate = DateTime.Today;
        }

        public IActionResult OnPost()
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    ErrorMessage = "Please fix validation errors.";
                    return Page();
                }

                Expense.RecordedBy = User.Identity?.Name ?? "system";
                m_Expense.CreateExpense(Expense);
                SuccessMessage = "Expense recorded successfully!";
                Expense = new FIN_Expense { ExpenseDate = DateTime.Today };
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
