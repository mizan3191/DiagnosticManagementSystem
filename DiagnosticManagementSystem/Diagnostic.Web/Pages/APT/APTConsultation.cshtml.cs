using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.APT;
using Diagnostic.Domain.RPT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diagnostic.Web.Pages.APT
{
    public class MedicineItemInput
    {
        public string MedicineName { get; set; } = string.Empty;
        public string Dose { get; set; }
        public string Frequency { get; set; }
        public string Duration { get; set; }
        public string Instructions { get; set; }
        public int? IntervalDays { get; set; }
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

        /// <summary>True when this appointment already has a prescription (editing an existing one).</summary>
        public bool IsExisting { get; set; }

        /// <summary>Prescription rows already saved as JSON so the page can rebuild the medicine rows.</summary>
        public string ExistingItemsJson { get; set; } = "[]";

        private readonly IAPTAppointment m_Appointment = appointmentMangr;
        private readonly IAPTPrescription m_Prescription = prescriptionMangr;
        private readonly IDbLogger m_Log = logger;

        public IActionResult OnGet(int appointmentId)
        {
            try
            {
                AppointmentId = appointmentId;
                AppointmentDetail = m_Appointment.GetAppointmentDetail(appointmentId);
                if (AppointmentDetail == null)
                {
                    ErrorMessage = "Appointment not found.";
                    return Page();
                }

                // A doctor login may only consult patients booked under their own name
                if (IsDoctorLogin && AppointmentDetail.DoctorId != CurrentDoctorId)
                {
                    return RedirectToPage("/Security/AccessDenied", new { module = ModuleKey });
                }

                Prescription.AppointmentId = appointmentId;
                LoadExisting(appointmentId);
                return Page();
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
                if (AppointmentDetail == null)
                {
                    ErrorMessage = "Appointment not found.";
                    return Page();
                }

                if (IsDoctorLogin && AppointmentDetail.DoctorId != CurrentDoctorId)
                {
                    return RedirectToPage("/Security/AccessDenied", new { module = ModuleKey });
                }

                string userName = User.Identity?.Name ?? "system";
                APT_Prescription? existing = m_Prescription.GetPrescription_ByAppointmentId(AppointmentId);
                int prescriptionId;

                if (existing != null)
                {
                    // Edit in place: keep the same prescription row and replace its medicine lines
                    existing.ChiefComplaint = CleanRich(Prescription.ChiefComplaint);
                    existing.Temperature = Clean(Prescription.Temperature);
                    existing.BloodPressure = Clean(Prescription.BloodPressure);
                    existing.Pulse = Clean(Prescription.Pulse);
                    existing.Diagnosis = CleanRich(Prescription.Diagnosis);
                    existing.Advice = CleanRich(Prescription.Advice);
                    existing.FollowUpDate = Prescription.FollowUpDate;
                    existing.FollowUpNote = Clean(Prescription.FollowUpNote);
                    existing.RecordedBy = userName;
                    m_Prescription.UpdatePrescription(existing);
                    prescriptionId = existing.Id;

                    foreach (var old in m_Prescription.GetPrescriptionItems_ByPrescriptionId(prescriptionId))
                    {
                        m_Prescription.DeletePrescriptionItem(old.Id);
                    }
                }
                else
                {
                    Prescription.ChiefComplaint = CleanRich(Prescription.ChiefComplaint);
                    Prescription.Temperature = Clean(Prescription.Temperature);
                    Prescription.BloodPressure = Clean(Prescription.BloodPressure);
                    Prescription.Pulse = Clean(Prescription.Pulse);
                    Prescription.Diagnosis = CleanRich(Prescription.Diagnosis);
                    Prescription.Advice = CleanRich(Prescription.Advice);
                    Prescription.FollowUpNote = Clean(Prescription.FollowUpNote);
                    Prescription.RecordedBy = userName;
                    prescriptionId = m_Prescription.CreatePrescription(Prescription);
                }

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
                        IntervalDays = item.IntervalDays is > 1 ? item.IntervalDays : null,
                        RecordedBy = userName
                    };
                    m_Prescription.CreatePrescriptionItem(prescItem);
                }

                // Mark appointment as completed (AppointmentStatusLookup: 3 = Completed)
                m_Appointment.UpdateAppointmentStatus(AppointmentId, 3, userName);

                NewPrescriptionId = prescriptionId;
                SuccessMessage = existing != null
                    ? "Prescription updated successfully!"
                    : "Prescription saved successfully!";
                IsExisting = true;
                LoadExisting(AppointmentId);
                return Page();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        /// <summary>Prefills the form from an already-saved prescription of this appointment.</summary>
        private void LoadExisting(int appointmentId)
        {
            APT_Prescription? existing = m_Prescription.GetPrescription_ByAppointmentId(appointmentId);
            if (existing == null)
            {
                IsExisting = false;
                ExistingItemsJson = "[]";
                return;
            }

            IsExisting = true;
            Prescription.Id = existing.Id;
            Prescription.AppointmentId = existing.AppointmentId;
            Prescription.ChiefComplaint = existing.ChiefComplaint;
            Prescription.Temperature = existing.Temperature;
            Prescription.BloodPressure = existing.BloodPressure;
            Prescription.Pulse = existing.Pulse;
            Prescription.Diagnosis = existing.Diagnosis;
            Prescription.Advice = existing.Advice;
            Prescription.FollowUpDate = existing.FollowUpDate;
            Prescription.FollowUpNote = existing.FollowUpNote;
            NewPrescriptionId = existing.Id;

            IList<APT_PrescriptionItemDTO> items = m_Prescription.GetPrescriptionItems_ByPrescriptionId(existing.Id);
            MedicineItems = items.Select(x => new MedicineItemInput
            {
                MedicineName = x.MedicineName,
                Dose = x.Dose,
                Frequency = x.Frequency,
                Duration = x.Duration,
                Instructions = x.Instructions,
                IntervalDays = x.IntervalDays
            }).ToList();

            ExistingItemsJson = System.Text.Json.JsonSerializer.Serialize(
                MedicineItems.Select(x => new
                {
                    name = x.MedicineName ?? string.Empty,
                    dose = x.Dose ?? string.Empty,
                    freq = x.Frequency ?? string.Empty,
                    dur = x.Duration ?? string.Empty,
                    inst = x.Instructions ?? string.Empty,
                    interval = x.IntervalDays
                }));
        }

        private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private static string? CleanRich(string? value)
        {
            if (ReportNotes.IsBlank(value)) return null;
            string sanitized = ReportNotes.ToSafeDisplayHtml(value);
            return ReportNotes.IsBlank(sanitized) ? null : sanitized;
        }
    }
}
