using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.APT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diagnostic.Web.Pages.APT
{
    /// <summary>
    /// Appointment configuration: global fee / slot length / hours / discount & walk-in rules,
    /// per-doctor fee / slot length / hours / weekly off days and date-wise off days (leaves).
    /// </summary>
    [Authorize]
    public class APTSettingsModel(IAPTAppointment appointmentMangr, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Users;

        // ---- General settings (form: SaveGeneral) ----
        [BindProperty] public decimal AppointmentFee { get; set; }
        [BindProperty] public int SlotMinutes { get; set; }
        [BindProperty] public string StartTime { get; set; } = "09:00";
        [BindProperty] public string EndTime { get; set; } = "17:00";
        [BindProperty] public bool AllowDiscount { get; set; }
        [BindProperty] public decimal MaxDiscountPercent { get; set; }
        [BindProperty] public bool AllowWalkIn { get; set; }

        // ---- Per-doctor schedule (form: SaveDoctor) ----
        // SupportsGet: the "Select Doctor" dropdown navigates with ?DoctorId=x so the card stays open
        [BindProperty(SupportsGet = true)] public int DoctorId { get; set; }
        [BindProperty] public decimal? DoctorFee { get; set; }
        [BindProperty] public int? DoctorSlotMinutes { get; set; }
        [BindProperty] public string? DoctorStartTime { get; set; }
        [BindProperty] public string? DoctorEndTime { get; set; }
        [BindProperty] public List<int> WeeklyOffDays { get; set; } = new();

        // ---- Doctor off day (form: AddLeave) ----
        [BindProperty] public int LeaveDoctorId { get; set; }
        [BindProperty] public DateTime LeaveDate { get; set; }
        [BindProperty] public string? LeaveReason { get; set; }

        public APT_Settings Settings { get; set; } = new();
        public IList<APT_DoctorScheduleDTO> Doctors { get; set; } = new List<APT_DoctorScheduleDTO>();

        /// <summary>The doctor picked in the "Select Doctor" dropdown (null when none selected).</summary>
        public APT_DoctorScheduleDTO? SelectedDoctor { get; set; }

        [TempData] public string? SuccessMessage { get; set; }
        [TempData] public string? ErrorMessage { get; set; }

        private readonly IAPTAppointment m_Appointment = appointmentMangr;
        private readonly IDbLogger m_Log = logger;

        /// <summary>Checkbox order used on the screen: Saturday first (Bangladesh week).</summary>
        public static readonly (int Dow, string Name)[] WeekDays =
        {
            (6, "Saturday"), (0, "Sunday"), (1, "Monday"), (2, "Tuesday"), (3, "Wednesday"), (4, "Thursday"), (5, "Friday")
        };

        public void OnGet()
        {
            try
            {
                Load();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        public IActionResult OnPostSaveGeneral()
        {
            try
            {
                if (AppointmentFee < 0) return RedirectWithError("Appointment fee cannot be negative.");
                if (SlotMinutes < 5 || SlotMinutes > 240) return RedirectWithError("Slot length must be between 5 and 240 minutes.");
                if (!TimeSpan.TryParse(StartTime, out TimeSpan start) || !TimeSpan.TryParse(EndTime, out TimeSpan end))
                    return RedirectWithError("Please enter valid start and end times.");
                if (start >= end) return RedirectWithError("End time must be after the start time.");
                if (MaxDiscountPercent < 0 || MaxDiscountPercent > 100) return RedirectWithError("Maximum discount percent must be between 0 and 100 (0 = no limit).");

                m_Appointment.SaveSettings(new APT_Settings
                {
                    AppointmentFee = AppointmentFee,
                    SlotMinutes = SlotMinutes,
                    StartTime = start,
                    EndTime = end,
                    AllowDiscount = AllowDiscount,
                    MaxDiscountPercent = MaxDiscountPercent,
                    AllowWalkIn = AllowWalkIn
                }, User.Identity?.Name ?? "system");

                SuccessMessage = "Appointment settings saved.";
                return RedirectToPage(new { DoctorId = DoctorId > 0 ? (int?)DoctorId : null });
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                return RedirectWithError("Could not save the settings. Please try again.");
            }
        }

        public IActionResult OnPostSaveDoctor()
        {
            try
            {
                if (DoctorId <= 0) return RedirectWithError("Doctor not found.");
                if (!DoctorFee.HasValue || DoctorFee.Value < 0) return RedirectWithError("Doctor fee cannot be negative.");
                if (!DoctorSlotMinutes.HasValue || DoctorSlotMinutes.Value < 5 || DoctorSlotMinutes.Value > 240)
                    return RedirectWithError("Slot length must be between 5 and 240 minutes.");
                if (!TimeSpan.TryParse(DoctorStartTime, out TimeSpan start) || !TimeSpan.TryParse(DoctorEndTime, out TimeSpan end))
                    return RedirectWithError("Please enter valid start and end times.");
                if (start >= end) return RedirectWithError("End time must be after the start time.");

                string offDays = BuildOffDaysString(WeeklyOffDays);
                m_Appointment.SaveDoctorSchedule(DoctorId, DoctorFee.Value, DoctorSlotMinutes.Value, start, end, offDays, User.Identity?.Name ?? "system");

                SuccessMessage = "Doctor schedule saved.";
                return RedirectToPage(new { DoctorId });
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                return RedirectWithError("Could not save the doctor schedule. Please try again.");
            }
        }

        public IActionResult OnPostAddLeave()
        {
            try
            {
                if (LeaveDoctorId <= 0) return RedirectWithError("Please select a doctor.");
                if (LeaveDate == default) return RedirectWithError("Please select the off day date.");
                if (LeaveDate.Date < DateTime.Today) return RedirectWithError("The off day date cannot be in the past.");

                string user = User.Identity?.Name ?? "system";

                // If the user also edited the schedule form before clicking "Add", validate and save those
                // schedule values too so nothing typed on screen gets lost on reload.
                bool scheduleSent = DoctorFee.HasValue
                    || DoctorSlotMinutes.HasValue
                    || !string.IsNullOrWhiteSpace(DoctorStartTime)
                    || !string.IsNullOrWhiteSpace(DoctorEndTime);

                bool savedScheduleToo = false;
                if (scheduleSent)
                {
                    if (!DoctorFee.HasValue || DoctorFee.Value < 0)
                        return RedirectWithError("Doctor fee cannot be negative. Schedule and off day were not saved.");
                    if (!DoctorSlotMinutes.HasValue || DoctorSlotMinutes.Value < 5 || DoctorSlotMinutes.Value > 240)
                        return RedirectWithError("Slot length must be between 5 and 240 minutes. Schedule and off day were not saved.");
                    if (!TimeSpan.TryParse(DoctorStartTime, out TimeSpan start) || !TimeSpan.TryParse(DoctorEndTime, out TimeSpan end))
                        return RedirectWithError("Please enter valid start and end times. Schedule and off day were not saved.");
                    if (start >= end)
                        return RedirectWithError("End time must be after the start time. Schedule and off day were not saved.");

                    string offDays = BuildOffDaysString(WeeklyOffDays);
                    m_Appointment.SaveDoctorSchedule(LeaveDoctorId, DoctorFee.Value, DoctorSlotMinutes.Value, start, end, offDays, user);
                    savedScheduleToo = true;
                }

                m_Appointment.AddDoctorLeave(LeaveDoctorId, LeaveDate, string.IsNullOrWhiteSpace(LeaveReason) ? null : LeaveReason.Trim(), user);
                DoctorId = LeaveDoctorId;
                SuccessMessage = savedScheduleToo
                    ? $"Schedule and off day ({LeaveDate:dd MMM yyyy}) saved."
                    : $"Off day saved for {LeaveDate:dd MMM yyyy}.";
                return RedirectToPage(new { DoctorId });
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                return RedirectWithError("Could not save the off day. Please try again.");
            }
        }

        public IActionResult OnPostDeleteLeave(int leaveId)
        {
            try
            {
                m_Appointment.RemoveDoctorLeave(leaveId);
                SuccessMessage = "Off day removed.";
                return RedirectToPage(new { DoctorId = DoctorId > 0 ? (int?)DoctorId : null });
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                return RedirectWithError("Could not remove the off day. Please try again.");
            }
        }

        private static string BuildOffDaysString(List<int>? days) =>
            string.Join(",", (days ?? new List<int>()).Where(d => d >= 0 && d <= 6).Distinct().OrderBy(d => d));

        private IActionResult RedirectWithError(string message)
        {
            ErrorMessage = message;
            return RedirectToPage(new { DoctorId = DoctorId > 0 ? (int?)DoctorId : (LeaveDoctorId > 0 ? (int?)LeaveDoctorId : null) });
        }

        private void Load()
        {
            Settings = m_Appointment.GetSettings();
            Doctors = m_Appointment.GetDoctorSchedules();
            SelectedDoctor = DoctorId > 0 ? Doctors.FirstOrDefault(d => d.DoctorId == DoctorId) : null;

            AppointmentFee = Settings.AppointmentFee;
            SlotMinutes = Settings.SlotMinutes;
            StartTime = Settings.StartTime.ToString(@"hh\:mm");
            EndTime = Settings.EndTime.ToString(@"hh\:mm");
            AllowDiscount = Settings.AllowDiscount;
            MaxDiscountPercent = Settings.MaxDiscountPercent;
            AllowWalkIn = Settings.AllowWalkIn;

            if (LeaveDate == default) LeaveDate = DateTime.Today.AddDays(1);
        }
    }
}
