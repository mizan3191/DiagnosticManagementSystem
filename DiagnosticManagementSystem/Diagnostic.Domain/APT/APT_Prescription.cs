namespace Diagnostic.Domain.APT
{
    public class APT_Prescription
    {
        public int Id { get; set; }
        public int AppointmentId { get; set; }
        public string ChiefComplaint { get; set; }
        public string? Temperature { get; set; }
        public string? BloodPressure { get; set; }
        public string? Pulse { get; set; }
        public string Diagnosis { get; set; }
        public string Advice { get; set; }
        public DateTime? FollowUpDate { get; set; }
        public string? FollowUpNote { get; set; }
        public bool IsActive { get; set; } = true;
        public string RecordedBy { get; set; } = string.Empty;
        public DateTime RecordedOn { get; set; } = DateTime.Now;
    }

    public class APT_PrescriptionItem
    {
        public int Id { get; set; }
        public int PrescriptionId { get; set; }
        public string MedicineName { get; set; } = string.Empty;
        public string Dose { get; set; }
        public string Frequency { get; set; }
        public string Duration { get; set; }
        public string Instructions { get; set; }
        /// <summary>Repeat interval in days (null or 1 = daily; e.g. 3 = every 3 days, 7 = every 7 days).</summary>
        public int? IntervalDays { get; set; }
        public bool IsActive { get; set; } = true;
        public string RecordedBy { get; set; } = string.Empty;
        public DateTime RecordedOn { get; set; } = DateTime.Now;
    }

    public class APT_PrescriptionDetailDTO
    {
        public int Id { get; set; }
        public int AppointmentId { get; set; }
        public int DoctorId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string PatientCode { get; set; } = string.Empty;
        public int PatientAge { get; set; }
        public string Gender { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public string DoctorSpecialization { get; set; }
        public string? DoctorDegree { get; set; }
        public string? DoctorDesignation { get; set; }
        public string? DoctorWorkplace { get; set; }
        public string? DoctorBMDCRegNo { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string ChiefComplaint { get; set; }
        public string? Temperature { get; set; }
        public string? BloodPressure { get; set; }
        public string? Pulse { get; set; }
        public string Diagnosis { get; set; }
        public string Advice { get; set; }
        public DateTime? FollowUpDate { get; set; }
        public string? FollowUpNote { get; set; }
        public IList<APT_PrescriptionItemDTO> Items { get; set; } = new List<APT_PrescriptionItemDTO>();
    }

    /// <summary>Prescription row for the patient profile "Prescriptions" tab and doctor history.</summary>
    public class APT_PrescriptionListDTO
    {
        public int Id { get; set; }
        public int AppointmentId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string AppointmentTime { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public string? DoctorSpecialization { get; set; }
        public string ChiefComplaint { get; set; } = string.Empty;
        public string Diagnosis { get; set; } = string.Empty;
        public DateTime? FollowUpDate { get; set; }
        public DateTime RecordedOn { get; set; }
        public string RecordedBy { get; set; } = string.Empty;
    }

    public class APT_PrescriptionItemDTO
    {
        public int Id { get; set; }
        public string MedicineName { get; set; } = string.Empty;
        public string Dose { get; set; }
        public string Frequency { get; set; }
        public string Duration { get; set; }
        public string Instructions { get; set; }
        public int? IntervalDays { get; set; }
    }
}
