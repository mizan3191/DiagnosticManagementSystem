using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.APT;
using Diagnostic.Domain.PT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace Diagnostic.Web.Pages.APT
{
    [Authorize]
    public class APTAppointmentNewModel(
        IAPTAppointment appointmentMangr,
        IPTPatient patientMangr,
        IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Appointments;

        [BindProperty] public int PatientId { get; set; }
        [BindProperty] public int DoctorId { get; set; }
        [BindProperty] public DateTime AppointmentDate { get; set; }
        /// <summary>Selected slot start in "HH:mm" format; empty for a walk-in (no slot) booking.</summary>
        [BindProperty] public string? SlotTime { get; set; }
        [BindProperty] public bool IsWalkIn { get; set; }
        [BindProperty] public string? Notes { get; set; }
        /// <summary>none | amount | percent</summary>
        [BindProperty] public string? DiscountType { get; set; } = "none";
        [BindProperty] public decimal DiscountAmount { get; set; }
        [BindProperty] public decimal? DiscountPercent { get; set; }
        [BindProperty] public string? DiscountReason { get; set; }

        public IList<PT_PatientListDTO> PatientList { get; set; } = new List<PT_PatientListDTO>();
        public IList<DoctorListDTO> DoctorList { get; set; } = new List<DoctorListDTO>();
        public APT_Settings Settings { get; set; } = new();
        public string SuccessMessage { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;

        private readonly IAPTAppointment m_Appointment = appointmentMangr;
        private readonly IPTPatient m_Patient = patientMangr;
        private readonly IDbLogger m_Log = logger;

        public IActionResult OnGet(int? patientId, int? doctorId)
        {
            if (IsDoctorLogin)
                return RedirectToPage("/Security/AccessDenied", new { module = ModuleKey });

            try
            {
                LoadDropdowns();
                Settings = m_Appointment.GetSettings();
                AppointmentDate = DateTime.Today;
                if (patientId.HasValue) PatientId = patientId.Value;
                DoctorId = doctorId ?? 0;
                return Page();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        /// <summary>AJAX: dynamic slot grid for a doctor on a date (see GetDaySlots).</summary>
        public IActionResult OnGetSlots(int doctorId, string? date)
        {
            if (IsDoctorLogin)
                return new JsonResult(new { ok = false, message = "Access denied." });

            try
            {
                if (doctorId <= 0) return new JsonResult(new { ok = false, message = "Please select a doctor." });
                if (!DateTime.TryParseExact(date ?? string.Empty, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime day))
                    return new JsonResult(new { ok = false, message = "Please select a valid date." });

                APT_DaySlotsDTO info = m_Appointment.GetDaySlots(doctorId, day);
                return new JsonResult(new
                {
                    ok = true,
                    doctorName = info.DoctorName,
                    date = info.Date.ToString("yyyy-MM-dd"),
                    isOffDay = info.IsOffDay,
                    offReason = info.OffReason,
                    fee = info.Fee,
                    slotMinutes = info.SlotMinutes,
                    startTime = info.StartTime,
                    endTime = info.EndTime,
                    allowDiscount = info.AllowDiscount,
                    maxDiscountPercent = info.MaxDiscountPercent,
                    allowWalkIn = info.AllowWalkIn,
                    slots = info.Slots.Select(s => new { time = s.Time, label = s.Label, status = s.Status })
                });
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                return new JsonResult(new { ok = false, message = "Could not load slots. Please try again." });
            }
        }

        public IActionResult OnPost()
        {
            if (IsDoctorLogin)
                return RedirectToPage("/Security/AccessDenied", new { module = ModuleKey });

            try
            {
                LoadDropdowns();
                Settings = m_Appointment.GetSettings();

                if (PatientId <= 0) return Fail("Please select a patient.");
                if (DoctorId <= 0) return Fail("Please select a doctor.");
                if (AppointmentDate == default) return Fail("Please select the appointment date.");

                DateTime day = AppointmentDate.Date;
                bool walkIn = IsWalkIn;
                TimeSpan? slot = null;

                if (walkIn)
                {
                    // No fixed slot: record the booking time, the slot stays free for other patients
                    DateTime now = DateTime.Now;
                    if (day.Date == now.Date)
                    {
                        slot = new TimeSpan(now.Hour, now.Minute, 0);
                    }
                    else
                    {
                        // Future-dated walk-in: use the doctor's opening time (no slot is reserved anyway)
                        APT_DaySlotsDTO dayInfo = m_Appointment.GetDaySlots(DoctorId, day);
                        if (!TimeSpan.TryParseExact(dayInfo.StartTime, @"hh\:mm", CultureInfo.InvariantCulture, out TimeSpan openTime))
                            openTime = new TimeSpan(9, 0, 0);
                        slot = openTime;
                    }
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(SlotTime))
                        return Fail("Please select an available time slot, or choose \"Without slot\".");
                    if (!TimeSpan.TryParseExact(SlotTime.Trim(), @"hh\:mm", CultureInfo.InvariantCulture, out TimeSpan parsed))
                        return Fail("The selected slot is not valid. Please pick a slot from the list.");
                    slot = parsed;
                }

                // Off day / schedule / past / already-booked checks (server side)
                string? bookingError = m_Appointment.ValidateBooking(DoctorId, day, slot, walkIn);
                if (bookingError != null) return Fail(bookingError);

                // Fee is always taken from the doctor's schedule / settings (never from the browser)
                decimal fee = m_Appointment.GetEffectiveFee(DoctorId);

                // Discount: amount or percent, clamped to the fee; 100% = free
                decimal discount = 0m;
                decimal? percent = null;
                string type = (DiscountType ?? "none").Trim().ToLowerInvariant();

                if (type == "percent" && DiscountPercent.HasValue && DiscountPercent.Value > 0)
                {
                    percent = Math.Min(DiscountPercent.Value, 100m);
                    discount = Math.Round(fee * percent.Value / 100m, 2, MidpointRounding.AwayFromZero);
                }
                else if (type == "amount" && DiscountAmount > 0)
                {
                    discount = DiscountAmount;
                }

                if (discount < 0) discount = 0;
                if (discount > fee) discount = fee;

                if (discount > 0)
                {
                    if (!Settings.AllowDiscount)
                        return Fail("Discount is turned off in Appointment Settings.");

                    if (Settings.MaxDiscountPercent > 0)
                    {
                        decimal effectivePercent = percent ?? (fee > 0 ? discount / fee * 100m : 0m);
                        if (effectivePercent > Settings.MaxDiscountPercent)
                            return Fail($"Maximum discount allowed is {Settings.MaxDiscountPercent:0.##}%.");
                    }
                }

                decimal payable = fee - discount;
                if (payable < 0) payable = 0;

                var entity = new APT_Appointment
                {
                    PatientId = PatientId,
                    DoctorId = DoctorId,
                    AppointmentDate = day,
                    AppointmentTime = slot!.Value,
                    StatusLookupId = 1, // Pending
                    Notes = (Notes ?? string.Empty).Trim(),
                    IsWalkIn = walkIn,
                    Fee = fee,
                    DiscountPercent = percent,
                    DiscountAmount = discount,
                    DiscountReason = discount > 0 ? (DiscountReason ?? string.Empty).Trim() : null,
                    PayableAmount = payable,
                    IsActive = true,
                    RecordedBy = User.Identity?.Name ?? "system",
                    RecordedOn = DateTime.Now
                };

                try
                {
                    int newId = m_Appointment.CreateAppointment(entity);
                    return RedirectToPage("/APT/APTAppointmentDetail", new { id = newId, booked = 1 });
                }
                catch (DbUpdateException)
                {
                    // Unique index UX_APT_Appointments_Slot: someone booked the same slot a moment ago
                    return Fail("This slot was just booked by someone else. Please choose another slot.");
                }
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                ErrorMessage = "An error occurred while booking the appointment. Please try again.";
                return Page();
            }
        }

        private IActionResult Fail(string message)
        {
            ErrorMessage = message;
            return Page();
        }

        private void LoadDropdowns()
        {
            PatientList = m_Patient.GetAllPatients();
            DoctorList = m_Patient.GetAllDoctors();
        }
    }
}
