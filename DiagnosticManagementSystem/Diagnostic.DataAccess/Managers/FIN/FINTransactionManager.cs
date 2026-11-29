using Diagnostic.Domain.FIN;
using System.Diagnostics;

namespace Diagnostic.DataAccess.Managers.FIN
{
    public class FINTransactionManager : BaseDataManager, IFINTransaction
    {
        public FINTransactionManager(DiagnosticDbConModel context) : base(context) { }

        #region Transaction

        public IList<FIN_Transaction> GetTransactions_ByDate(DateTime date)
        {
            try
            {
                return GetEntityListDataNoTracking<FIN_Transaction>(x => x.TransactionDate.Date == date.Date && x.IsActive);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public FIN_DailySummaryDTO GetDailySummary(DateTime date)
        {
            try
            {
                var result = GetListData<FIN_DailySummaryDTO>($"EXEC GetDailySummary @date='{date:yyyy-MM-dd}'");
                return result.FirstOrDefault() ?? new FIN_DailySummaryDTO { Date = date };
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public IList<FIN_MonthlySummaryDTO> GetMonthlySummary(int month, int year)
        {
            try
            {
                return GetListData<FIN_MonthlySummaryDTO>($"EXEC GetMonthlySummary @month={month}, @year={year}");
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public int CreateTransaction(FIN_Transaction entity)
        {
            try
            {
                AddUpdateEntity<FIN_Transaction>(entity);
                return entity.Id;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        #endregion Transaction
    }
}
