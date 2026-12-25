using Diagnostic.Common;
using Diagnostic.DataAccess;
using Diagnostic.Domain.LAB;
using Diagnostic.Domain.PT;
using Diagnostic.Domain.RPT;
using Diagnostic.Domain.SET;
using Diagnostic.Web.Helpers;
using Diagnostic.Web.Pages.BIL;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.LAB
{
    [Authorize]
    public class LABTestOrderReceiptModel(ILABTestOrder orderMangr, IPTPatient patientMangr, ISettings settingsMangr,
        ISecurity securityMangr, ILookupService lookups, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Laboratory;

        public SET_CenterSettings Center { get; set; } = new();
        public LAB_TestOrder? Order { get; set; }
        public IList<LAB_TestOrderItemDTO> Items { get; set; } = new List<LAB_TestOrderItemDTO>();
        public IList<LAB_TestOrderPayment> Payments { get; set; } = new List<LAB_TestOrderPayment>();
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
        public string DiscountLabel { get; set; } = "Order Discount";
        public decimal SubTotal { get; set; }
        public decimal ItemDiscountTotal { get; set; }
        public decimal OrderDiscount => Order?.DiscountAmount ?? 0m;
        public bool HasDiscount => ItemDiscountTotal > 0 || OrderDiscount > 0;
        public string BarcodeSvg { get; set; } = string.Empty;
        public bool AutoPrint { get; set; }

        private readonly ILABTestOrder m_Order = orderMangr;
        private readonly IPTPatient m_Patient = patientMangr;
        private readonly ISettings m_Settings = settingsMangr;
        private readonly ISecurity m_Security = securityMangr;
        private readonly ILookupService m_Lookups = lookups;
        private readonly IDbLogger m_Log = logger;
        private readonly Dictionary<string, string> m_UserNames = new(StringComparer.OrdinalIgnoreCase);
        private Dictionary<int, string>? m_PaymentMethods;

        public void OnGet(int id)
        {
            try
            {
                AutoPrint = string.Equals(Request.Query["print"], "1", StringComparison.OrdinalIgnoreCase);
                Center = m_Settings.GetCenterSettings();

                Order = m_Order.GetTestOrder(id);
                if (Order == null) return;

                Items = m_Order.GetTestOrderItems_ByOrderId(id);
                Payments = m_Order.GetPayments_ByOrderId(id).OrderBy(p => p.PaymentDate).ToList();

                PT_PatientDetailDTO? patient = m_Patient.GetPatientDetail(Order.PatientId);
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
                        int years = ReportSchema.CalculateAgeYears(patient.DateOfBirth, Order.OrderDate);
                        if (years >= 1)
                        {
                            AgeSex = $"{years} YRS / {genderShort}";
                        }
                        else
                        {
                            DateTime asOf = Order.OrderDate;
                            int months = Math.Max(0, (asOf.Year - patient.DateOfBirth.Year) * 12 + asOf.Month - patient.DateOfBirth.Month);
                            if (patient.DateOfBirth.Day > asOf.Day) months = Math.Max(0, months - 1);
                            AgeSex = $"{months} MONTHS / {genderShort}";
                        }
                    }

                    Phone = string.IsNullOrWhiteSpace(patient.Phone) ? "—" : patient.Phone;
                    Address = string.IsNullOrWhiteSpace(patient.Address) ? "—" : patient.Address;
                }

                int? methodId = Payments.LastOrDefault()?.PaymentMethodLookupId ?? Order.PaymentMethodLookupId;
                PaymentMethod = GetPaymentMethodName(methodId);

                PaidInWords = BILMoneyReceiptModel.AmountInWords(Order.PaidAmount);
                StatusText = Order.DueAmount <= 0 ? "PAID" : (Order.PaidAmount > 0 ? "PARTIAL" : "DUE");

                // Discount breakdown, referrer, preparer and barcode
                SubTotal = Items.Sum(x => x.Quantity * x.UnitPrice);
                ItemDiscountTotal = Items.Sum(x => x.Discount);
                ReferredBy = string.IsNullOrWhiteSpace(Order.ReferredBy) ? "—" : Order.ReferredBy;
                PreparedBy = ResolvePreparedBy(Order);
                DiscountLabel = Order.DiscountPercent.HasValue && Order.DiscountPercent.Value > 0
                    ? $"Order Discount ({Order.DiscountPercent.Value:0.##}%)"
                    : "Order Discount";
                try
                {
                    BarcodeSvg = Code128.ToSvg(Order.OrderNo);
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

        /// <summary>Full name of the user who prepared the receipt (stored on the order, fallback to the login user record).</summary>
        private string ResolvePreparedBy(LAB_TestOrder order)
        {
            if (!string.IsNullOrWhiteSpace(order.PreparedBy)) return order.PreparedBy;
            if (string.IsNullOrWhiteSpace(order.RecordedBy)) return "—";
            return GetUserDisplayName(order.RecordedBy);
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
            if (!paymentMethodLookupId.HasValue) return "—";
            m_PaymentMethods ??= m_Lookups.GetPaymentMethods().ToDictionary(x => x.Id, x => x.Name);
            return m_PaymentMethods.TryGetValue(paymentMethodLookupId.Value, out string? name) ? name : "—";
        }
    }
}
