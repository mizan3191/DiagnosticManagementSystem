namespace Diagnostic.Domain.APT
{
    /// <summary>Global appointment booking settings (single row, Id = 1).</summary>
    public class APT_Settings
    {
        public int Id { get; set; } = 1;
        public decimal AppointmentFee { get; set; } = 500;
        public int SlotMinutes { get; set; } = 15;
        public TimeSpan StartTime { get; set; } = new(9, 0, 0);
        public TimeSpan EndTime { get; set; } = new(17, 0, 0);
        public bool AllowDiscount { get; set; } = true;
        /// <summary>Maximum discount percent allowed (0 = no limit, 100% = free is allowed).</summary>
        public decimal MaxDiscountPercent { get; set; }
        public bool AllowWalkIn { get; set; } = true;
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }

    /// <summary>Per-doctor booking schedule (one row per doctor). Null fields fall back to APT_Settings / Doctors.ConsultationFee.</summary>
    public class APT_DoctorSchedule
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public decimal? Fee { get; set; }
        public int? SlotMinutes { get; set; }
        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }
        /// <summary>Comma separated DayOfWeek numbers (0 = Sunday ... 6 = Saturday) the doctor does not sit.</summary>
        public string WeeklyOffDays { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public string? RecordedBy { get; set; }
        public DateTime RecordedOn { get; set; } = DateTime.Now;
    }

    /// <summary>A single date the doctor is unavailable (leave / off day).</summary>
    public class APT_DoctorLeave
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public DateTime LeaveDate { get; set; }
        public string? Reason { get; set; }
        public bool IsActive { get; set; } = true;
        public string? RecordedBy { get; set; }
        public DateTime RecordedOn { get; set; } = DateTime.Now;
    }

    /// <summary>One doctor row on the Appointment Settings screen (effective values already resolved).</summary>
    public class APT_DoctorScheduleDTO
    {
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public string? Specialization { get; set; }
        public bool DoctorIsActive { get; set; }
        public decimal Fee { get; set; }
        public int SlotMinutes { get; set; }
        public string StartTime { get; set; } = "09:00";
        public string EndTime { get; set; } = "17:00";
        public string WeeklyOffDays { get; set; } = string.Empty;
        public bool HasCustomSchedule { get; set; }
        public IList<APT_DoctorLeaveDTO> Leaves { get; set; } = new List<APT_DoctorLeaveDTO>();
    }

    public class APT_DoctorLeaveDTO
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public DateTime LeaveDate { get; set; }
        public string? Reason { get; set; }
    }

    public class APT_SlotDTO
    {
        /// <summary>24h slot start, e.g. "09:15".</summary>
        public string Time { get; set; } = string.Empty;
        /// <summary>Display label, e.g. "09:15 AM".</summary>
        public string Label { get; set; } = string.Empty;
        /// <summary>available | booked | past</summary>
        public string Status { get; set; } = "available";
    }

    /// <summary>Everything the booking page needs for one doctor on one date.</summary>
    public class APT_DaySlotsDTO
    {
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public bool IsOffDay { get; set; }
        public string OffReason { get; set; } = string.Empty;
        public decimal Fee { get; set; }
        public int SlotMinutes { get; set; }
        public string StartTime { get; set; } = string.Empty;
        public string EndTime { get; set; } = string.Empty;
        public bool AllowDiscount { get; set; }
        public decimal MaxDiscountPercent { get; set; }
        public bool AllowWalkIn { get; set; }
        public IList<APT_SlotDTO> Slots { get; set; } = new List<APT_SlotDTO>();
    }
}
