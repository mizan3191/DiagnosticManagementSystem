using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.BIL;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.BIL
{
    [Authorize]
    public class BILInvoiceDetailModel(IBILInvoice invoiceMangr, IBILPayment paymentMangr, ILookupService lookups, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Billing;
        public BIL_Invoice? Invoice { get; set; }
        public IList<BIL_InvoiceItem> Items { get; set; } = new List<BIL_InvoiceItem>();
        public IList<BIL_Payment> Payments { get; set; } = new List<BIL_Payment>();
        public string SuccessMessage { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;

        private readonly IBILInvoice m_Invoice = invoiceMangr;
        private readonly IBILPayment m_Payment = paymentMangr;
        private readonly ILookupService m_Lookups = lookups;
        private readonly IDbLogger m_Log = logger;
        private Dictionary<int, string>? m_PaymentMethods;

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

        public IActionResult OnPost(int invoiceId, decimal amount, int paymentMethod, string notes)
        {
            try
            {
                var inv = m_Invoice.GetInvoice(invoiceId);
                if (inv == null)
                {
                    ErrorMessage = "Invoice not found.";
                    return Page();
                }

                if (amount <= 0)
                {
                    ErrorMessage = "Enter a valid payment amount.";
                    LoadData(invoiceId);
                    return Page();
                }

                if (amount > inv.DueAmount)
                {
                    ErrorMessage = $"Payment cannot exceed the due amount (৳{inv.DueAmount:N2}).";
                    LoadData(invoiceId);
                    return Page();
                }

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
                inv.PaidAmount += amount;
                inv.DueAmount = inv.TotalAmount - inv.PaidAmount;
                if (inv.DueAmount < 0) inv.DueAmount = 0;
                m_Invoice.UpdateInvoice(inv);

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

        public string GetPaymentMethodName(int? paymentMethodLookupId)
        {
            if (!paymentMethodLookupId.HasValue) return "—";
            m_PaymentMethods ??= m_Lookups.GetPaymentMethods().ToDictionary(x => x.Id, x => x.Name);
            return m_PaymentMethods.TryGetValue(paymentMethodLookupId.Value, out string? name) ? name : "—";
        }

        private void LoadData(int id)
        {
            Invoice = m_Invoice.GetInvoice(id);
            Items = m_Invoice.GetInvoiceItems_ByInvoiceId(id);
            Payments = m_Payment.GetPayments_ByInvoiceId(id);
        }
    }
}
