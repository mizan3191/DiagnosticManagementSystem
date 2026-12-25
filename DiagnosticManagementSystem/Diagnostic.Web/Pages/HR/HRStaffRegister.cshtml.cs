using Diagnostic.Common;
using Diagnostic.DataAccess;
using Diagnostic.Domain.HR;
using Diagnostic.Domain.PT;
using Diagnostic.Domain.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diagnostic.Web.Pages.HR
{
    [Authorize]
    public class HRStaffRegisterModel(
        IHRStaff staffMangr,
        IPTPatient patientMangr,
        ISecurity securityMangr,
        IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Staff;

        [BindProperty]
        public HR_Staff Staff { get; set; } = new();

        [BindProperty]
        public string LoginUserName { get; set; } = string.Empty;

        [BindProperty]
        public string LoginPassword { get; set; } = string.Empty;

        public IList<StaffRoleDTO> StaffRoles { get; set; } = new List<StaffRoleDTO>();
        public DoctorPickerVm DoctorPicker { get; set; } = new() { AutoFill = false };
        public bool IsDoctorRole => StaffRoles.Any(r => r.Id == Staff.RoleLookupId && string.Equals(r.Name, "Doctor", StringComparison.OrdinalIgnoreCase));

        public string SuccessMessage { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;

        private readonly IHRStaff m_Staff = staffMangr;
        private readonly IPTPatient m_Patient = patientMangr;
        private readonly ISecurity m_Security = securityMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet()
        {
            Staff.JoiningDate = DateTime.Today;
            LoadLookups();
        }

        public IActionResult OnPost()
        {
            try
            {
                LoadLookups();

                if (!ModelState.IsValid)
                {
                    ErrorMessage = "Please fix validation errors.";
                    return Page();
                }

                var selectedRole = StaffRoles.FirstOrDefault(r => r.Id == Staff.RoleLookupId);
                if (selectedRole == null)
                {
                    ErrorMessage = "Please select a valid staff role (Admins cannot be added as staff).";
                    return Page();
                }

                Staff.Phone = (Staff.Phone ?? string.Empty).Trim();
                if (!PhoneValidator.IsValidOrEmpty(Staff.Phone))
                {
                    ErrorMessage = PhoneValidator.Message;
                    return Page();
                }

                string userName = (LoginUserName ?? string.Empty).Trim();
                if (string.IsNullOrWhiteSpace(userName))
                {
                    ErrorMessage = "Login username is required so this staff member can sign in.";
                    return Page();
                }

                if (string.IsNullOrWhiteSpace(LoginPassword) || LoginPassword.Length < 6)
                {
                    ErrorMessage = "Login password must be at least 6 characters.";
                    return Page();
                }

                if (m_Security.GetUserByUserName(userName) != null)
                {
                    ErrorMessage = $"Username '{userName}' is already taken. Please choose a different username.";
                    return Page();
                }

                bool isDoctor = string.Equals(selectedRole.Name, "Doctor", StringComparison.OrdinalIgnoreCase);

                SEC_Role? secRole = m_Security.GetRoleByName(selectedRole.Name);
                if (secRole == null)
                {
                    ErrorMessage = $"Matching login role '{selectedRole.Name}' was not found in Roles & Permissions.";
                    return Page();
                }

                string recordedBy = User.Identity?.Name ?? "system";
                string fullName = $"{Staff.FirstName} {Staff.LastName}".Trim();

                // Only a doctor staff row keeps doctor fields and auto-registers in dbo.Doctors
                int? doctorId = null;
                if (isDoctor)
                {
                    Staff.Degree = Clean(Staff.Degree);
                    Staff.Designation = Clean(Staff.Designation);
                    Staff.Specialization = Clean(Staff.Specialization);
                    Staff.CurrentWorkplace = Clean(Staff.CurrentWorkplace);
                    Staff.BMDCRegNo = Clean(Staff.BMDCRegNo);

                    var (docFirst, docLast) = DoctorNameHelper.StripTitle(Staff.FirstName, Staff.LastName);
                    var doctor = new Doctor
                    {
                        FirstName = docFirst,
                        LastName = docLast,
                        Degree = Staff.Degree,
                        Designation = Staff.Designation,
                        Specialization = Staff.Specialization,
                        CurrentWorkplace = Staff.CurrentWorkplace,
                        BMDCRegNo = Staff.BMDCRegNo,
                        Phone = Staff.Phone,
                        Email = Clean(Staff.Email),
                        ConsultationFee = 0,
                        IsActive = true,
                        RecordedBy = recordedBy,
                        RecordedOn = DateTime.Now
                    };
                    doctorId = m_Patient.CreateDoctor(doctor);
                }
                else
                {
                    Staff.Degree = null;
                    Staff.Designation = null;
                    Staff.Specialization = null;
                    Staff.CurrentWorkplace = null;
                    Staff.BMDCRegNo = null;
                }

                Staff.DoctorId = doctorId;

                // 1) Create the linked login account
                var user = new SEC_User
                {
                    UserName = userName,
                    FullName = string.IsNullOrWhiteSpace(fullName) ? userName : fullName,
                    RoleId = secRole.Id,
                    DoctorId = doctorId,
                    IsActive = true,
                    RecordedBy = recordedBy
                };
                int newUserId = m_Security.CreateUser(user, LoginPassword);

                // 2) Create the linked staff record
                Staff.UserId = newUserId;
                Staff.RecordedBy = recordedBy;
                m_Staff.CreateStaff(Staff);

                SuccessMessage = isDoctor
                    ? $"{fullName} registered successfully (added to Doctors, Appointment Settings & login '{userName}')!"
                    : $"{fullName} registered successfully with login username '{userName}'!";

                Staff = new HR_Staff { JoiningDate = DateTime.Today };
                LoginUserName = string.Empty;
                LoginPassword = string.Empty;
                LoadLookups();
                return Page();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private void LoadLookups()
        {
            StaffRoles = m_Staff.GetStaffRoles(excludeAdmin: true);
            DoctorPicker.CurrentWorkplace = Staff.CurrentWorkplace;
            DoctorPicker.Designation = Staff.Designation;
            DoctorPicker.Specialization = Staff.Specialization;
            DoctorPicker.Degree = Staff.Degree;
            DoctorPicker.BMDCRegNo = Staff.BMDCRegNo;
        }
    }
}
