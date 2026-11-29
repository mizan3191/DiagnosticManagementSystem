using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.RPT;
using Microsoft.AspNetCore.Authorization;
using System.Text.Json;

namespace Diagnostic.Web.Pages.RPT
{
    [Authorize]
    public class RPTReportViewModel(IRPTReport reportMangr, IRPTTemplate templateMangr, IPTPatient patientMangr, IDbLogger logger) : SecurityPage
    {
        public RPT_Report? Report { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string PatientCode { get; set; } = string.Empty;
        public string TestName { get; set; } = string.Empty;
        public List<ReportFieldRow> ReportFields { get; set; } = new();

        private readonly IRPTReport m_Report = reportMangr;
        private readonly IRPTTemplate m_Template = templateMangr;
        private readonly IPTPatient m_Patient = patientMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet(int id)
        {
            try
            {
                Report = m_Report.GetReport(id);
                if (Report == null) return;

                var patient = m_Patient.GetPatientDetail(Report.PatientId);
                PatientName = patient != null ? $"{patient.FirstName} {patient.LastName}" : "—";
                PatientCode = patient?.PatientCode ?? "—";

                var template = m_Template.GetTemplate(Report.TemplateId);
                TestName = template?.TemplateName ?? "—";

                // Parse fields JSON and report data JSON
                var fields = new List<TemplateFieldDef>();
                try { fields = JsonSerializer.Deserialize<List<TemplateFieldDef>>(template?.FieldsJson ?? "[]") ?? new(); }
                catch { }

                var data = new Dictionary<string, string>();
                try { data = JsonSerializer.Deserialize<Dictionary<string, string>>(Report.ReportDataJson ?? "{}") ?? new(); }
                catch { }

                ReportFields = fields.Select(f => new ReportFieldRow
                {
                    Label = f.label ?? string.Empty,
                    Unit = f.unit ?? string.Empty,
                    Value = data.TryGetValue(f.label ?? "", out var v) ? v : "—",
                    ReferenceRange = "—"
                }).ToList();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }
    }

    public class ReportFieldRow
    {
        public string Label { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public string ReferenceRange { get; set; } = string.Empty;
    }

    public class TemplateFieldDef
    {
        public string? label { get; set; }
        public string? type { get; set; }
        public string? unit { get; set; }
    }
}
