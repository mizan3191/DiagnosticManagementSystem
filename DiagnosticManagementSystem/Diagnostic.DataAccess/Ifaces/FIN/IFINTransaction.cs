using Diagnostic.Domain.FIN;

namespace Diagnostic.DataAccess
{
    public interface IFINTransaction
    {
        #region Transaction
        IList<FIN_Transaction> GetTransactions_ByDate(DateTime date);
        FIN_DailySummaryDTO GetDailySummary(DateTime date);
        IList<FIN_MonthlySummaryDTO> GetMonthlySummary(int month, int year);
        int CreateTransaction(FIN_Transaction entity);
        #endregion Transaction
    }
}
