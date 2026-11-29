namespace Diagnostic.Domain.HR
{
    public class HR_Staff
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int RoleLookupId { get; set; }
        public string? Department { get; set; }
        public DateTime JoiningDate { get; set; }
        public decimal BasicSalary { get; set; }
        public string? Phone { get; set; }
        public string? NID { get; set; }
        public string? Email { get; set; }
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
        public string? Department { get; set; }
        public string? Phone { get; set; }
        public DateTime JoiningDate { get; set; }
        public decimal BasicSalary { get; set; }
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
