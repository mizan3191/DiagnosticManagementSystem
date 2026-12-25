using Diagnostic.Common;
using Diagnostic.DataAccess;
using Diagnostic.Domain.BIL;
using Diagnostic.Domain.LAB;
using Diagnostic.Domain.PT;
using Diagnostic.Web.Pages.PT;
using Diagnostic.Web.Security;
using Microsoft.AspNetCore.Authorization;
using System.Text.RegularExpressions;

namespace Diagnostic.Web.Pages.BIL
{
    [Authorize]
    public class BILInvoiceNewModel(IBILInvoice invoiceMangr, IBILPayment paymentMangr,
        IPTPatient patientMangr, ILABTest testMangr, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Billing;

        [BindProperty]
        public BIL_Invoice Invoice { get; set; } = new();

        // Invoice rows posted as parallel lists (same order, same length).
        [BindProperty] public List<int> ItemTestIds { get; set; } = new();
        [BindProperty] public List<string> ItemDescriptions { get; set; } = new();
        [BindProperty] public List<int> ItemQtys { get; set; } = new();
        [BindProperty] public List<decimal> ItemPrices { get; set; } = new();
        [BindProperty] public List<decimal> ItemDiscounts { get; set; } = new();

        // Invoice level discount: type is "amount" or "percent".
        [BindProperty] public string InvoiceDiscountType { get; set; } = "amount";
        [BindProperty] public decimal InvoiceDiscountValue { get; set; }

        public IList<PT_PatientListDTO> PatientList { get; set; } = new List<PT_PatientListDTO>();
        public IList<LAB_TestListDTO> TestList { get; set; } = new List<LAB_TestListDTO>();
        public IList<DoctorListDTO> DoctorList { get; set; } = new List<DoctorListDTO>();
        public List<InvoiceRowVm> Rows { get; set; } = new();
        public string NextInvoiceNo { get; set; } = string.Empty;
        public string PreparedByName { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;

        private readonly IBILInvoice m_Invoice = invoiceMangr;
        private readonly IBILPayment m_Payment = paymentMangr;
        private readonly IPTPatient m_Patient = patientMangr;
        private readonly ILABTest m_Test = testMangr;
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
                NextInvoiceNo = m_Invoice.PeekNextInvoiceNo();
                Invoice.InvoiceDate = DateTime.Today;
                if (patientId.HasValue) Invoice.PatientId = patientId.Value;
                if (appointmentId.HasValue) Invoice.AppointmentId = appointmentId.Value;
                Rows = new List<InvoiceRowVm> { new() };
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
                if (Invoice.PatientId <= 0 || m_Patient.GetPatient(Invoice.PatientId) == null)
                {
                    ErrorMessage = "Please select a patient, or tick \"New patient?\" to add one first.";
                    BuildRowsFromPost();
                    return Page();
                }

                // ---- rebuild items from the posted rows (never trust client totals) ----
                var testById = TestList.ToDictionary(t => t.Id);
                var items = new List<BIL_InvoiceItem>();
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

                    items.Add(new BIL_InvoiceItem
                    {
                        TestId = linkedTestId,
                        Description = desc,
                        Quantity = qty,
                        UnitPrice = price,
                        Discount = discount,
                        Total = gross - discount,
                        IsActive = true,
                        RecordedBy = CurrentUserName,
                        RecordedOn = DateTime.Now
                    });
                }

                if (items.Count == 0)
                {
                    ErrorMessage = "Please add at least one test (from the dropdown) or a custom item to the invoice.";
                    BuildRowsFromPost();
                    return Page();
                }

                // ---- totals & discounts ----
                decimal subTotal = items.Sum(x => x.Quantity * x.UnitPrice);
                decimal itemDiscountTotal = items.Sum(x => x.Discount);
                decimal afterItemDiscount = subTotal - itemDiscountTotal;

                decimal invoiceDiscount;
                if (string.Equals(InvoiceDiscountType, "percent", StringComparison.OrdinalIgnoreCase))
                {
                    decimal percent = Math.Clamp(InvoiceDiscountValue, 0m, 100m);
                    invoiceDiscount = Math.Round(afterItemDiscount * percent / 100m, 2, MidpointRounding.AwayFromZero);
                    Invoice.DiscountPercent = percent;
                }
                else
                {
                    invoiceDiscount = Math.Clamp(InvoiceDiscountValue, 0m, afterItemDiscount);
                    Invoice.DiscountPercent = null;
                }
                if (invoiceDiscount > afterItemDiscount) invoiceDiscount = afterItemDiscount;
                if (invoiceDiscount < 0) invoiceDiscount = 0;

                Invoice.InvoiceNo = m_Invoice.GetNextInvoiceNo();
                Invoice.RecordedBy = CurrentUserName;
                Invoice.PreparedBy = CurrentUserFullName;
                Invoice.RecordedOn = DateTime.Now;
                Invoice.IsActive = true;
                Invoice.ReferredBy = string.IsNullOrWhiteSpace(Invoice.ReferredBy) ? null : Invoice.ReferredBy.Trim();
                Invoice.DiscountReason = string.IsNullOrWhiteSpace(Invoice.DiscountReason) ? null : Invoice.DiscountReason.Trim();
                Invoice.DiscountAmount = invoiceDiscount;
                Invoice.TotalAmount = afterItemDiscount - invoiceDiscount;
                Invoice.PaidAmount = Math.Clamp(Invoice.PaidAmount, 0m, Invoice.TotalAmount);
                Invoice.DueAmount = Invoice.TotalAmount - Invoice.PaidAmount;

                int invoiceId = m_Invoice.CreateInvoice(Invoice);

                foreach (var item in items)
                {
                    item.InvoiceId = invoiceId;
                    m_Invoice.CreateInvoiceItem(item);
                }

                // Record payment if a paid amount was entered (partial payment leaves the rest as due)
                if (Invoice.PaidAmount > 0)
                {
                    var payment = new BIL_Payment
                    {
                        InvoiceId = invoiceId,
                        Amount = Invoice.PaidAmount,
                        PaymentDate = DateTime.Now,
                        PaymentMethodLookupId = Invoice.PaymentMethodLookupId,
                        RecordedBy = CurrentUserName,
                        RecordedOn = DateTime.Now,
                        IsActive = true
                    };
                    m_Payment.CreatePayment(payment);
                }

                return RedirectToPage("/BIL/BILInvoiceDetail", new { id = invoiceId });
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(CurrentUserName, ex.ToString());
                ErrorMessage = "An error occurred while saving. Please try again.";
                try
                {
                    LoadLookups();
                    NextInvoiceNo = m_Invoice.PeekNextInvoiceNo();
                    BuildRowsFromPost();
                }
                catch { /* keep the original error message */ }
                return Page();
            }
        }

        /// <summary>AJAX handler: inserts a new patient from the popup and returns it so it can be selected on the invoice.</summary>
        public JsonResult OnPostCreatePatient(NewPatientInput input)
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
            Rows = new List<InvoiceRowVm>();
            int n = Math.Max(ItemTestIds.Count, Math.Max(ItemDescriptions.Count,
                    Math.Max(ItemQtys.Count, Math.Max(ItemPrices.Count, ItemDiscounts.Count))));

            for (int i = 0; i < n; i++)
            {
                Rows.Add(new InvoiceRowVm
                {
                    TestId = i < ItemTestIds.Count ? ItemTestIds[i] : 0,
                    Description = i < ItemDescriptions.Count ? ItemDescriptions[i] ?? string.Empty : string.Empty,
                    Qty = i < ItemQtys.Count && ItemQtys[i] > 0 ? ItemQtys[i] : 1,
                    Price = i < ItemPrices.Count ? ItemPrices[i] : 0m,
                    Discount = i < ItemDiscounts.Count ? ItemDiscounts[i] : 0m
                });
            }

            if (Rows.Count == 0) Rows.Add(new InvoiceRowVm());
        }
    }

    public class InvoiceRowVm
    {
        public int TestId { get; set; }          // > 0 linked test, -1 custom item, 0 not selected
        public string Description { get; set; } = string.Empty;
        public int Qty { get; set; } = 1;
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
    }

    public class NewPatientInput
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
