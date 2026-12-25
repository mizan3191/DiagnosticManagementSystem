namespace Diagnostic.Domain.APT
{
    public class APT_Appointment
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public TimeSpan AppointmentTime { get; set; }
        public int StatusLookupId { get; set; }
        public string Notes { get; set; }

        /// <summary>True = booked without a slot (walk-in). Walk-ins never block a slot and are exempt from the slot uniqueness rule.</summary>
        public bool IsWalkIn { get; set; }

        /// <summary>Appointment fee fixed at booking time (doctor fee / global appointment fee).</summary>
        public decimal Fee { get; set; }

        /// <summary>Discount percentage when the discount was given as a percentage (null for a flat amount).</summary>
        public decimal? DiscountPercent { get; set; }

        public decimal DiscountAmount { get; set; }
        public string? DiscountReason { get; set; }

        /// <summary>Fee - DiscountAmount. Zero means the appointment is free.</summary>
        public decimal PayableAmount { get; set; }

        public bool IsActive { get; set; } = true;
        public string RecordedBy { get; set; } = string.Empty;
        public DateTime RecordedOn { get; set; } = DateTime.Now;
    }

    public class APT_AppointmentListDTO
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public string PatientCode { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public DateTime AppointmentDate { get; set; }
        public string AppointmentTime { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public bool IsWalkIn { get; set; }
        public decimal Fee { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal PayableAmount { get; set; }
        public DateTime RecordedOn { get; set; }
        /// <summary>Latest active prescription Id for this appointment, or null if none exists yet.</summary>
        public int? PrescriptionId { get; set; }
    }

    public class APT_AppointmentDetailDTO
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public string PatientCode { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public string PatientPhone { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public string DoctorSpecialization { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string AppointmentTime { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public int StatusLookupId { get; set; }
        public string Notes { get; set; }
        public bool IsWalkIn { get; set; }
        public decimal Fee { get; set; }
        public decimal? DiscountPercent { get; set; }
        public decimal DiscountAmount { get; set; }
        public string? DiscountReason { get; set; }
        public decimal PayableAmount { get; set; }
    }
}
