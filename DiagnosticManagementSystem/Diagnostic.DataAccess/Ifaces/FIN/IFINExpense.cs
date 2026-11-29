using Diagnostic.Domain.FIN;

namespace Diagnostic.DataAccess
{
    public interface IFINExpense
    {
        #region Expense
        IList<FIN_ExpenseListDTO> GetAllExpenses();
        IList<FIN_ExpenseListDTO> GetExpenses_ByDate(DateTime date);
        FIN_Expense? GetExpense(int expenseId);
        int CreateExpense(FIN_Expense entity);
        bool UpdateExpense(FIN_Expense entity);
        #endregion Expense
    }
}
