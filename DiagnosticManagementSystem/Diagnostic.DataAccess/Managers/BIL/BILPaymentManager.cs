using Diagnostic.Domain.BIL;
using System.Diagnostics;

namespace Diagnostic.DataAccess.Managers.BIL
{
    public class BILPaymentManager : BaseDataManager, IBILPayment
    {
        public BILPaymentManager(DiagnosticDbConModel context) : base(context) { }

        #region Payment

        public IList<BIL_Payment> GetPayments_ByInvoiceId(int invoiceId)
        {
            try
            {
                return GetEntityListDataNoTracking<BIL_Payment>(x => x.InvoiceId == invoiceId && x.IsActive);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public int CreatePayment(BIL_Payment entity)
        {
            try
            {
                AddUpdateEntity<BIL_Payment>(entity);
                return entity.Id;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        #endregion Payment
    }
}
