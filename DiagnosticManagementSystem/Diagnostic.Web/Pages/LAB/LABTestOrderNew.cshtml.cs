using Diagnostic.Common;
using Diagnostic.DataAccess;
using Diagnostic.Domain.LAB;
using Diagnostic.Domain.PT;
using Diagnostic.Web.Pages.PT;
using Diagnostic.Web.Security;
using Microsoft.AspNetCore.Authorization;
using System.Text.RegularExpressions;

namespace Diagnostic.Web.Pages.LAB
{
    [Authorize]
    public class LABTestOrderNewModel(ILABTest testMangr, ILABTestOrder orderMangr,
        IPTPatient patientMangr, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Laboratory;

        [BindProperty]
        public LAB_TestOrder Order { get; set; } = new();

        // Order rows posted as parallel lists (same order, same length).
        [BindProperty] public List<int> ItemTestIds { get; set; } = new();
        [BindProperty] public List<string> ItemDescriptions { get; set; } = new();
        [BindProperty] public List<int> ItemQtys { get; set; } = new();
        [BindProperty] public List<decimal> ItemPrices { get; set; } = new();
        [BindProperty] public List<decimal> ItemDiscounts { get; set; } = new();

        // Order level discount: type is "amount" or "percent".
        [BindProperty] public string OrderDiscountType { get; set; } = "amount";
        [BindProperty] public decimal OrderDiscountValue { get; set; }

        public IList<PT_PatientListDTO> PatientList { get; set; } = new List<PT_PatientListDTO>();
        public IList<LAB_TestListDTO> TestList { get; set; } = new List<LAB_TestListDTO>();
        public IList<DoctorListDTO> DoctorList { get; set; } = new List<DoctorListDTO>();
        public List<OrderRowVm> Rows { get; set; } = new();
        public string NextOrderNo { get; set; } = string.Empty;
        public string PreparedByName { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;

        private readonly ILABTest m_Test = testMangr;
        private readonly ILABTestOrder m_Order = orderMangr;
        private readonly IPTPatient m_Patient = patientMangr;
        private readonly IDbLogger m_Log = logger;

        /// <summary>Display name of the signed-in user (from the login cookie claims).</summary>
        private string CurrentUserFullName =>
            User.FindFirst(SecurityClaims.FullNameClaim)?.Value ?? User.Identity?.Name ?? "unknown";

        private string CurrentUserName => User.Identity?.Name ?? "unknown";

        public void OnGet(int? patientId, int? appointmentId)
        {
            try
            {
                LoadLookups();
                NextOrderNo = m_Order.PeekNextOrderNo();
                Order.OrderDate = DateTime.Today;
                if (patientId.HasValue) Order.PatientId = patientId.Value;
                if (appointmentId.HasValue) Order.AppointmentId = appointmentId.Value;
                Rows = new List<OrderRowVm> { new() };
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(CurrentUserName, ex.ToString());
                throw;
            }
        }

        public IActionResult OnPost()
        {
            try
            {
                LoadLookups();

                // ---- patient must exist ----
                if (Order.PatientId <= 0 || m_Patient.GetPatient(Order.PatientId) == null)
                {
                    ErrorMessage = "Please select a patient, or tick \"New patient?\" to add one first.";
                    BuildRowsFromPost();
                    return Page();
                }

                // ---- rebuild items from the posted rows (never trust client totals) ----
                var testById = TestList.ToDictionary(t => t.Id);
                var items = new List<LAB_TestOrderItem>();
                int rowCount = Math.Max(ItemTestIds.Count, ItemDescriptions.Count);

                for (int i = 0; i < rowCount; i++)
                {
                    int testId = i < ItemTestIds.Count ? ItemTestIds[i] : 0;
                    string desc = i < ItemDescriptions.Count ? (ItemDescriptions[i] ?? string.Empty).Trim() : string.Empty;
                    int qty = i < ItemQtys.Count && ItemQtys[i] > 0 ? ItemQtys[i] : 1;
                    decimal price = i < ItemPrices.Count ? ItemPrices[i] : 0m;
                    decimal discount = i < ItemDiscounts.Count ? ItemDiscounts[i] : 0m;

                    // Untouched row (no test selected and no description typed)
                    if (testId <= 0 && desc.Length == 0) continue;

                    int? linkedTestId = null;
                    if (testId > 0)
                    {
                        if (!testById.TryGetValue(testId, out LAB_TestListDTO? test)) continue;
                        linkedTestId = test.Id;
                        desc = test.TestName;
                        if (price <= 0) price = test.Price;
                    }
                    else if (desc.Length == 0)
                    {
                        continue; // custom row without a description
                    }

                    if (price < 0) price = 0;
                    decimal gross = qty * price;
                    if (discount < 0) discount = 0;
                    if (discount > gross) discount = gross;

                    items.Add(new LAB_TestOrderItem
                    {
                        TestId = linkedTestId,
                        Description = desc,
                        Quantity = qty,
                        UnitPrice = price,
                        Discount = discount,
                        Total = gross - discount,
                        // Test lines start as "Ordered"; custom (non-test) lines need no lab work.
                        StatusLookupId = linkedTestId.HasValue ? 1 : 4,
                        IsActive = true,
                        RecordedBy = CurrentUserName,
                        RecordedOn = DateTime.Now
                    });
                }

                if (items.Count == 0)
                {
                    ErrorMessage = "Please add at least one test (from the dropdown) or a custom item to the order.";
                    BuildRowsFromPost();
                    return Page();
                }

                // ---- totals & discounts ----
                decimal subTotal = items.Sum(x => x.Quantity * x.UnitPrice);
                decimal itemDiscountTotal = items.Sum(x => x.Discount);
                decimal afterItemDiscount = subTotal - itemDiscountTotal;

                decimal orderDiscount;
                if (string.Equals(OrderDiscountType, "percent", StringComparison.OrdinalIgnoreCase))
                {
                    decimal percent = Math.Clamp(OrderDiscountValue, 0m, 100m);
                    orderDiscount = Math.Round(afterItemDiscount * percent / 100m, 2, MidpointRounding.AwayFromZero);
                    Order.DiscountPercent = percent;
                }
                else
                {
                    orderDiscount = Math.Clamp(OrderDiscountValue, 0m, afterItemDiscount);
                    Order.DiscountPercent = null;
                }
                if (orderDiscount > afterItemDiscount) orderDiscount = afterItemDiscount;
                if (orderDiscount < 0) orderDiscount = 0;

                Order.OrderNo = m_Order.GetNextOrderNo();
                Order.StatusLookupId = 1; // Ordered
                Order.RecordedBy = CurrentUserName;
                Order.PreparedBy = CurrentUserFullName;
                Order.RecordedOn = DateTime.Now;
                Order.IsActive = true;
                Order.ReferredBy = string.IsNullOrWhiteSpace(Order.ReferredBy) ? null : Order.ReferredBy.Trim();
                Order.DiscountReason = string.IsNullOrWhiteSpace(Order.DiscountReason) ? null : Order.DiscountReason.Trim();
                Order.DiscountAmount = orderDiscount;
                Order.TotalAmount = afterItemDiscount - orderDiscount;
                Order.PaidAmount = Math.Clamp(Order.PaidAmount, 0m, Order.TotalAmount);
                Order.DueAmount = Order.TotalAmount - Order.PaidAmount;

                int orderId = m_Order.CreateTestOrder(Order);

                foreach (var item in items)
                {
                    item.OrderId = orderId;
                    m_Order.AddTestOrderItem(item);
                }

                // Record payment if a paid amount was entered (partial payment leaves the rest as due)
                if (Order.PaidAmount > 0)
                {
                    var payment = new LAB_TestOrderPayment
                    {
                        OrderId = orderId,
                        Amount = Order.PaidAmount,
                        PaymentDate = DateTime.Now,
                        PaymentMethodLookupId = Order.PaymentMethodLookupId,
                        RecordedBy = CurrentUserName,
                        RecordedOn = DateTime.Now,
                        IsActive = true
                    };
                    m_Order.CreatePayment(payment);
                }

                return RedirectToPage("/LAB/LABTestOrderDetail", new { id = orderId });
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(CurrentUserName, ex.ToString());
                ErrorMessage = "An error occurred while saving. Please try again.";
                try
                {
                    LoadLookups();
                    NextOrderNo = m_Order.PeekNextOrderNo();
                    BuildRowsFromPost();
                }
                catch { /* keep the original error message */ }
                return Page();
            }
        }

        /// <summary>AJAX handler: inserts a new patient from the popup and returns it so it can be selected on the order.</summary>
        public JsonResult OnPostCreatePatient(NewOrderPatientInput input)
        {
            try
            {
                if (input == null)
                    return new JsonResult(new { success = false, message = "Invalid patient data." });

                string name = Regex.Replace(input.Name ?? $"{input.FirstName} {input.LastName}".Trim(), @"\s+", " ").Trim();
                string phone = (input.Phone ?? string.Empty).Trim();

                if (name.Length == 0)
                    return new JsonResult(new { success = false, message = "Patient name is required." });

                // Date of birth is derived from the age (years + months) entered in the popup
                DateTime dob;
                if (input.AgeYears.HasValue || input.AgeMonths.HasValue)
                {
                    int years = input.AgeYears ?? 0;
                    int months = input.AgeMonths ?? 0;
                    if (years < 0 || years > 130 || months < 0 || months > 11)
                        return new JsonResult(new { success = false, message = "Enter a valid age — years 0 to 130 and months 0 to 11." });
                    dob = PTPatientRegisterModel.AgeToDateOfBirth(years, months, DateTime.Today);
                }
                else
                {
                    if (!input.DateOfBirth.HasValue)
                        return new JsonResult(new { success = false, message = "Age (years / months) is required." });
                    dob = input.DateOfBirth.Value.Date;
                    if (dob > DateTime.Today)
                        return new JsonResult(new { success = false, message = "Date of birth cannot be in the future." });
                    if (dob.Year < 1900)
                        return new JsonResult(new { success = false, message = "Please enter a valid date of birth." });
                }

                if (!PTPatientRegisterModel.IsValidPhone(phone))
                    return new JsonResult(new { success = false, message = "Phone number must start with 0 and be exactly 11 digits." });

                PTPatientRegisterModel.SplitName(name, out string first, out string last);

                var patient = new PT_Patient
                {
                    PatientCode = m_Patient.GetNextPatientCode(),
                    FirstName = first,
                    LastName = last,
                    DateOfBirth = dob,
                    GenderLookupId = input.GenderLookupId is > 0 ? input.GenderLookupId.Value : (int?)null,
                    BloodGroup = (input.BloodGroup ?? string.Empty).Trim(),
                    Phone = phone,
                    Email = (input.Email ?? string.Empty).Trim(),
                    Address = (input.Address ?? string.Empty).Trim(),
                    IsActive = true,
                    RecordedBy = CurrentUserName,
                    RecordedOn = DateTime.Now
                };

                int id = m_Patient.CreatePatient(patient);

                return new JsonResult(new
                {
                    success = true,
                    id,
                    name = $"{patient.FirstName} {patient.LastName}".Trim(),
                    code = patient.PatientCode,
                    phone = patient.Phone
                });
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(CurrentUserName, ex.ToString());
                return new JsonResult(new { success = false, message = "Could not save the patient. Please try again." });
            }
        }

        private void LoadLookups()
        {
            PatientList = m_Patient.GetAllPatients();
            TestList = m_Test.GetAllTests();
            DoctorList = m_Patient.GetAllDoctors();
            PreparedByName = CurrentUserFullName;
        }

        private void BuildRowsFromPost()
        {
            Rows = new List<OrderRowVm>();
            int n = Math.Max(ItemTestIds.Count, Math.Max(ItemDescriptions.Count,
                    Math.Max(ItemQtys.Count, Math.Max(ItemPrices.Count, ItemDiscounts.Count))));

            for (int i = 0; i < n; i++)
            {
                Rows.Add(new OrderRowVm
                {
                    TestId = i < ItemTestIds.Count ? ItemTestIds[i] : 0,
                    Description = i < ItemDescriptions.Count ? ItemDescriptions[i] ?? string.Empty : string.Empty,
                    Qty = i < ItemQtys.Count && ItemQtys[i] > 0 ? ItemQtys[i] : 1,
                    Price = i < ItemPrices.Count ? ItemPrices[i] : 0m,
                    Discount = i < ItemDiscounts.Count ? ItemDiscounts[i] : 0m
                });
            }

            if (Rows.Count == 0) Rows.Add(new OrderRowVm());
        }
    }

    public class OrderRowVm
    {
        public int TestId { get; set; }          // > 0 linked test, -1 custom item, 0 not selected
        public string Description { get; set; } = string.Empty;
        public int Qty { get; set; } = 1;
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
    }

    public class NewOrderPatientInput
    {
        public string? Name { get; set; }
        public int? AgeYears { get; set; }
        public int? AgeMonths { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public int? GenderLookupId { get; set; }
        public string? BloodGroup { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
    }
}
