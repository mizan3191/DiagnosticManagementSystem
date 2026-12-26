using Diagnostic.Domain.FIN;
using System.Diagnostics;

namespace Diagnostic.DataAccess.Managers.FIN
{
    public class FINExpenseManager : BaseDataManager, IFINExpense
    {
        public FINExpenseManager(DiagnosticDbConModel context) : base(context) { }

        #region Expense

        public IList<FIN_ExpenseListDTO> GetAllExpenses()
        {
            try
            {
                return GetListData<FIN_ExpenseListDTO>("EXEC GetAllExpenses");
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public IList<FIN_ExpenseListDTO> GetExpenses_ByDate(DateTime date)
        {
            try
            {
                return GetListData<FIN_ExpenseListDTO>($"EXEC GetExpenses_ByDate @date='{date:yyyy-MM-dd}'");
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public IList<FIN_ExpenseListDTO> GetExpenses_ByRange(DateTime fromDate, DateTime toDate)
        {
            try
            {
                return GetListData<FIN_ExpenseListDTO>($"EXEC GetExpenses_ByRange @fromDate='{fromDate:yyyy-MM-dd}', @toDate='{toDate:yyyy-MM-dd}'");
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public FIN_Expense? GetExpense(int expenseId)
        {
            try
            {
                return FindEntity<FIN_Expense>(expenseId);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public int CreateExpense(FIN_Expense entity)
        {
            try
            {
                AddUpdateEntity<FIN_Expense>(entity);
                return entity.Id;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public bool UpdateExpense(FIN_Expense entity)
        {
            try
            {
                var toBeArchived = FindEntity<FIN_Expense>(entity.Id);
                return UpdateAndArchiveEntity(entity, toBeArchived);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        #endregion Expense
    }
}
