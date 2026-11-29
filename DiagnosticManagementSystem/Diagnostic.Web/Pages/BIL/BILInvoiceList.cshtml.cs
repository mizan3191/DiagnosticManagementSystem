using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.BIL;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.BIL
{
    [Authorize]
    public class BILInvoiceListModel(IBILInvoice invoiceMangr, IDbLogger logger) : SecurityPage
    {
        public IList<BIL_InvoiceListDTO> InvoiceList { get; set; } = new List<BIL_InvoiceListDTO>();
        public decimal TotalPaid { get; set; }
        public decimal TotalDue { get; set; }

        private readonly IBILInvoice m_Invoice = invoiceMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet()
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
