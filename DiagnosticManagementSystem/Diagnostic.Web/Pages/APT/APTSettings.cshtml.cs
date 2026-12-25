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
        [BindProperty] public decimal DoctorFee { get; set; }
        [BindProperty] public int DoctorSlotMinutes { get; set; }
        [BindProperty] public string DoctorStartTime { get; set; } = "09:00";
        [BindProperty] public string DoctorEndTime { get; set; } = "17:00";
        [BindProperty] public List<int> WeeklyOffDays { get; set; } = new();

        // ---- Doctor off day (form: AddLeave) ----
        [BindProperty] public int LeaveDoctorId { get; set; }
        [BindProperty] public DateTime LeaveDate { get; set; }
        [BindProperty] public string? LeaveReason { get; set; }

        public APT_Settings Settings { get; set; } = new();
        public IList<APT_DoctorScheduleDTO> Doctors { get; set; } = new List<APT_DoctorScheduleDTO>();

        /// <summary>The doctor picked in the "Select Doctor" dropdown (null when none selected).</summary>
        public APT_DoctorScheduleDTO? SelectedDoctor { get; set; }

        public string SuccessMessage { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;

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
                if (AppointmentFee < 0) return Fail("Appointment fee cannot be negative.");
                if (SlotMinutes < 5 || SlotMinutes > 240) return Fail("Slot length must be between 5 and 240 minutes.");
                if (!TimeSpan.TryParse(StartTime, out TimeSpan start) || !TimeSpan.TryParse(EndTime, out TimeSpan end))
                    return Fail("Please enter valid start and end times.");
                if (start >= end) return Fail("End time must be after the start time.");
                if (MaxDiscountPercent < 0 || MaxDiscountPercent > 100) return Fail("Maximum discount percent must be between 0 and 100 (0 = no limit).");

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
                Load();
                return Page();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                ErrorMessage = "Could not save the settings. Please try again.";
                Load();
                return Page();
            }
        }

        public IActionResult OnPostSaveDoctor()
        {
            try
            {
                if (DoctorId <= 0) return Fail("Doctor not found.");
                if (DoctorFee < 0) return Fail("Doctor fee cannot be negative.");
                if (DoctorSlotMinutes < 5 || DoctorSlotMinutes > 240) return Fail("Slot length must be between 5 and 240 minutes.");
                if (!TimeSpan.TryParse(DoctorStartTime, out TimeSpan start) || !TimeSpan.TryParse(DoctorEndTime, out TimeSpan end))
                    return Fail("Please enter valid start and end times.");
                if (start >= end) return Fail("End time must be after the start time.");

                string offDays = string.Join(",", (WeeklyOffDays ?? new List<int>())
                    .Where(d => d >= 0 && d <= 6).Distinct().OrderBy(d => d));

                m_Appointment.SaveDoctorSchedule(DoctorId, DoctorFee, DoctorSlotMinutes, start, end, offDays, User.Identity?.Name ?? "system");
                SuccessMessage = "Doctor schedule saved.";
                Load();
                return Page();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                ErrorMessage = "Could not save the doctor schedule. Please try again.";
                Load();
                return Page();
            }
        }

        public IActionResult OnPostAddLeave()
        {
            try
            {
                if (LeaveDoctorId <= 0) return Fail("Please select a doctor.");
                if (LeaveDate == default) return Fail("Please select the off day date.");
                if (LeaveDate.Date < DateTime.Today) return Fail("The off day date cannot be in the past.");

                m_Appointment.AddDoctorLeave(LeaveDoctorId, LeaveDate, string.IsNullOrWhiteSpace(LeaveReason) ? null : LeaveReason.Trim(),
                    User.Identity?.Name ?? "system");
                DoctorId = LeaveDoctorId; // keep the selected doctor open
                SuccessMessage = $"Off day saved for {LeaveDate:dd MMM yyyy}.";
                Load();
                return Page();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                ErrorMessage = "Could not save the off day. Please try again.";
                Load();
                return Page();
            }
        }

        public IActionResult OnPostDeleteLeave(int leaveId)
        {
            try
            {
                m_Appointment.RemoveDoctorLeave(leaveId);
                SuccessMessage = "Off day removed.";
                Load();
                return Page();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                ErrorMessage = "Could not remove the off day. Please try again.";
                Load();
                return Page();
            }
        }

        private IActionResult Fail(string message)
        {
            ErrorMessage = message;
            Load();
            return Page();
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
