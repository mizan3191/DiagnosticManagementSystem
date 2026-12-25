using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.BIL;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.BIL
{
    [Authorize]
    public class BILInvoiceListModel(IBILInvoice invoiceMangr, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Billing;
        public IList<BIL_InvoiceListDTO> InvoiceList { get; set; } = new List<BIL_InvoiceListDTO>();
        public decimal TotalPaid { get; set; }
        public decimal TotalDue { get; set; }
        public string ScanMessage { get; set; } = string.Empty;

        private readonly IBILInvoice m_Invoice = invoiceMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet()
        {
            LoadList();
        }

        /// <summary>Looks up an invoice by the number scanned from the receipt barcode and opens its detail page.</summary>
        public IActionResult OnGetFind(string? invoiceNo)
        {
            try
            {
                string no = (invoiceNo ?? string.Empty).Trim();
                if (no.Length == 0)
                {
                    LoadList();
                    ScanMessage = "Please scan the receipt barcode or type an invoice number.";
                    return Page();
                }

                BIL_InvoiceListDTO? invoice = m_Invoice.GetInvoiceByNo(no);
                if (invoice == null)
                {
                    LoadList();
                    ScanMessage = $"No invoice was found for \"{no}\". Please check the invoice number.";
                    return Page();
                }

                return RedirectToPage("/BIL/BILInvoiceDetail", new { id = invoice.Id });
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        private void LoadList()
        {
            try
            {
                InvoiceList = m_Invoice.GetAllInvoices();
                TotalPaid = InvoiceList.Sum(x => x.PaidAmount);
                TotalDue = InvoiceList.Sum(x => x.DueAmount);
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }
    }
}
