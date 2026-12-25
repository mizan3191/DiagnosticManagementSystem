using Diagnostic.Domain.PT;

namespace Diagnostic.Web.Pages.HR
{
    /// <summary>View model for the shared doctor info &amp; optional doctor-link block (HR staff register / edit).</summary>
    public class DoctorPickerVm
    {
        public IList<DoctorListDTO> Doctors { get; set; } = new List<DoctorListDTO>();

        /// <summary>Currently linked doctor (kept selected after a postback).</summary>
        public int? SelectedDoctorId { get; set; }

        /// <summary>True = picking a doctor fills First/Last name, phone, email and department (register page).</summary>
        public bool AutoFill { get; set; } = true;

        /// <summary>True on Edit page so card header accent matches the Edit form theme.</summary>
        public bool IsEdit { get; set; }

        // Current Staff.* doctor field values (kept across postbacks and edit loads)
        public string? CurrentWorkplace { get; set; }
        public string? Designation { get; set; }
        public string? Specialization { get; set; }
        public string? Degree { get; set; }
        public string? BMDCRegNo { get; set; }
    }
}
