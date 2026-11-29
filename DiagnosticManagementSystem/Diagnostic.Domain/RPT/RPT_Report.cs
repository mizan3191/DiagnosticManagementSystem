namespace Diagnostic.Domain.RPT
{
    public class RPT_ReportTemplate
    {
        public int Id { get; set; }
        public int TestId { get; set; }
        public string TemplateName { get; set; } = string.Empty;
        public string FieldsJson { get; set; } = "[]";
        public string ReferenceRangesJson { get; set; } = "[]";
        public bool IsActive { get; set; } = true;
        public string RecordedBy { get; set; } = string.Empty;
        public DateTime RecordedOn { get; set; } = DateTime.Now;
    }

    public class RPT_Report
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int TestOrderItemId { get; set; }
        public int TemplateId { get; set; }
        public string ReportDataJson { get; set; } = "{}";
        public bool IsActive { get; set; } = true;
        public string RecordedBy { get; set; } = string.Empty;
        public DateTime RecordedOn { get; set; } = DateTime.Now;
    }

    public class RPT_ReportListDTO
    {
        public int Id { get; set; }
        public string PatientCode { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public string TestName { get; set; } = string.Empty;
        public string TemplateName { get; set; } = string.Empty;
        public DateTime RecordedOn { get; set; }
    }

    public class RPT_TemplateListDTO
    {
        public int Id { get; set; }
        public string TestName { get; set; } = string.Empty;
        public string TemplateName { get; set; } = string.Empty;
        public DateTime RecordedOn { get; set; }
    }
}
