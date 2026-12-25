using Diagnostic.Common;
using Diagnostic.DataAccess;
using Diagnostic.Domain.BIL;
using Diagnostic.Domain.PT;
using Diagnostic.Domain.RPT;
using Diagnostic.Domain.SET;
using Diagnostic.Web.Helpers;
using Microsoft.AspNetCore.Authorization;
using System.Globalization;

namespace Diagnostic.Web.Pages.BIL
{
    [Authorize]
    public class BILMoneyReceiptModel(IBILInvoice invoiceMangr, IBILPayment paymentMangr, IPTPatient patientMangr, ISettings settingsMangr, ISecurity securityMangr, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Billing;

        public SET_CenterSettings Center { get; set; } = new();
        public BIL_Invoice? Invoice { get; set; }
        public IList<BIL_InvoiceItem> Items { get; set; } = new List<BIL_InvoiceItem>();
        public IList<BIL_Payment> Payments { get; set; } = new List<BIL_Payment>();
        public string PatientName { get; set; } = "—";
        public string PatientTitle { get; set; } = string.Empty;
        public string PatientCode { get; set; } = "—";
        public string AgeSex { get; set; } = "—";
        public string Phone { get; set; } = "—";
        public string Address { get; set; } = "—";
        public string PaymentMethod { get; set; } = "—";
        public string PaidInWords { get; set; } = string.Empty;
        public string StatusText { get; set; } = string.Empty;
        public string ReferredBy { get; set; } = "—";
        public string PreparedBy { get; set; } = "—";
        public string DiscountLabel { get; set; } = "Invoice Discount";
        public decimal SubTotal { get; set; }
        public decimal ItemDiscountTotal { get; set; }
        public decimal InvoiceDiscount => Invoice?.DiscountAmount ?? 0m;
        public bool HasDiscount => ItemDiscountTotal > 0 || InvoiceDiscount > 0;
        public string BarcodeSvg { get; set; } = string.Empty;
        public bool AutoPrint { get; set; }

        private readonly IBILInvoice m_Invoice = invoiceMangr;
        private readonly IBILPayment m_Payment = paymentMangr;
        private readonly IPTPatient m_Patient = patientMangr;
        private readonly ISettings m_Settings = settingsMangr;
        private readonly ISecurity m_Security = securityMangr;
        private readonly IDbLogger m_Log = logger;
        private readonly Dictionary<string, string> m_UserNames = new(StringComparer.OrdinalIgnoreCase);

        public void OnGet(int id)
        {
            try
            {
                AutoPrint = string.Equals(Request.Query["print"], "1", StringComparison.OrdinalIgnoreCase);
                Center = m_Settings.GetCenterSettings();

                Invoice = m_Invoice.GetInvoice(id);
                if (Invoice == null) return;

                Items = m_Invoice.GetInvoiceItems_ByInvoiceId(id);
                Payments = m_Payment.GetPayments_ByInvoiceId(id).OrderBy(p => p.PaymentDate).ToList();

                PT_PatientDetailDTO? patient = m_Patient.GetPatientDetail(Invoice.PatientId);
                if (patient != null)
                {
                    PatientName = $"{patient.FirstName} {patient.LastName}".Trim();
                    PatientCode = patient.PatientCode;
                    PatientTitle = patient.Gender switch
                    {
                        "Male" => "Mr.",
                        "Female" => "Mrs.",
                        _ => string.Empty
                    };

                    string genderShort = patient.Gender switch
                    {
                        "Male" => "M",
                        "Female" => "F",
                        _ => "—"
                    };

                    if (patient.DateOfBirth != default)
                    {
                        int years = ReportSchema.CalculateAgeYears(patient.DateOfBirth, Invoice.InvoiceDate);
                        if (years >= 1)
                        {
                            AgeSex = $"{years} YRS / {genderShort}";
                        }
                        else
                        {
                            DateTime asOf = Invoice.InvoiceDate;
                            int months = Math.Max(0, (asOf.Year - patient.DateOfBirth.Year) * 12 + asOf.Month - patient.DateOfBirth.Month);
                            if (patient.DateOfBirth.Day > asOf.Day) months = Math.Max(0, months - 1);
                            AgeSex = $"{months} MONTHS / {genderShort}";
                        }
                    }

                    Phone = string.IsNullOrWhiteSpace(patient.Phone) ? "—" : patient.Phone;
                    Address = string.IsNullOrWhiteSpace(patient.Address) ? "—" : patient.Address;
                }

                int? methodId = Payments.LastOrDefault()?.PaymentMethodLookupId ?? Invoice.PaymentMethodLookupId;
                PaymentMethod = methodId switch
                {
                    1 => "Cash",
                    2 => "Card",
                    3 => "bKash / Nagad",
                    4 => "Insurance",
                    _ => "—"
                };

                PaidInWords = AmountInWords(Invoice.PaidAmount);
                StatusText = Invoice.DueAmount <= 0 ? "PAID" : (Invoice.PaidAmount > 0 ? "PARTIAL" : "DUE");

                // Discount breakdown, referrer, preparer and barcode
                SubTotal = Items.Sum(x => x.Quantity * x.UnitPrice);
                ItemDiscountTotal = Items.Sum(x => x.Discount);
                ReferredBy = string.IsNullOrWhiteSpace(Invoice.ReferredBy) ? "—" : Invoice.ReferredBy;
                PreparedBy = ResolvePreparedBy(Invoice);
                DiscountLabel = Invoice.DiscountPercent.HasValue && Invoice.DiscountPercent.Value > 0
                    ? $"Invoice Discount ({Invoice.DiscountPercent.Value:0.##}%)"
                    : "Invoice Discount";
                try
                {
                    BarcodeSvg = Code128.ToSvg(Invoice.InvoiceNo);
                }
                catch
                {
                    BarcodeSvg = string.Empty;
                }
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        /// <summary>Full name of the user who prepared the receipt (stored on the invoice, fallback to the login user record).</summary>
        private string ResolvePreparedBy(BIL_Invoice invoice)
        {
            if (!string.IsNullOrWhiteSpace(invoice.PreparedBy)) return invoice.PreparedBy;
            if (string.IsNullOrWhiteSpace(invoice.RecordedBy)) return "—";
            return GetUserDisplayName(invoice.RecordedBy);
        }

        /// <summary>Display name (full name when available) for a recorded-by user name.</summary>
        public string GetRecordedByName(string? userName)
        {
            if (string.IsNullOrWhiteSpace(userName)) return "—";
            return GetUserDisplayName(userName);
        }

        private string GetUserDisplayName(string userName)
        {
            if (m_UserNames.TryGetValue(userName, out string? cached)) return cached;

            string display = userName;
            try
            {
                var user = m_Security.GetUserByUserName(userName);
                if (user != null && !string.IsNullOrWhiteSpace(user.FullName)) display = user.FullName;
            }
            catch
            {
                // fall back to the user name
            }
            m_UserNames[userName] = display;
            return display;
        }

        public string GetPaymentMethodName(int? paymentMethodLookupId)
        {
            return paymentMethodLookupId switch
            {
                1 => "Cash",
                2 => "Card",
                3 => "bKash / Nagad",
                4 => "Insurance",
                _ => "—"
            };
        }

        /// <summary>Converts an amount to words using the Bangladeshi numbering system (Crore / Lakh / Thousand).</summary>
        public static string AmountInWords(decimal amount)
        {
            long taka = (long)Math.Floor(amount);
            int poisha = (int)Math.Round((amount - taka) * 100m, MidpointRounding.AwayFromZero);

            string words = NumberToWords(taka) + " Taka";
            if (poisha > 0)
            {
                words += " and " + NumberToWords(poisha) + " Poisha";
            }
            return words + " Only";
        }

        private static string NumberToWords(long number)
        {
            if (number == 0) return "Zero";

            var parts = new List<string>();

            long crore = number / 10000000;
            number %= 10000000;
            long lakh = number / 100000;
            number %= 100000;
            long thousand = number / 1000;
            number %= 1000;
            long hundred = number / 100;
            long rest = number % 100;

            if (crore > 0) parts.Add(NumberToWords(crore) + " Crore");
            if (lakh > 0) parts.Add(TwoDigits(lakh) + " Lakh");
            if (thousand > 0) parts.Add(TwoDigits(thousand) + " Thousand");
            if (hundred > 0) parts.Add(TwoDigits(hundred) + " Hundred");
            if (rest > 0) parts.Add(TwoDigits(rest));

            return string.Join(" ", parts);
        }

        private static string TwoDigits(long number)
        {
            string[] ones =
            {
                "", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten",
                "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen"
            };
            string[] tens = { "", "", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };

            if (number < 20) return ones[number];
            long unit = number % 10;
            return tens[number / 10] + (unit > 0 ? " " + ones[unit] : string.Empty);
        }
    }
}
