using Diagnostic.Domain.BIL;

namespace Diagnostic.DataAccess
{
    public interface IBILInvoice
    {
        #region Invoice
        IList<BIL_InvoiceListDTO> GetAllInvoices();
        IList<BIL_InvoiceListDTO> GetInvoices_ByPatientId(int patientId);
        BIL_InvoiceListDTO? GetInvoiceByNo(string invoiceNo);
        BIL_Invoice? GetInvoice(int invoiceId);
        IList<BIL_InvoiceItem> GetInvoiceItems_ByInvoiceId(int invoiceId);
        int CreateInvoice(BIL_Invoice entity);
        int CreateInvoiceItem(BIL_InvoiceItem item);
        bool UpdateInvoice(BIL_Invoice entity);
        string GetNextInvoiceNo();
        string PeekNextInvoiceNo();
        #endregion Invoice
    }
}
