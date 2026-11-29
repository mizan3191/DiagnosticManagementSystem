using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.BIL;
using Diagnostic.Domain.PT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diagnostic.Web.Pages.BIL
{
    [Authorize]
    public class BILInvoiceNewModel(IBILInvoice invoiceMangr, IBILPayment paymentMangr,
        IPTPatient patientMangr, IDbLogger logger) : SecurityPage
    {
        [BindProperty]
        public BIL_Invoice Invoice { get; set; } = new();

        [BindProperty]
        public List<string> ItemDescriptions { get; set; } = new();
        [BindProperty]
        public List<int> ItemQtys { get; set; } = new();
        [BindProperty]
        public List<decimal> ItemPrices { get; set; } = new();
        [BindProperty]
        public List<decimal> ItemTotals { get; set; } = new();

        public IList<PT_PatientListDTO> PatientList { get; set; } = new List<PT_PatientListDTO>();
        public string NextInvoiceNo { get; set; } = string.Empty;
        public string? ErrorMessage { get; set; }

        private readonly IBILInvoice m_Invoice = invoiceMangr;
        private readonly IBILPayment m_Payment = paymentMangr;
        private readonly IPTPatient m_Patient = patientMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet()
        {
            try
            {
                PatientList = m_Patient.GetAllPatients();
                NextInvoiceNo = m_Invoice.GetNextInvoiceNo();
                Invoice.InvoiceDate = DateTime.Today;
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        public IActionResult OnPost()
        {
            try
            {
                Invoice.InvoiceNo = m_Invoice.GetNextInvoiceNo();
                Invoice.RecordedBy = User.Identity?.Name ?? "unknown";
                Invoice.RecordedOn = DateTime.Now;
                Invoice.IsActive = true;

                int invoiceId = m_Invoice.CreateInvoice(Invoice);

                // Save invoice items
                for (int i = 0; i < ItemDescriptions.Count; i++)
                {
                    if (!string.IsNullOrWhiteSpace(ItemDescriptions[i]))
                    {
                        // Items are saved via EF through invoice
                    }
                }

                // Record payment if paid amount > 0
                if (Invoice.PaidAmount > 0)
                {
                    var payment = new BIL_Payment
                    {
                        InvoiceId = invoiceId,
                        Amount = Invoice.PaidAmount,
                        PaymentDate = DateTime.Now,
                        PaymentMethodLookupId = Invoice.PaymentMethodLookupId,
                        RecordedBy = User.Identity?.Name ?? "unknown",
                        RecordedOn = DateTime.Now,
                        IsActive = true
                    };
                    m_Payment.CreatePayment(payment);
                }

                return RedirectToPage("/BIL/BILInvoiceDetail", new { invoiceId });
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                ErrorMessage = "An error occurred while saving. Please try again.";
                PatientList = m_Patient.GetAllPatients();
                NextInvoiceNo = m_Invoice.GetNextInvoiceNo();
                return Page();
            }
        }
    }
}
