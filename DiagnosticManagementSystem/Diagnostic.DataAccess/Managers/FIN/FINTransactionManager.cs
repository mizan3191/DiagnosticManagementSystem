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

        public FIN_RangeSummaryDTO GetRangeSummary(DateTime fromDate, DateTime toDate)
        {
            try
            {
                var result = GetListData<FIN_RangeSummaryDTO>($"EXEC GetFINRangeSummary @fromDate='{fromDate:yyyy-MM-dd}', @toDate='{toDate:yyyy-MM-dd}'");
                return result.FirstOrDefault() ?? new FIN_RangeSummaryDTO { FromDate = fromDate, ToDate = toDate };
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public IList<FIN_DailySummaryDTO> GetDailySummaries(DateTime fromDate, DateTime toDate)
        {
            try
            {
                return GetListData<FIN_DailySummaryDTO>($"EXEC GetFINDailySummaries @fromDate='{fromDate:yyyy-MM-dd}', @toDate='{toDate:yyyy-MM-dd}'");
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
