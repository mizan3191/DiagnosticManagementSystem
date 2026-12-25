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
    public class HRStaffEditModel(
        IHRStaff staffMangr,
        IPTPatient patientMangr,
        ISecurity securityMangr,
        IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Staff;

        [BindProperty]
        public HR_Staff? Staff { get; set; }

        [BindProperty]
        public string LoginUserName { get; set; } = string.Empty;

        [BindProperty]
        public string LoginPassword { get; set; } = string.Empty;

        [BindProperty]
        public bool LoginIsActive { get; set; } = true;

        public bool HasLoginAccount => Staff?.UserId is > 0;
        public IList<StaffRoleDTO> StaffRoles { get; set; } = new List<StaffRoleDTO>();
        public DoctorPickerVm DoctorPicker { get; set; } = new() { AutoFill = false, IsEdit = true };
        public bool IsDoctorRole => Staff != null && StaffRoles.Any(r => r.Id == Staff.RoleLookupId && string.Equals(r.Name, "Doctor", StringComparison.OrdinalIgnoreCase));

        public string SuccessMessage { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;

        private readonly IHRStaff m_Staff = staffMangr;
        private readonly IPTPatient m_Patient = patientMangr;
        private readonly ISecurity m_Security = securityMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet(int id)
        {
            try
            {
                Staff = m_Staff.GetStaff(id);

                if (Staff != null)
                {
                    if (Staff.UserId is > 0)
                    {
                        var user = m_Security.GetUser(Staff.UserId.Value);
                        if (user != null)
                        {
                            LoginUserName = user.UserName;
                            LoginIsActive = user.IsActive;
                        }
                    }

                    // Pre-fill empty staff doctor fields from Doctors record (if any)
                    if (Staff.DoctorId is > 0)
                    {
                        var doc = m_Patient.GetDoctor(Staff.DoctorId.Value);
                        if (doc != null)
                        {
                            Staff.Degree ??= doc.Degree;
                            Staff.Designation ??= doc.Designation;
                            Staff.Specialization ??= doc.Specialization;
                            Staff.CurrentWorkplace ??= doc.CurrentWorkplace;
                            Staff.BMDCRegNo ??= doc.BMDCRegNo;
                        }
                    }
                }

                LoadLookups();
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
                if (Staff == null) return NotFound();

                LoadLookups();

                var selectedRole = StaffRoles.FirstOrDefault(r => r.Id == Staff.RoleLookupId);
                if (selectedRole == null)
                {
                    ErrorMessage = "Please select a valid staff role (Admins cannot be staff).";
                    return Page();
                }

                Staff.Phone = (Staff.Phone ?? string.Empty).Trim();
                if (!PhoneValidator.IsValidOrEmpty(Staff.Phone))
                {
                    ErrorMessage = PhoneValidator.Message;
                    return Page();
                }

                if (!string.IsNullOrWhiteSpace(LoginPassword) && LoginPassword.Length < 6)
                {
                    ErrorMessage = "Password must be at least 6 characters.";
                    return Page();
                }

                SEC_Role? secRole = m_Security.GetRoleByName(selectedRole.Name);
                if (secRole == null)
                {
                    ErrorMessage = $"Matching login role '{selectedRole.Name}' was not found in Roles & Permissions.";
                    return Page();
                }

                bool isDoctor = string.Equals(selectedRole.Name, "Doctor", StringComparison.OrdinalIgnoreCase);
                string recordedBy = User.Identity?.Name ?? "system";
                string fullName = $"{Staff.FirstName} {Staff.LastName}".Trim();

                // Auto-create or sync dbo.Doctors so every Doctor appears in APTSettings, appointments, billing, lab, etc.
                if (isDoctor)
                {
                    Staff.Degree = Clean(Staff.Degree);
                    Staff.Designation = Clean(Staff.Designation);
                    Staff.Specialization = Clean(Staff.Specialization);
                    Staff.CurrentWorkplace = Clean(Staff.CurrentWorkplace);
                    Staff.BMDCRegNo = Clean(Staff.BMDCRegNo);

                    var (docFirst, docLast) = DoctorNameHelper.StripTitle(Staff.FirstName, Staff.LastName);
                    Doctor? existingDoc = Staff.DoctorId is > 0 ? m_Patient.GetDoctor(Staff.DoctorId.Value) : null;
                    if (existingDoc != null)
                    {
                        existingDoc.FirstName = docFirst;
                        existingDoc.LastName = docLast;
                        existingDoc.Degree = Staff.Degree;
                        existingDoc.Designation = Staff.Designation;
                        existingDoc.Specialization = Staff.Specialization;
                        existingDoc.CurrentWorkplace = Staff.CurrentWorkplace;
                        existingDoc.BMDCRegNo = Staff.BMDCRegNo;
                        existingDoc.Phone = Staff.Phone;
                        existingDoc.Email = Clean(Staff.Email);
                        existingDoc.IsActive = LoginIsActive;
                        m_Patient.UpdateDoctor(existingDoc);
                    }
                    else
                    {
                        var doc = new Doctor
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
                            IsActive = LoginIsActive,
                            RecordedBy = recordedBy,
                            RecordedOn = DateTime.Now
                        };
                        Staff.DoctorId = m_Patient.CreateDoctor(doc);
                    }
                }
                else
                {
                    Staff.DoctorId = null;
                    Staff.Degree = null;
                    Staff.Designation = null;
                    Staff.Specialization = null;
                    Staff.CurrentWorkplace = null;
                    Staff.BMDCRegNo = null;
                }

                // Sync existing login account or create one if missing
                if (Staff.UserId is > 0)
                {
                    var user = m_Security.GetUser(Staff.UserId.Value);
                    if (user != null)
                    {
                        user.FullName = string.IsNullOrWhiteSpace(fullName) ? user.UserName : fullName;
                        user.RoleId = secRole.Id;
                        user.DoctorId = isDoctor ? Staff.DoctorId : null;
                        user.IsActive = LoginIsActive;
                        m_Security.UpdateUser(user, string.IsNullOrWhiteSpace(LoginPassword) ? null : LoginPassword);
                        LoginUserName = user.UserName;
                    }
                }
                else if (!string.IsNullOrWhiteSpace(LoginUserName))
                {
                    string userName = LoginUserName.Trim();
                    if (string.IsNullOrWhiteSpace(LoginPassword))
                    {
                        ErrorMessage = "Password is required to create a login account for this staff member.";
                        return Page();
                    }
                    if (m_Security.GetUserByUserName(userName) != null)
                    {
                        ErrorMessage = $"Username '{userName}' is already taken.";
                        return Page();
                    }

                    var newUser = new SEC_User
                    {
                        UserName = userName,
                        FullName = string.IsNullOrWhiteSpace(fullName) ? userName : fullName,
                        RoleId = secRole.Id,
                        DoctorId = isDoctor ? Staff.DoctorId : null,
                        IsActive = LoginIsActive,
                        RecordedBy = recordedBy
                    };
                    Staff.UserId = m_Security.CreateUser(newUser, LoginPassword);
                }

                bool updated = m_Staff.UpdateStaff(Staff);
                if (updated)
                {
                    SuccessMessage = "Staff updated successfully.";
                    Staff = m_Staff.GetStaff(Staff.Id);
                    LoginPassword = string.Empty;
                    LoadLookups();
                }
                else
                {
                    ErrorMessage = "Update failed. Please try again.";
                }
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
            DoctorPicker.CurrentWorkplace = Staff?.CurrentWorkplace;
            DoctorPicker.Designation = Staff?.Designation;
            DoctorPicker.Specialization = Staff?.Specialization;
            DoctorPicker.Degree = Staff?.Degree;
            DoctorPicker.BMDCRegNo = Staff?.BMDCRegNo;
        }
    }
}
