using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.RPT;
using Diagnostic.Domain.PT;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.RPT
{
    [Authorize]
    public class RPTReportEntryModel(IRPTReport reportMangr, IRPTTemplate templateMangr, IPTPatient patientMangr, IDbLogger logger) : SecurityPage
    {
        [BindProperty]
        public RPT_Report Report { get; set; } = new();

        public IList<PT_PatientListDTO> PatientList { get; set; } = new List<PT_PatientListDTO>();
        public IList<RPT_TemplateWithFieldsDTO> Templates { get; set; } = new List<RPT_TemplateWithFieldsDTO>();
        public string ErrorMessage { get; set; } = string.Empty;

        private readonly IRPTReport m_Report = reportMangr;
        private readonly IRPTTemplate m_Template = templateMangr;
        private readonly IPTPatient m_Patient = patientMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet(int? patientId, int? orderId)
        {
            try
            {
                LoadDropdowns();
                if (patientId.HasValue) Report.PatientId = patientId.Value;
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
                Report.RecordedBy = User.Identity?.Name ?? "system";
                int reportId = m_Report.CreateReport(Report);
                return RedirectToPage("/RPT/RPTReportView", new { id = reportId });
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        private void LoadDropdowns()
        {
            PatientList = m_Patient.GetAllPatients();
            var allTemplates = m_Template.GetAllTemplates();
            Templates = allTemplates.Select(t =>
            {
                var full = m_Template.GetTemplate(t.Id);
                return new RPT_TemplateWithFieldsDTO
                {
                    Id = t.Id,
                    TestName = t.TestName,
                    TemplateName = t.TemplateName,
                    FieldsJson = full?.FieldsJson ?? "[]"
                };
            }).ToList();
        }
    }

    public class RPT_TemplateWithFieldsDTO
    {
        public int Id { get; set; }
        public string TestName { get; set; } = string.Empty;
        public string TemplateName { get; set; } = string.Empty;
        public string FieldsJson { get; set; } = "[]";
    }
}
