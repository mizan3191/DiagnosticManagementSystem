using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.LAB;
using Diagnostic.Domain.PT;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.LAB
{
    [Authorize]
    public class LABTestOrderNewModel(
        ILABTest testMangr,
        ILABTestOrder orderMangr,
        IPTPatient patientMangr,
        IDbLogger logger) : SecurityPage
    {
        [BindProperty]
        public LAB_TestOrder Order { get; set; } = new();

        [BindProperty]
        public List<int> SelectedTestIds { get; set; } = new();

        public IList<PT_PatientListDTO> PatientList { get; set; } = new List<PT_PatientListDTO>();
        public IList<LAB_TestCategory> Categories { get; set; } = new List<LAB_TestCategory>();
        public IList<LAB_TestListDTO> Tests { get; set; } = new List<LAB_TestListDTO>();
        public string ErrorMessage { get; set; } = string.Empty;

        private readonly ILABTest m_Test = testMangr;
        private readonly ILABTestOrder m_Order = orderMangr;
        private readonly IPTPatient m_Patient = patientMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet(int? patientId, int? appointmentId)
        {
            try
            {
                LoadDropdowns();
                Order.OrderDate = DateTime.Today;
                if (patientId.HasValue) Order.PatientId = patientId.Value;
                if (appointmentId.HasValue) Order.AppointmentId = appointmentId.Value;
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
                if (SelectedTestIds.Count == 0)
                {
                    LoadDropdowns();
                    ErrorMessage = "Please select at least one test.";
                    return Page();
                }

                Order.StatusLookupId = 1; // Pending
                Order.RecordedBy = User.Identity?.Name ?? "system";
                int orderId = m_Order.CreateTestOrder(Order);

                // Add order items
                foreach (int testId in SelectedTestIds)
                {
                    var item = new LAB_TestOrderItem
                    {
                        OrderId = orderId,
                        TestId = testId,
                        StatusLookupId = 1, // Pending
                        RecordedBy = User.Identity?.Name ?? "system"
                    };
                    m_Order.AddTestOrderItem(item);
                }

                return RedirectToPage("/LAB/LABTestOrderDetail", new { id = orderId });
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        private void LoadDropdowns()
        {
            PatientList = m_Patient.GetAllPatients();
            Categories = m_Test.GetAllTestCategories();
            Tests = m_Test.GetAllTests();
        }
    }
}
