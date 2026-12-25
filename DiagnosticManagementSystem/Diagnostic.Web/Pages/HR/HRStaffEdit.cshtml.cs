using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.HR;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.HR
{
    [Authorize]
    public class HRStaffEditModel(IHRStaff staffMangr, IPTPatient patientMangr, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Staff;
        [BindProperty]
        public HR_Staff? Staff { get; set; }

        /// <summary>Doctors.Id picked from the "Select Doctor" dropdown (only for Role = Doctor).</summary>
        [BindProperty]
        public int? DoctorId { get; set; }

        public DoctorPickerVm DoctorPicker { get; set; } = new() { AutoFill = false };

        public string SuccessMessage { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;

        private readonly IHRStaff m_Staff = staffMangr;
        private readonly IPTPatient m_Patient = patientMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet(int id)
        {
            try
            {
                Staff = m_Staff.GetStaff(id);
                DoctorId = Staff?.DoctorId;

                // Pre-fill empty staff doctor fields from linked Doctors record so existing info is visible
                if (Staff != null && Staff.RoleLookupId == 2 && DoctorId is > 0)
                {
                    var doc = m_Patient.GetDoctor(DoctorId.Value);
                    if (doc != null)
                    {
                        Staff.Degree ??= doc.Degree;
                        Staff.Designation ??= doc.Designation;
                        Staff.Specialization ??= doc.Specialization;
                        Staff.CurrentWorkplace ??= doc.CurrentWorkplace;
                        Staff.BMDCRegNo ??= doc.BMDCRegNo;
                    }
                }

                LoadDoctors();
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

                LoadDoctors();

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

                bool updated = m_Staff.UpdateStaff(Staff);
                if (updated)
                {
                    if (Staff.DoctorId is > 0)
                    {
                        SyncDoctorProfile(Staff.DoctorId.Value, Staff);
                    }

                    SuccessMessage = "Staff updated successfully.";
                    Staff = m_Staff.GetStaff(Staff.Id);
                    DoctorId = Staff?.DoctorId;
                    LoadDoctors();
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
            DoctorPicker.CurrentWorkplace = Staff?.CurrentWorkplace;
            DoctorPicker.Designation = Staff?.Designation;
            DoctorPicker.Specialization = Staff?.Specialization;
            DoctorPicker.Degree = Staff?.Degree;
            DoctorPicker.BMDCRegNo = Staff?.BMDCRegNo;
        }
    }
}
