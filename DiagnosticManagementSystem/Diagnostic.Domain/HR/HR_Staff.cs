namespace Diagnostic.Domain.HR
{
    public class HR_Staff
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int RoleLookupId { get; set; }
        public string Department { get; set; }
        public DateTime JoiningDate { get; set; }
        public decimal BasicSalary { get; set; }
        public string Phone { get; set; }
        public string NID { get; set; }
        public string Email { get; set; }

        /// <summary>Doctors.Id when this staff member is a doctor (linked from the doctor master).</summary>
        public int? DoctorId { get; set; }

        /// <summary>SEC_Users.Id login account linked to this staff member (every staff member has a login).</summary>
        public int? UserId { get; set; }

        /// <summary>Academic qualifications (for Role = Doctor), e.g. "MBBS, FCPS (Medicine)".</summary>
        public string? Degree { get; set; }

        /// <summary>Job title / position (for Role = Doctor), e.g. "Associate Professor", "Consultant".</summary>
        public string? Designation { get; set; }

        /// <summary>Medical specialty (for Role = Doctor), e.g. "Cardiology", "Medicine".</summary>
        public string? Specialization { get; set; }

        /// <summary>External hospital / organization where the doctor currently works.</summary>
        public string? CurrentWorkplace { get; set; }

        /// <summary>BMDC Registration Number (for Role = Doctor), e.g. "A-12345".</summary>
        public string? BMDCRegNo { get; set; }

        public bool IsActive { get; set; } = true;
        public string RecordedBy { get; set; } = string.Empty;
        public DateTime RecordedOn { get; set; } = DateTime.Now;
    }

    public class HR_SalaryRecord
    {
        public int Id { get; set; }
        public int StaffId { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal BasicSalary { get; set; }
        public decimal Allowances { get; set; }
        public decimal Deductions { get; set; }
        public decimal NetPay { get; set; }
        public DateTime? PaidOn { get; set; }
        public bool IsActive { get; set; } = true;
        public string RecordedBy { get; set; } = string.Empty;
        public DateTime RecordedOn { get; set; } = DateTime.Now;
    }

    public class HR_StaffListDTO
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Department { get; set; }
        public string Phone { get; set; }
        public DateTime JoiningDate { get; set; }
        public decimal BasicSalary { get; set; }
        public string? Degree { get; set; }
        public string? Designation { get; set; }
        public string? Specialization { get; set; }
        public string? CurrentWorkplace { get; set; }
        public string? BMDCRegNo { get; set; }
        public int? UserId { get; set; }
        public string? UserName { get; set; }
    }

    public class StaffRoleDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class HR_SalaryRecordListDTO
    {
        public int Id { get; set; }
        public int StaffId { get; set; }
        public string StaffName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal BasicSalary { get; set; }
        public decimal Allowances { get; set; }
        public decimal Deductions { get; set; }
        public decimal NetPay { get; set; }
        public DateTime? PaidOn { get; set; }
    }
}
