using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.PT;
using Diagnostic.Domain.APT;
using Diagnostic.Domain.LAB;
using Diagnostic.Domain.BIL;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.PT
{
    [Authorize]
    public class PTPatientProfileModel(
        IPTPatient patientMangr,
        IAPTAppointment appointmentMangr,
        ILABTestOrder testOrderMangr,
        IBILInvoice invoiceMangr,
        IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Patients;
        public PT_PatientDetailDTO? Detail { get; set; }
        public IList<APT_AppointmentListDTO> Appointments { get; set; } = new List<APT_AppointmentListDTO>();
        public IList<LAB_TestOrderListDTO> TestOrders { get; set; } = new List<LAB_TestOrderListDTO>();
        public IList<BIL_InvoiceListDTO> Invoices { get; set; } = new List<BIL_InvoiceListDTO>();

        private readonly IPTPatient m_Patient = patientMangr;
        private readonly IAPTAppointment m_Appointment = appointmentMangr;
        private readonly ILABTestOrder m_TestOrder = testOrderMangr;
        private readonly IBILInvoice m_Invoice = invoiceMangr;
        private readonly IDbLogger m_Log = logger;

        public IActionResult OnGet(int? id, int? patientId)
        {
            // Accept both /PT/PTPatientProfile/{id} and the legacy ?patientId={id} form
            int? resolvedId = id ?? patientId;
            if (resolvedId == null)
                return RedirectToPage(Navigator.PTPatientList);

            try
            {
                int pid = resolvedId.Value;
                Detail = m_Patient.GetPatientDetail(pid);
                Appointments = m_Appointment.GetAppointments_ByPatientId(pid);
                TestOrders = m_TestOrder.GetTestOrders_ByPatientId(pid);
                Invoices = m_Invoice.GetInvoices_ByPatientId(pid);
                return Page();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }
    }
}
