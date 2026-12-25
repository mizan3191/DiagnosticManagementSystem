using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.LAB;
using Diagnostic.Domain.PT;
using Diagnostic.Domain.RPT;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.LAB
{
    [Authorize]
    public class LABTestOrderDetailModel(ILABTestOrder orderMangr, IPTPatient patientMangr, IRPTReport reportMangr, ILookupService lookups, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Laboratory;
        public LAB_TestOrder? Order { get; set; }
        public IList<LAB_TestOrderItemDTO> Items { get; set; } = new List<LAB_TestOrderItemDTO>();
        public IList<LAB_TestOrderPayment> Payments { get; set; } = new List<LAB_TestOrderPayment>();

        /// <summary>Order item ids that already have a saved report (they can be marked "Ready For Delivery").</summary>
        public HashSet<int> ReportItemIds { get; set; } = new HashSet<int>();
        public string PatientName { get; set; } = "—";
        public string PatientCode { get; set; } = "—";
        public string SuccessMessage { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;

        private readonly ILABTestOrder m_Order = orderMangr;
        private readonly IPTPatient m_Patient = patientMangr;
        private readonly IRPTReport m_Report = reportMangr;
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

        public IActionResult OnPost(int id, int itemId, int newStatus)
        {
            try
            {
                m_Order.UpdateTestOrderItemStatus(itemId, newStatus, User.Identity?.Name ?? "system");
                SuccessMessage = "Item status updated.";
                return RedirectToPage(new { id });
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        /// <summary>Records a payment against the remaining due of this order.</summary>
        public IActionResult OnPostPayment(int id, decimal amount, int paymentMethod, string? notes)
        {
            try
            {
                var order = m_Order.GetTestOrder(id);
                if (order == null)
                {
                    ErrorMessage = "Order not found.";
                    return Page();
                }

                if (amount <= 0)
                {
                    ErrorMessage = "Enter a valid payment amount.";
                    LoadData(id);
                    return Page();
                }

                if (amount > order.DueAmount)
                {
                    ErrorMessage = $"Payment cannot exceed the due amount (৳{order.DueAmount:N2}).";
                    LoadData(id);
                    return Page();
                }

                m_Order.CreatePayment(new LAB_TestOrderPayment
                {
                    OrderId = id,
                    Amount = amount,
                    PaymentDate = DateTime.Now,
                    PaymentMethodLookupId = paymentMethod,
                    Notes = notes,
                    RecordedBy = User.Identity?.Name ?? "system",
                    RecordedOn = DateTime.Now,
                    IsActive = true
                });

                order.PaidAmount += amount;
                order.DueAmount = Math.Max(0m, order.TotalAmount - order.PaidAmount);
                if (order.PaymentMethodLookupId == null) order.PaymentMethodLookupId = paymentMethod;
                m_Order.UpdateTestOrder(order);

                SuccessMessage = $"Payment of ৳{amount:N2} recorded successfully.";
                LoadData(id);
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
            Order = m_Order.GetTestOrder(id);
            Items = m_Order.GetTestOrderItems_ByOrderId(id);
            Payments = m_Order.GetPayments_ByOrderId(id).OrderBy(p => p.PaymentDate).ToList();
            ReportItemIds = m_Report.GetReports_ByOrderId(id)
                .Select(r => r.TestOrderItemId)
                .ToHashSet();

            if (Order != null)
            {
                PT_PatientDetailDTO? patient = m_Patient.GetPatientDetail(Order.PatientId);
                if (patient != null)
                {
                    PatientName = $"{patient.FirstName} {patient.LastName}".Trim();
                    PatientCode = patient.PatientCode;
                }
            }
        }
    }
}
