using System.ComponentModel.DataAnnotations;

namespace Diagnostic.Domain.Security
{
    /// <summary>Application user stored in SEC_Users (dynamic login).</summary>
    public class SEC_User
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public int RoleId { get; set; }

        /// <summary>Optional link to Doctors.Id: a login linked to a doctor only sees that doctor's appointments.</summary>
        public int? DoctorId { get; set; }

        /// <summary>When false, the user inherits all permissions from their role. When true, only SEC_UserPermissions intersected with the role's permissions apply.</summary>
        public bool HasCustomPermissions { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime? LastLoginOn { get; set; }
        public string RecordedBy { get; set; } = string.Empty;
        public DateTime RecordedOn { get; set; } = DateTime.Now;
    }

    /// <summary>Role stored in SEC_Roles (dynamic — managed from the UI).</summary>
    public class SEC_Role
    {
        public int Id { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public string RecordedBy { get; set; } = string.Empty;
        public DateTime RecordedOn { get; set; } = DateTime.Now;
    }

    /// <summary>Grants a role access to one application module (page group).</summary>
    public class SEC_RolePermission
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        public string ModuleKey { get; set; } = string.Empty;
    }

    /// <summary>Per-user module permission override (scoped to modules allowed by the user's role).</summary>
    public class SEC_UserPermission
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string ModuleKey { get; set; } = string.Empty;
    }

    public class SEC_UserListDTO
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime? LastLoginOn { get; set; }
        public int? StaffId { get; set; }
        public bool HasCustomPermissions { get; set; }
        public int PermissionCount { get; set; }
        public int RolePermissionCount { get; set; }
    }

    public class ErrorLog
    {
        public int Id { get; set; }

        [StringLength(8000)]
        public string Error { get; set; }

        [StringLength(1000)]
        public string ErrorSource { get; set; }

        public DateTime LoggedOn { get; set; }

        [StringLength(100)]
        public string LoggedBy { get; set; }
    }

    public class SEC_RoleListDTO
    {
        public int Id { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int UserCount { get; set; }
        public int PermissionCount { get; set; }
    }

    /// <summary>
    /// Modules that can be granted to a role. Each page model declares its module
    /// via SecurityPage.ModuleKey and access is checked against the signed-in user's claims.
    /// </summary>
    public static class SecurityModules
    {
        public const string Dashboard = "Dashboard";
        public const string Patients = "Patients";
        public const string Appointments = "Appointments";
        public const string Laboratory = "Laboratory";
        public const string Reports = "Reports";
        public const string Billing = "Billing";
        public const string Staff = "Staff";
        public const string Salary = "Salary";
        public const string Finance = "Finance";
        public const string Users = "Users";

        public static readonly IReadOnlyList<ModuleInfo> All = new List<ModuleInfo>
        {
            new(Dashboard, "Dashboard", "bi-grid-1x2"),
            new(Patients, "Patients", "bi-people"),
            new(Appointments, "Appointments", "bi-calendar-check"),
            new(Laboratory, "Laboratory", "bi-clipboard2-pulse"),
            new(Reports, "Reports", "bi-file-earmark-bar-graph"),
            new(Billing, "Billing", "bi-receipt"),
            new(Staff, "Staff", "bi-person-badge"),
            new(Salary, "Salary", "bi-cash-coin"),
            new(Finance, "Finance", "bi-graph-up-arrow"),
            new(Users, "Users & Roles", "bi-shield-lock"),
        };

        public static string GetLabel(string? key)
        {
            return All.FirstOrDefault(m => string.Equals(m.Key, key, StringComparison.OrdinalIgnoreCase))?.Label ?? key ?? string.Empty;
        }
    }

    public record ModuleInfo(string Key, string Label, string Icon);
}
