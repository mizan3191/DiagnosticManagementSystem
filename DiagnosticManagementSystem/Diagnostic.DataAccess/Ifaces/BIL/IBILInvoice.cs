using Diagnostic.Domain.BIL;

namespace Diagnostic.DataAccess
{
    public interface IBILInvoice
    {
        #region Invoice
        IList<BIL_InvoiceListDTO> GetAllInvoices();
        IList<BIL_InvoiceListDTO> GetInvoices_ByPatientId(int patientId);
        BIL_Invoice? GetInvoice(int invoiceId);
        IList<BIL_InvoiceItem> GetInvoiceItems_ByInvoiceId(int invoiceId);
        int CreateInvoice(BIL_Invoice entity);
        bool UpdateInvoice(BIL_Invoice entity);
        string GetNextInvoiceNo();
        #endregion Invoice
    }
}
