using Diagnostic.Common;
using Diagnostic.DataAccess;
using Diagnostic.Domain.HR;
using Diagnostic.Domain.PT;
using Diagnostic.Domain.Security;
using Diagnostic.Web.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Diagnostic.Web.Pages.HR
{
    /// <summary>
    /// Self-service profile page accessible to every signed-in user (no ModuleKey restriction).
    /// Non-admin users edit their HR_Staff personal details; Doctors additionally edit their
    /// career/credential fields (workplace, designation, specialization, degree, BMDC).
    /// </summary>
    [Authorize]
    public class MyProfileModel(
        ISecurity securityMangr,
        IHRStaff staffMangr,
        IPTPatient patientMangr,
        IDbLogger logger) : SecurityPage
    {
        // Empty ModuleKey => any authenticated user can view/edit their own profile
        protected override string ModuleKey => string.Empty;

        public string UserName { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public string? Department { get; set; }
        public DateTime JoiningDate { get; set; } = DateTime.Today;
        public bool IsAdmin { get; set; }
        public bool IsDoctor { get; set; }

        [BindProperty]
        public string FullName { get; set; } = string.Empty;

        [BindProperty]
        public string FirstName { get; set; } = string.Empty;

        [BindProperty]
        public string LastName { get; set; } = string.Empty;

        [BindProperty]
        public string? Phone { get; set; }

        [BindProperty]
        public string? Email { get; set; }

        [BindProperty]
        public string? NID { get; set; }

        // Doctor-only fields
        [BindProperty]
        public string? CurrentWorkplace { get; set; }

        [BindProperty]
        public string? Designation { get; set; }

        [BindProperty]
        public string? Specialization { get; set; }

        [BindProperty]
        public string? Degree { get; set; }

        [BindProperty]
        public string? BMDCRegNo { get; set; }

        // Optional password change
        [BindProperty]
        public string? CurrentPassword { get; set; }

        [BindProperty]
        public string? NewPassword { get; set; }

        [BindProperty]
        public string? ConfirmPassword { get; set; }

        public string SuccessMessage { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;

        private readonly ISecurity m_Security = securityMangr;
        private readonly IHRStaff m_Staff = staffMangr;
        private readonly IPTPatient m_Patient = patientMangr;
        private readonly IDbLogger m_Log = logger;

        private int CurrentUserId => int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int id) ? id : 0;

        public IActionResult OnGet()
        {
            try
            {
                if (!LoadCurrentProfile(populateInputs: true))
                    return RedirectToPage(Navigator.Login);

                return Page();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                SEC_User? user = m_Security.GetUser(CurrentUserId);
                if (user == null) return RedirectToPage(Navigator.Login);

                SEC_Role? role = m_Security.GetRole(user.RoleId);
                RoleName = role?.RoleName ?? string.Empty;
                UserName = user.UserName;
                IsAdmin = string.Equals(RoleName.Trim(), "Admin", StringComparison.OrdinalIgnoreCase);

                HR_Staff? staff = IsAdmin ? null : m_Staff.GetStaffByUserId(user.Id);
                IsDoctor = !IsAdmin && (
                    string.Equals(RoleName.Trim(), "Doctor", StringComparison.OrdinalIgnoreCase)
                    || (user.DoctorId is > 0)
                    || (staff?.DoctorId is > 0));

                if (staff != null)
                {
                    Department = staff.Department;
                    JoiningDate = staff.JoiningDate;
                }

                // Optional password change validation
                string? passwordToSet = null;
                if (!string.IsNullOrWhiteSpace(NewPassword) || !string.IsNullOrWhiteSpace(ConfirmPassword))
                {
                    if (string.IsNullOrEmpty(CurrentPassword) || !PasswordHasher.Verify(CurrentPassword, user.PasswordHash))
                    {
                        ErrorMessage = "Current password is incorrect.";
                        return Page();
                    }
                    if (string.IsNullOrWhiteSpace(NewPassword) || NewPassword.Length < 6)
                    {
                        ErrorMessage = "New password must be at least 6 characters.";
                        return Page();
                    }
                    if (NewPassword != ConfirmPassword)
                    {
                        ErrorMessage = "New password and confirm password do not match.";
                        return Page();
                    }
                    passwordToSet = NewPassword;
                }

                if (IsAdmin)
                {
                    if (string.IsNullOrWhiteSpace(FullName))
                    {
                        ErrorMessage = "Full name is required.";
                        return Page();
                    }

                    user.FullName = FullName.Trim();
                    m_Security.UpdateUser(user, passwordToSet);
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(FirstName))
                    {
                        ErrorMessage = "First name is required.";
                        return Page();
                    }

                    string cleanedPhone = (Phone ?? string.Empty).Trim();
                    if (!PhoneValidator.IsValidOrEmpty(cleanedPhone))
                    {
                        ErrorMessage = PhoneValidator.Message;
                        return Page();
                    }

                    string first = FirstName.Trim();
                    string last = (LastName ?? string.Empty).Trim();
                    string? email = Clean(Email);
                    string? nid = Clean(NID);

                    // Create staff row if somehow missing for a non-admin account
                    if (staff == null)
                    {
                        int roleLookupId = m_Staff.EnsureStaffRoleLookupId(RoleName);
                        staff = new HR_Staff
                        {
                            UserId = user.Id,
                            RoleLookupId = roleLookupId,
                            JoiningDate = DateTime.Today,
                            BasicSalary = 0,
                            DoctorId = IsDoctor ? user.DoctorId : null,
                            IsActive = user.IsActive,
                            RecordedBy = user.UserName,
                            RecordedOn = DateTime.Now
                        };
                    }

                    staff.FirstName = first;
                    staff.LastName = last;
                    staff.Phone = cleanedPhone;
                    staff.Email = email;
                    staff.NID = nid;

                    if (IsDoctor)
                    {
                        staff.CurrentWorkplace = Clean(CurrentWorkplace);
                        staff.Designation = Clean(Designation);
                        staff.Specialization = Clean(Specialization);
                        staff.Degree = Clean(Degree);
                        staff.BMDCRegNo = Clean(BMDCRegNo);
                    }

                    if (staff.Id > 0)
                        m_Staff.UpdateStaff(staff);
                    else
                        m_Staff.CreateStaff(staff);

                    // Keep SEC_Users.FullName (and password if changed) in sync
                    string combinedName = $"{first} {last}".Trim();
                    user.FullName = string.IsNullOrWhiteSpace(combinedName) ? user.UserName : combinedName;
                    m_Security.UpdateUser(user, passwordToSet);

                    // Auto-create or sync dbo.Doctors so this doctor stays updated on APTSettings, appointments, billing, etc.
                    if (IsDoctor)
                    {
                        var (docFirst, docLast) = DoctorNameHelper.StripTitle(first, last);
                        int? doctorId = staff.DoctorId ?? user.DoctorId;
                        Doctor? doc = doctorId is > 0 ? m_Patient.GetDoctor(doctorId.Value) : null;
                        if (doc != null)
                        {
                            doc.FirstName = docFirst;
                            doc.LastName = docLast;
                            doc.Phone = cleanedPhone;
                            doc.Email = email;
                            doc.CurrentWorkplace = staff.CurrentWorkplace;
                            doc.Designation = staff.Designation;
                            doc.Specialization = staff.Specialization;
                            doc.Degree = staff.Degree;
                            doc.BMDCRegNo = staff.BMDCRegNo;
                            m_Patient.UpdateDoctor(doc);
                        }
                        else
                        {
                            doc = new Doctor
                            {
                                FirstName = docFirst,
                                LastName = docLast,
                                Phone = cleanedPhone,
                                Email = email,
                                CurrentWorkplace = staff.CurrentWorkplace,
                                Designation = staff.Designation,
                                Specialization = staff.Specialization,
                                Degree = staff.Degree,
                                BMDCRegNo = staff.BMDCRegNo,
                                ConsultationFee = 0,
                                IsActive = user.IsActive,
                                RecordedBy = user.UserName,
                                RecordedOn = DateTime.Now
                            };
                            int newDocId = m_Patient.CreateDoctor(doc);
                            staff.DoctorId = newDocId;
                            user.DoctorId = newDocId;
                            m_Staff.UpdateStaff(staff);
                            m_Security.UpdateUser(user, null);
                        }
                    }
                }

                // Refresh cookie principal so updated display name shows immediately in sidebar
                IList<string> perms = m_Security.GetEffectivePermissionsForUser(user);
                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    SecurityClaims.Build(user, RoleName, perms),
                    new AuthenticationProperties { IsPersistent = false, ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8) });

                CurrentPassword = null;
                NewPassword = null;
                ConfirmPassword = null;
                SuccessMessage = passwordToSet != null
                    ? "Profile and password updated successfully."
                    : "Profile updated successfully.";

                LoadCurrentProfile(populateInputs: true);
                return Page();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        private bool LoadCurrentProfile(bool populateInputs)
        {
            SEC_User? user = m_Security.GetUser(CurrentUserId);
            if (user == null) return false;

            SEC_Role? role = m_Security.GetRole(user.RoleId);
            UserName = user.UserName;
            RoleName = role?.RoleName ?? string.Empty;
            IsAdmin = string.Equals(RoleName.Trim(), "Admin", StringComparison.OrdinalIgnoreCase);

            HR_Staff? staff = IsAdmin ? null : m_Staff.GetStaffByUserId(user.Id);
            IsDoctor = !IsAdmin && (
                string.Equals(RoleName.Trim(), "Doctor", StringComparison.OrdinalIgnoreCase)
                || (user.DoctorId is > 0)
                || (staff?.DoctorId is > 0));

            Doctor? doc = (IsDoctor && (staff?.DoctorId ?? user.DoctorId) is > 0)
                ? m_Patient.GetDoctor((staff?.DoctorId ?? user.DoctorId)!.Value)
                : null;

            if (staff != null)
            {
                Department = staff.Department;
                JoiningDate = staff.JoiningDate;
            }

            if (populateInputs)
            {
                FullName = user.FullName;

                if (staff != null)
                {
                    FirstName = staff.FirstName;
                    LastName = staff.LastName;
                    Phone = staff.Phone;
                    Email = staff.Email;
                    NID = staff.NID;
                    CurrentWorkplace = staff.CurrentWorkplace ?? doc?.CurrentWorkplace;
                    Designation = staff.Designation ?? doc?.Designation;
                    Specialization = staff.Specialization ?? doc?.Specialization;
                    Degree = staff.Degree ?? doc?.Degree;
                    BMDCRegNo = staff.BMDCRegNo ?? doc?.BMDCRegNo;
                }
                else if (!IsAdmin)
                {
                    var parts = (string.IsNullOrWhiteSpace(user.FullName) ? user.UserName : user.FullName).Trim();
                    int idx = parts.LastIndexOf(' ');
                    FirstName = idx > 0 ? parts[..idx].Trim() : parts;
                    LastName = idx > 0 ? parts[(idx + 1)..].Trim() : string.Empty;
                    CurrentWorkplace = doc?.CurrentWorkplace;
                    Designation = doc?.Designation;
                    Specialization = doc?.Specialization;
                    Degree = doc?.Degree;
                    BMDCRegNo = doc?.BMDCRegNo;
                }
            }

            return true;
        }

        private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
