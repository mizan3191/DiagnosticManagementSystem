namespace Diagnostic.Domain.RPT
{
    public class RPT_ReportTemplate
    {
        public int Id { get; set; }
        public int TestId { get; set; }
        public string TemplateName { get; set; } = string.Empty;
        public string FieldsJson { get; set; } = "[]";
        public string ReferenceRangesJson { get; set; } = "[]";

        /// <summary>Optional interpretation / comments printed under the result table on the report.</summary>
        public string? Interpretation { get; set; }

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

        /// <summary>Per-report interpretation / comments written at result entry (sanitized HTML). Empty = use the template's default.</summary>
        public string? Interpretation { get; set; }

        public bool IsActive { get; set; } = true;
        public string RecordedBy { get; set; } = string.Empty;
        public DateTime RecordedOn { get; set; } = DateTime.Now;
    }

    /// <summary>An extra image attached to a report (ultrasound, X-ray, scan, etc.). The image itself is stored in the database.</summary>
    public class RPT_ReportImage
    {
        public int Id { get; set; }
        public int ReportId { get; set; }
        /// <summary>Display / original file name of the image.</summary>
        public string FileName { get; set; } = string.Empty;
        public string OriginalName { get; set; } = string.Empty;
        /// <summary>Raw image bytes (varbinary(max) in RPT_ReportImages.ImageData).</summary>
        public byte[]? ImageData { get; set; }
        /// <summary>MIME type of <see cref="ImageData"/>, e.g. image/png.</summary>
        public string? ContentType { get; set; }
        public string? Caption { get; set; }
        public int SortOrder { get; set; }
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
        public int TestId { get; set; }
        public string TestName { get; set; } = string.Empty;
        public string TemplateName { get; set; } = string.Empty;
        public DateTime RecordedOn { get; set; }
    }
}
