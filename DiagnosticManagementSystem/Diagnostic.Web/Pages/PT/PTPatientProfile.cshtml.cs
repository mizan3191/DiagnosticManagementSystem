using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.PT;
using Diagnostic.Domain.APT;
using Diagnostic.Domain.LAB;
using Diagnostic.Domain.BIL;
using Diagnostic.Domain.RPT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diagnostic.Web.Pages.PT
{
    [Authorize]
    public class PTPatientProfileModel(
        IPTPatient patientMangr,
        IAPTAppointment appointmentMangr,
        IAPTPrescription prescriptionMangr,
        IRPTReport reportMangr,
        ILABTestOrder testOrderMangr,
        IBILInvoice invoiceMangr,
        IDbLogger logger) : SecurityPage
    {
        // A doctor login needs the patient's full history to treat them, so the Patients module
        // permission is not required for doctor-linked accounts on this read page.
        protected override string ModuleKey => IsDoctorLogin ? string.Empty : SecurityModules.Patients;

        public PT_PatientDetailDTO? Detail { get; set; }
        public IList<APT_AppointmentListDTO> Appointments { get; set; } = new List<APT_AppointmentListDTO>();
        public IList<APT_PrescriptionListDTO> Prescriptions { get; set; } = new List<APT_PrescriptionListDTO>();
        public IList<RPT_ReportListDTO> Reports { get; set; } = new List<RPT_ReportListDTO>();
        public IList<LAB_TestOrderListDTO> TestOrders { get; set; } = new List<LAB_TestOrderListDTO>();
        public IList<BIL_InvoiceListDTO> Invoices { get; set; } = new List<BIL_InvoiceListDTO>();

        /// <summary>Latest follow-up date written on any prescription (the "when to come again" date).</summary>
        public DateTime? NextVisitDate { get; set; }

        /// <summary>Doctor who gave the latest follow-up date.</summary>
        public string NextVisitDoctor { get; set; } = string.Empty;

        /// <summary>Doctors.Id of the signed-in doctor login (null for other logins) — used by the view.</summary>
        public int? DoctorLoginId => CurrentDoctorId;

        /// <summary>True when the signed-in account is a doctor login.</summary>
        public bool DoctorMode => IsDoctorLogin;

        private readonly IPTPatient m_Patient = patientMangr;
        private readonly IAPTAppointment m_Appointment = appointmentMangr;
        private readonly IAPTPrescription m_Prescription = prescriptionMangr;
        private readonly IRPTReport m_Report = reportMangr;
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
                Appointments = m_Appointment.GetAppointments_ByPatientId(pid);

                // Doctors may only view patients who have an appointment booked under their own name
                if (IsDoctorLogin)
                {
                    if (!Appointments.Any(a => a.DoctorId == CurrentDoctorId!.Value))
                        return RedirectToPage("/Security/AccessDenied", new { module = SecurityModules.Appointments });

                    Appointments = Appointments.Where(a => a.DoctorId == CurrentDoctorId!.Value).ToList();
                }

                Detail = m_Patient.GetPatientDetail(pid);
                Prescriptions = m_Prescription.GetPrescriptions_ByPatientId(pid);
                Reports = m_Report.GetReports_ByPatientId(pid);
                TestOrders = m_TestOrder.GetTestOrders_ByPatientId(pid);
                Invoices = IsDoctorLogin ? new List<BIL_InvoiceListDTO>() : m_Invoice.GetInvoices_ByPatientId(pid);

                // Next visit: the follow-up date written on the most recent prescription
                // (falls back to the nearest upcoming follow-up, then the latest one on record)
                var latestWithFollowUp = Prescriptions
                    .Where(p => p.FollowUpDate.HasValue)
                    .OrderByDescending(p => p.AppointmentDate)
                    .ThenByDescending(p => p.Id)
                    .FirstOrDefault();
                if (latestWithFollowUp != null)
                {
                    NextVisitDate = latestWithFollowUp.FollowUpDate;
                    NextVisitDoctor = latestWithFollowUp.DoctorName;
                }
                else
                {
                    DateTime today = DateTime.Today;
                    var upcoming = Prescriptions
                        .Where(p => p.FollowUpDate.HasValue && p.FollowUpDate.Value.Date >= today)
                        .OrderBy(p => p.FollowUpDate!.Value)
                        .FirstOrDefault();
                    if (upcoming != null)
                    {
                        NextVisitDate = upcoming.FollowUpDate;
                        NextVisitDoctor = upcoming.DoctorName;
                    }
                }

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
