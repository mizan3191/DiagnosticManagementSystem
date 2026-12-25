using Diagnostic.Common;
using Diagnostic.DataAccess;
using Diagnostic.Domain.HR;
using Diagnostic.Domain.PT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Diagnostic.Web.Pages.Security
{
    [Authorize]
    public class UserEditModel(
        ISecurity security,
        IHRStaff staffMangr,
        IPTPatient patientMangr,
        IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Users;

        [BindProperty]
        public int? UserId { get; set; }

        [BindProperty]
        public string UserName { get; set; } = string.Empty;

        [BindProperty]
        public string FullName { get; set; } = string.Empty;

        [BindProperty]
        public int RoleId { get; set; }

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        [BindProperty]
        public bool IsActive { get; set; } = true;

        public bool IsEdit => UserId.HasValue && UserId.Value > 0;
        public bool IsSelf => IsEdit && UserId == CurrentUserId;
        public IList<SEC_Role> Roles { get; set; } = new List<SEC_Role>();
        public string ErrorMessage { get; set; } = string.Empty;

        private readonly ISecurity m_Security = security;
        private readonly IHRStaff m_Staff = staffMangr;
        private readonly IPTPatient m_Patient = patientMangr;
        private readonly IDbLogger m_Log = logger;

        private int CurrentUserId => int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int id) ? id : 0;

        public IActionResult OnGet(int? id)
        {
            try
            {
                Roles = m_Security.GetAllRoles();

                if (id.HasValue)
                {
                    SEC_User? user = m_Security.GetUser(id.Value);
                    if (user == null)
                    {
                        ErrorMessage = "User not found.";
                        return Page();
                    }

                    UserId = user.Id;
                    UserName = user.UserName;
                    FullName = user.FullName;
                    RoleId = user.RoleId;
                    IsActive = user.IsActive;
                }
                else
                {
                    RoleId = Roles.FirstOrDefault(r => r.IsActive)?.Id ?? 0;
                    IsActive = true;
                }

                return Page();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        public IActionResult OnPost()
        {
            try
            {
                Roles = m_Security.GetAllRoles();

                if (string.IsNullOrWhiteSpace(UserName))
                {
                    ErrorMessage = "Username is required.";
                    return Page();
                }

                if (IsEdit)
                {
                    SEC_User? existing = m_Security.GetUser(UserId!.Value);
                    if (existing == null)
                    {
                        ErrorMessage = "User not found.";
                        return Page();
                    }

                    // A signed-in user can edit their own name/password, but not lock themselves out
                    if (IsSelf)
                    {
                        RoleId = existing.RoleId;
                        IsActive = true;
                    }

                    if (RoleId <= 0 || !Roles.Any(r => r.Id == RoleId))
                    {
                        ErrorMessage = "Please select a valid role.";
                        return Page();
                    }

                    if (!string.IsNullOrWhiteSpace(Password) && Password.Length < 6)
                    {
                        ErrorMessage = "Password must be at least 6 characters.";
                        return Page();
                    }

                    existing.FullName = FullName?.Trim() ?? string.Empty;
                    existing.RoleId = RoleId;
                    existing.IsActive = IsActive;

                    var updatedRole = Roles.FirstOrDefault(r => r.Id == existing.RoleId);
                    string recordedBy = User.Identity?.Name ?? "system";

                    if (updatedRole != null && !IsAdminRole(updatedRole.RoleName))
                    {
                        int? doctorId = EnsureDoctorForUser(existing, updatedRole.RoleName, recordedBy);
                        existing.DoctorId = doctorId;
                        m_Security.UpdateUser(existing, string.IsNullOrWhiteSpace(Password) ? null : Password);
                        SyncStaffForUser(existing, updatedRole.RoleName, doctorId, recordedBy);
                    }
                    else
                    {
                        m_Security.UpdateUser(existing, string.IsNullOrWhiteSpace(Password) ? null : Password);
                    }

                    TempData["SuccessMessage"] = $"User '{existing.UserName}' updated successfully.";
                    return RedirectToPage(Navigator.SECUserList);
                }

                if (RoleId <= 0 || !Roles.Any(r => r.Id == RoleId))
                {
                    ErrorMessage = "Please select a valid role.";
                    return Page();
                }

                if (string.IsNullOrWhiteSpace(Password))
                {
                    ErrorMessage = "Password is required for a new user.";
                    return Page();
                }

                if (Password.Length < 6)
                {
                    ErrorMessage = "Password must be at least 6 characters.";
                    return Page();
                }

                string userName = UserName.Trim();
                if (m_Security.GetUserByUserName(userName) != null)
                {
                    ErrorMessage = $"Username '{userName}' is already taken.";
                    return Page();
                }

                string by = User.Identity?.Name ?? "system";
                var newRole = Roles.FirstOrDefault(r => r.Id == RoleId);
                var newUser = new SEC_User
                {
                    UserName = userName,
                    FullName = FullName?.Trim() ?? string.Empty,
                    RoleId = RoleId,
                    IsActive = IsActive,
                    DoctorId = null,
                    RecordedBy = by
                };

                int? newDoctorId = null;
                if (newRole != null && IsDoctorRole(newRole.RoleName))
                {
                    newDoctorId = EnsureDoctorForUser(newUser, newRole.RoleName, by);
                    newUser.DoctorId = newDoctorId;
                }

                int newUserId = m_Security.CreateUser(newUser, Password);
                newUser.Id = newUserId;

                if (newRole != null && !IsAdminRole(newRole.RoleName))
                {
                    SyncStaffForUser(newUser, newRole.RoleName, newDoctorId, by);
                }

                TempData["SuccessMessage"] = newDoctorId.HasValue
                    ? $"Doctor '{userName}' created and added to Staff, Doctors & Appointment Settings."
                    : $"User '{userName}' created successfully.";
                return RedirectToPage(Navigator.SECUserList);
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                ErrorMessage = "An error occurred while saving the user. Please check the details and try again.";
                Roles = m_Security.GetAllRoles();
                return Page();
            }
        }

        private static bool IsAdminRole(string? roleName) =>
            string.Equals(roleName?.Trim(), "Admin", StringComparison.OrdinalIgnoreCase);

        private static bool IsDoctorRole(string? roleName) =>
            string.Equals(roleName?.Trim(), "Doctor", StringComparison.OrdinalIgnoreCase);

        private int? EnsureDoctorForUser(SEC_User user, string roleName, string recordedBy)
        {
            if (!IsDoctorRole(roleName)) return null;

            (string firstRaw, string lastRaw) = SplitFullName(string.IsNullOrWhiteSpace(user.FullName) ? user.UserName : user.FullName);
            var (docFirst, docLast) = DoctorNameHelper.StripTitle(firstRaw, lastRaw);

            var existingStaff = user.Id > 0 ? m_Staff.GetStaffByUserId(user.Id) : null;
            int? currentDocId = user.DoctorId ?? existingStaff?.DoctorId;

            if (currentDocId is > 0)
            {
                var doc = m_Patient.GetDoctor(currentDocId.Value);
                if (doc != null)
                {
                    doc.FirstName = docFirst;
                    doc.LastName = docLast;
                    doc.IsActive = user.IsActive;
                    m_Patient.UpdateDoctor(doc);
                    return doc.Id;
                }
            }

            var newDoc = new Doctor
            {
                FirstName = docFirst,
                LastName = docLast,
                Degree = existingStaff?.Degree,
                Designation = existingStaff?.Designation,
                Specialization = existingStaff?.Specialization,
                CurrentWorkplace = existingStaff?.CurrentWorkplace,
                BMDCRegNo = existingStaff?.BMDCRegNo,
                Phone = existingStaff?.Phone,
                Email = existingStaff?.Email,
                ConsultationFee = 0,
                IsActive = user.IsActive,
                RecordedBy = recordedBy,
                RecordedOn = DateTime.Now
            };
            return m_Patient.CreateDoctor(newDoc);
        }

        private void SyncStaffForUser(SEC_User user, string roleName, int? doctorId, string recordedBy)
        {
            int roleLookupId = m_Staff.EnsureStaffRoleLookupId(roleName);
            bool isDoctor = IsDoctorRole(roleName);
            (string firstName, string lastName) = SplitFullName(string.IsNullOrWhiteSpace(user.FullName) ? user.UserName : user.FullName);

            var existingStaff = m_Staff.GetStaffByUserId(user.Id);
            if (existingStaff != null)
            {
                existingStaff.RoleLookupId = roleLookupId;
                existingStaff.IsActive = user.IsActive;
                existingStaff.DoctorId = isDoctor ? doctorId : null;
                if (!string.IsNullOrWhiteSpace(firstName))
                {
                    existingStaff.FirstName = firstName;
                    existingStaff.LastName = lastName;
                }
                m_Staff.UpdateStaff(existingStaff);
            }
            else
            {
                var staff = new HR_Staff
                {
                    FirstName = firstName,
                    LastName = lastName,
                    RoleLookupId = roleLookupId,
                    JoiningDate = DateTime.Today,
                    BasicSalary = 0,
                    DoctorId = isDoctor ? doctorId : null,
                    UserId = user.Id,
                    IsActive = user.IsActive,
                    RecordedBy = recordedBy,
                    RecordedOn = DateTime.Now
                };
                m_Staff.CreateStaff(staff);
            }
        }

        private static (string First, string Last) SplitFullName(string fullName)
        {
            string trimmed = (fullName ?? string.Empty).Trim();
            int idx = trimmed.LastIndexOf(' ');
            if (idx <= 0) return (trimmed, string.Empty);
            return (trimmed.Substring(0, idx).Trim(), trimmed.Substring(idx + 1).Trim());
        }
    }
}
