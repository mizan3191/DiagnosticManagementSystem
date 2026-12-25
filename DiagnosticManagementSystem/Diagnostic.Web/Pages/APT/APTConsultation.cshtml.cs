using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.APT;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.APT
{
    public class MedicineItemInput
    {
        public string MedicineName { get; set; } = string.Empty;
        public string Dose { get; set; }
        public string Frequency { get; set; }
        public string Duration { get; set; }
        public string Instructions { get; set; }
    }

    [Authorize]
    public class APTConsultationModel(
        IAPTAppointment appointmentMangr,
        IAPTPrescription prescriptionMangr,
        IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Appointments;
        [BindProperty]
        public APT_Prescription Prescription { get; set; } = new();

        [BindProperty]
        public List<MedicineItemInput> MedicineItems { get; set; } = new();

        public int AppointmentId { get; set; }
        public APT_AppointmentDetailDTO? AppointmentDetail { get; set; }
        public string SuccessMessage { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;
        public int NewPrescriptionId { get; set; }

        private readonly IAPTAppointment m_Appointment = appointmentMangr;
        private readonly IAPTPrescription m_Prescription = prescriptionMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet(int appointmentId)
        {
            try
            {
                AppointmentId = appointmentId;
                AppointmentDetail = m_Appointment.GetAppointmentDetail(appointmentId);
                Prescription.AppointmentId = appointmentId;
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
                AppointmentId = Prescription.AppointmentId;
                AppointmentDetail = m_Appointment.GetAppointmentDetail(AppointmentId);

                Prescription.RecordedBy = User.Identity?.Name ?? "system";
                int prescriptionId = m_Prescription.CreatePrescription(Prescription);

                // Save medicine items
                foreach (var item in MedicineItems.Where(m => !string.IsNullOrWhiteSpace(m.MedicineName)))
                {
                    var prescItem = new APT_PrescriptionItem
                    {
                        PrescriptionId = prescriptionId,
                        MedicineName = item.MedicineName,
                        Dose = item.Dose,
                        Frequency = item.Frequency,
                        Duration = item.Duration,
                        Instructions = item.Instructions,
                        RecordedBy = User.Identity?.Name ?? "system"
                    };
                    m_Prescription.CreatePrescriptionItem(prescItem);
                }

                // Mark appointment as completed (AppointmentStatusLookup: 3 = Completed)
                m_Appointment.UpdateAppointmentStatus(AppointmentId, 3, User.Identity?.Name ?? "system");

                NewPrescriptionId = prescriptionId;
                SuccessMessage = "Prescription saved successfully!";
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
