namespace Diagnostic.Domain.PT
{
    public class Doctor
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Specialization { get; set; }

        /// <summary>Academic qualifications, e.g. "MBBS, FCPS (Medicine)".</summary>
        public string? Degree { get; set; }

        /// <summary>Where the doctor currently works, e.g. "Dhaka Medical College Hospital".</summary>
        public string? CurrentWorkplace { get; set; }

        /// <summary>Current designation / position, e.g. "Associate Professor", "Consultant".</summary>
        public string? Designation { get; set; }

        /// <summary>BMDC Registration Number, e.g. "A-12345".</summary>
        public string? BMDCRegNo { get; set; }

        public string Phone { get; set; }
        public string Email { get; set; }
        public decimal ConsultationFee { get; set; }
        public bool IsActive { get; set; } = true;
        public string RecordedBy { get; set; } = string.Empty;
        public DateTime RecordedOn { get; set; } = DateTime.Now;
    }

    public class DoctorListDTO
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? Degree { get; set; }
        public string Specialization { get; set; }
        public string? CurrentWorkplace { get; set; }
        public string? Designation { get; set; }
        public string? BMDCRegNo { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public decimal ConsultationFee { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime RecordedOn { get; set; }
    }
}
