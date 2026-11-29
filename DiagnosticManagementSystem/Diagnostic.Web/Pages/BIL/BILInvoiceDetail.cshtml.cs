using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.BIL;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.BIL
{
    [Authorize]
    public class BILInvoiceDetailModel(IBILInvoice invoiceMangr, IBILPayment paymentMangr, IDbLogger logger) : SecurityPage
    {
        public BIL_Invoice? Invoice { get; set; }
        public IList<BIL_InvoiceItem> Items { get; set; } = new List<BIL_InvoiceItem>();
        public IList<BIL_Payment> Payments { get; set; } = new List<BIL_Payment>();
        public string SuccessMessage { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;

        private readonly IBILInvoice m_Invoice = invoiceMangr;
        private readonly IBILPayment m_Payment = paymentMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet(int id)
        {
            try
            {
                LoadData(id);
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        public IActionResult OnPost(int invoiceId, decimal amount, int paymentMethod, string? notes)
        {
            try
            {
                var payment = new BIL_Payment
                {
                    InvoiceId = invoiceId,
                    Amount = amount,
                    PaymentDate = DateTime.Now,
                    PaymentMethodLookupId = paymentMethod,
                    Notes = notes,
                    RecordedBy = User.Identity?.Name ?? "system"
                };
                m_Payment.CreatePayment(payment);

                // Update invoice paid/due amounts
                var inv = m_Invoice.GetInvoice(invoiceId);
                if (inv != null)
                {
                    inv.PaidAmount += amount;
                    inv.DueAmount = inv.TotalAmount - inv.PaidAmount;
                    if (inv.DueAmount < 0) inv.DueAmount = 0;
                    m_Invoice.UpdateInvoice(inv);
                }

                SuccessMessage = $"Payment of ৳{amount:N2} recorded successfully.";
                LoadData(invoiceId);
                return Page();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        private void LoadData(int id)
        {
            Invoice = m_Invoice.GetInvoice(id);
            Items = m_Invoice.GetInvoiceItems_ByInvoiceId(id);
            Payments = m_Payment.GetPayments_ByInvoiceId(id);
        }
    }
}
