using Diagnostic.Domain.BIL;

namespace Diagnostic.DataAccess
{
    public interface IBILPayment
    {
        #region Payment
        IList<BIL_Payment> GetPayments_ByInvoiceId(int invoiceId);
        int CreatePayment(BIL_Payment entity);
        #endregion Payment
    }
}
