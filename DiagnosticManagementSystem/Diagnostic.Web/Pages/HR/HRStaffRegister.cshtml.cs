using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.HR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diagnostic.Web.Pages.HR
{
    [Authorize]
    public class HRStaffRegisterModel(IHRStaff staffMangr, IPTPatient patientMangr, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Staff;
        [BindProperty]
        public HR_Staff Staff { get; set; } = new();

        /// <summary>Doctors.Id picked from the "Select Doctor" dropdown (only for Role = Doctor).</summary>
        [BindProperty]
        public int? DoctorId { get; set; }

        public DoctorPickerVm DoctorPicker { get; set; } = new() { AutoFill = true };

        public string SuccessMessage { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;

        private readonly IHRStaff m_Staff = staffMangr;
        private readonly IPTPatient m_Patient = patientMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet()
        {
            Staff.JoiningDate = DateTime.Today;
            LoadDoctors();
        }

        public IActionResult OnPost()
        {
            try
            {
                LoadDoctors();

                if (!ModelState.IsValid)
                {
                    ErrorMessage = "Please fix validation errors.";
                    return Page();
                }

                Staff.Phone = (Staff.Phone ?? string.Empty).Trim();
                if (!PhoneValidator.IsValidOrEmpty(Staff.Phone))
                {
                    ErrorMessage = PhoneValidator.Message;
                    return Page();
                }

                // Only a doctor staff row keeps doctor fields and the link to the doctor master
                if (Staff.RoleLookupId == 2)
                {
                    Staff.DoctorId = DoctorId is > 0 ? DoctorId : null;
                    Staff.Degree = Clean(Staff.Degree);
                    Staff.Designation = Clean(Staff.Designation);
                    Staff.Specialization = Clean(Staff.Specialization);
                    Staff.CurrentWorkplace = Clean(Staff.CurrentWorkplace);
                    Staff.BMDCRegNo = Clean(Staff.BMDCRegNo);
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

                Staff.RecordedBy = User.Identity?.Name ?? "system";
                int newId = m_Staff.CreateStaff(Staff);

                // Keep the linked doctor profile in sync with any entered details
                if (Staff.DoctorId is > 0)
                {
                    SyncDoctorProfile(Staff.DoctorId.Value, Staff);
                }

                SuccessMessage = $"{Staff.FirstName} {Staff.LastName} registered successfully!";
                Staff = new HR_Staff { JoiningDate = DateTime.Today };
                DoctorId = null;
                LoadDoctors();
                return Page();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        private void SyncDoctorProfile(int doctorId, HR_Staff staff)
        {
            var doc = m_Patient.GetDoctor(doctorId);
            if (doc == null) return;

            bool changed = false;
            if (!string.IsNullOrEmpty(staff.Degree) && doc.Degree != staff.Degree) { doc.Degree = staff.Degree; changed = true; }
            if (!string.IsNullOrEmpty(staff.Designation) && doc.Designation != staff.Designation) { doc.Designation = staff.Designation; changed = true; }
            if (!string.IsNullOrEmpty(staff.Specialization) && doc.Specialization != staff.Specialization) { doc.Specialization = staff.Specialization; changed = true; }
            if (!string.IsNullOrEmpty(staff.CurrentWorkplace) && doc.CurrentWorkplace != staff.CurrentWorkplace) { doc.CurrentWorkplace = staff.CurrentWorkplace; changed = true; }
            if (!string.IsNullOrEmpty(staff.BMDCRegNo) && doc.BMDCRegNo != staff.BMDCRegNo) { doc.BMDCRegNo = staff.BMDCRegNo; changed = true; }

            if (changed) m_Patient.UpdateDoctor(doc);
        }

        private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private void LoadDoctors()
        {
            DoctorPicker.Doctors = m_Patient.GetAllDoctors();
            DoctorPicker.SelectedDoctorId = DoctorId;
            DoctorPicker.CurrentWorkplace = Staff.CurrentWorkplace;
            DoctorPicker.Designation = Staff.Designation;
            DoctorPicker.Specialization = Staff.Specialization;
            DoctorPicker.Degree = Staff.Degree;
            DoctorPicker.BMDCRegNo = Staff.BMDCRegNo;
        }
    }
}
