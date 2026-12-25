using Diagnostic.DataAccess;
using Diagnostic.Domain.PT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Diagnostic.Web.Pages.Security
{
    [Authorize]
    public class UserEditModel(ISecurity security, IDbLogger logger, IPTPatient patientMangr) : SecurityPage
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

        /// <summary>Doctors.Id this login belongs to (only for doctor accounts).</summary>
        [BindProperty]
        public int? DoctorId { get; set; }

        public bool IsEdit => UserId.HasValue && UserId.Value > 0;
        public bool IsSelf => IsEdit && UserId == CurrentUserId;
        public IList<SEC_Role> Roles { get; set; } = new List<SEC_Role>();
        public IList<DoctorListDTO> Doctors { get; set; } = new List<DoctorListDTO>();
        public string ErrorMessage { get; set; } = string.Empty;

        private readonly ISecurity m_Security = security;
        private readonly IDbLogger m_Log = logger;
        private readonly IPTPatient m_Patient = patientMangr;

        private int CurrentUserId => int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int id) ? id : 0;

        public IActionResult OnGet(int? id)
        {
            try
            {
                Roles = m_Security.GetAllRoles();
                Doctors = m_Patient.GetAllDoctors();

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
                    DoctorId = user.DoctorId;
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
                Doctors = m_Patient.GetAllDoctors();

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
                    existing.DoctorId = NormalizeDoctorId(DoctorId);

                    m_Security.UpdateUser(existing, string.IsNullOrWhiteSpace(Password) ? null : Password);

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

                var newUser = new SEC_User
                {
                    UserName = userName,
                    FullName = FullName?.Trim() ?? string.Empty,
                    RoleId = RoleId,
                    IsActive = IsActive,
                    DoctorId = NormalizeDoctorId(DoctorId),
                    RecordedBy = User.Identity?.Name ?? "system"
                };
                m_Security.CreateUser(newUser, Password);

                TempData["SuccessMessage"] = $"User '{userName}' created successfully.";
                return RedirectToPage(Navigator.SECUserList);
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                ErrorMessage = "An error occurred while saving the user. Please check the details and try again.";
                Roles = m_Security.GetAllRoles();
                Doctors = m_Patient.GetAllDoctors();
                return Page();
            }
        }

        /// <summary>Returns the selected doctor id when it exists, otherwise null (no doctor link).</summary>
        private int? NormalizeDoctorId(int? doctorId)
        {
            if (!doctorId.HasValue || doctorId.Value <= 0) return null;
            return Doctors.Any(d => d.Id == doctorId.Value) ? doctorId : null;
        }
    }
}
