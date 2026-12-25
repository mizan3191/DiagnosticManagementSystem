using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.RPT;
using Diagnostic.Domain.PT;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.RPT
{
    [Authorize]
    public class RPTReportEntryModel(
        IRPTReport reportMangr,
        IRPTTemplate templateMangr,
        IPTPatient patientMangr,
        ILABTestOrder orderMangr,
        IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Reports;

        /// <summary>Images that can be attached to a report (ultrasound, X-ray, scan, ...).</summary>
        private static readonly string[] AllowedImageExt = { ".jpg", ".jpeg", ".png", ".webp", ".gif", ".bmp" };
        private const long MaxImageBytes = 10 * 1024 * 1024;

        [BindProperty]
        public RPT_Report Report { get; set; } = new();

        [BindProperty]
        public List<IFormFile>? ImageFiles { get; set; }

        [BindProperty]
        public List<string>? ImageCaptions { get; set; }

        [BindProperty]
        public List<int>? RemoveImageIds { get; set; }

        public IList<PT_PatientListDTO> PatientList { get; set; } = new List<PT_PatientListDTO>();
        public IList<RPT_TemplateWithFieldsDTO> Templates { get; set; } = new List<RPT_TemplateWithFieldsDTO>();
        public IList<OrderItemOption> OrderItems { get; set; } = new List<OrderItemOption>();
        public IList<RPT_ReportImage> ExistingImages { get; set; } = new List<RPT_ReportImage>();
        public bool IsEditingExisting { get; set; }

        /// <summary>True right after a successful save (set by the ?saved=1 redirect) — shows the "View / Print Report" banner.</summary>
        public bool Saved { get; set; }

        /// <summary>Id of the saved report, used by the banner links (the report itself opens in a new tab).</summary>
        public int SavedReportId { get; set; }

        public string ErrorMessage { get; set; } = string.Empty;

        private readonly IRPTReport m_Report = reportMangr;
        private readonly IRPTTemplate m_Template = templateMangr;
        private readonly IPTPatient m_Patient = patientMangr;
        private readonly ILABTestOrder m_Order = orderMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet(int? patientId, int? orderId, int? reportId)
        {
            try
            {
                Saved = string.Equals(Request.Query["saved"], "1", StringComparison.OrdinalIgnoreCase);

                // Opened from the report list ("Edit"): resolve the order that owns this report's item
                RPT_Report? direct = null;
                int? filterOrderId = orderId;
                if (reportId.HasValue && reportId.Value > 0)
                {
                    direct = m_Report.GetReport(reportId.Value);
                    if (direct != null)
                    {
                        var item = m_Order.GetTestOrderItem(direct.TestOrderItemId);
                        filterOrderId = item?.OrderId;
                    }
                }

                LoadDropdowns(filterOrderId);

                if (direct != null)
                {
                    ApplyExistingReport(direct);
                    return;
                }

                if (patientId.HasValue) Report.PatientId = patientId.Value;

                if (orderId.HasValue)
                {
                    var order = m_Order.GetTestOrder(orderId.Value);
                    if (order != null)
                    {
                        Report.PatientId = order.PatientId;
                        var firstItem = OrderItems.FirstOrDefault();
                        if (firstItem != null)
                        {
                            Report.TestOrderItemId = firstItem.ItemId;

                            // If this test already has a saved report, load it so the values / comments / images can be edited
                            RPT_Report? saved = m_Report.GetReport_ByTestOrderItemId(firstItem.ItemId);
                            if (saved != null)
                            {
                                ApplyExistingReport(saved);
                            }
                            else
                            {
                                // Templates are linked to tests by TestId; fall back to the test name for older templates.
                                var template = Templates.FirstOrDefault(t => t.TestId == firstItem.TestId)
                                    ?? Templates.FirstOrDefault(t => t.TestName == firstItem.TestName);
                                if (template != null) Report.TemplateId = template.Id;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        /// <summary>Returns the saved report (values, comments, images) for an order item, if any — used when the Lab Order Item dropdown changes.</summary>
        public IActionResult OnGetReportForItem(int itemId)
        {
            try
            {
                RPT_Report? saved = m_Report.GetReport_ByTestOrderItemId(itemId);
                if (saved == null) return new JsonResult(new { found = false });

                var images = m_Report.GetImages_ByReportId(saved.Id)
                    .Select(i => new { id = i.Id, url = $"/RPT/RPTReportImage/{i.Id}", caption = i.Caption ?? string.Empty })
                    .ToList();

                return new JsonResult(new
                {
                    found = true,
                    reportId = saved.Id,
                    templateId = saved.TemplateId,
                    dataJson = string.IsNullOrWhiteSpace(saved.ReportDataJson) ? "{}" : saved.ReportDataJson,
                    interpretation = ReportNotes.Sanitize(saved.Interpretation),
                    images
                });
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
                if (Report.PatientId <= 0 || Report.TestOrderItemId <= 0 || Report.TemplateId <= 0)
                {
                    return ReloadWithError("Please select patient, lab order item and report template.");
                }

                // Report values are posted as JSON: { "Parameter": { "v": value, "r": reference, "f": flag } }
                if (string.IsNullOrWhiteSpace(Report.ReportDataJson)) Report.ReportDataJson = "{}";
                try
                {
                    using var doc = System.Text.Json.JsonDocument.Parse(Report.ReportDataJson);
                    if (doc.RootElement.ValueKind != System.Text.Json.JsonValueKind.Object)
                        throw new System.Text.Json.JsonException("Report values must be a JSON object.");
                }
                catch (System.Text.Json.JsonException)
                {
                    return ReloadWithError("Report values could not be read. Please re-enter the results.");
                }

                // Validate the attached images before anything is written
                var newFiles = (ImageFiles ?? new List<IFormFile>())
                    .Where(f => f != null && f.Length > 0)
                    .ToList();
                string? imageError = ValidateImageFiles(newFiles);
                if (imageError != null) return ReloadWithError(imageError);

                Report.RecordedBy = User.Identity?.Name ?? "system";
                Report.RecordedOn = DateTime.Now;

                // Interpretation / comments typed at entry time: keep only the safe rich-text subset (bold, italic, lists).
                Report.Interpretation = ReportNotes.Sanitize(Report.Interpretation);
                if (ReportNotes.IsBlank(Report.Interpretation)) Report.Interpretation = null;

                // One report per lab order item: re-saving updates the existing report instead of creating a duplicate
                RPT_Report? existing = m_Report.GetReport_ByTestOrderItemId(Report.TestOrderItemId);
                int reportId;
                if (existing != null)
                {
                    Report.Id = existing.Id;
                    Report.IsActive = true;
                    m_Report.UpdateReport(Report);
                    reportId = existing.Id;
                }
                else
                {
                    Report.Id = 0;
                    Report.IsActive = true;
                    reportId = m_Report.CreateReport(Report);
                }

                // Images ticked for removal
                foreach (int imageId in (RemoveImageIds ?? new List<int>()).Distinct())
                {
                    RPT_ReportImage? img = m_Report.GetReportImage(imageId);
                    if (img == null || img.ReportId != reportId || !img.IsActive) continue;
                    m_Report.RemoveReportImage(imageId);
                }

                // Newly uploaded images: stored as bytes in the database (RPT_ReportImages.ImageData)
                int sortBase = m_Report.GetImages_ByReportId(reportId).Count;
                for (int i = 0; i < newFiles.Count; i++)
                {
                    IFormFile file = newFiles[i];
                    byte[] bytes;
                    using (var ms = new MemoryStream())
                    {
                        file.CopyTo(ms);
                        bytes = ms.ToArray();
                    }
                    if (bytes.Length == 0) continue;

                    string ext = Path.GetExtension(file.FileName ?? string.Empty).ToLowerInvariant();
                    string originalName = Path.GetFileName(file.FileName ?? string.Empty);
                    string? caption = ImageCaptions != null && i < ImageCaptions.Count ? ImageCaptions[i]?.Trim() : null;

                    m_Report.AddReportImage(new RPT_ReportImage
                    {
                        ReportId = reportId,
                        FileName = originalName,
                        OriginalName = originalName,
                        ImageData = bytes,
                        ContentType = ResolveContentType(file.ContentType, ext),
                        Caption = string.IsNullOrWhiteSpace(caption) ? null : caption,
                        SortOrder = sortBase++,
                        IsActive = true,
                        RecordedBy = Report.RecordedBy,
                        RecordedOn = DateTime.Now
                    });
                }

                // Back to the entry page with a success banner; the report itself is opened in a new tab
                // from the "View Report" / "Print Report" buttons (so printing never replaces the app tab).
                return RedirectToPage("/RPT/RPTReportEntry", new { reportId = reportId, saved = 1 });
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        private void ApplyExistingReport(RPT_Report saved)
        {
            SavedReportId = saved.Id;
            Report.Id = saved.Id;
            Report.PatientId = saved.PatientId;
            Report.TestOrderItemId = saved.TestOrderItemId;
            Report.TemplateId = saved.TemplateId;
            Report.ReportDataJson = string.IsNullOrWhiteSpace(saved.ReportDataJson) ? "{}" : saved.ReportDataJson;
            Report.Interpretation = ReportNotes.Sanitize(saved.Interpretation);
            Report.RecordedBy = saved.RecordedBy;
            Report.RecordedOn = saved.RecordedOn;
            Report.IsActive = saved.IsActive;

            // If the saved template is no longer in the active list, fall back to the test's current template
            if (!Templates.Any(t => t.Id == Report.TemplateId))
            {
                var item = OrderItems.FirstOrDefault(o => o.ItemId == saved.TestOrderItemId);
                var template = item != null
                    ? Templates.FirstOrDefault(t => t.TestId == item.TestId) ?? Templates.FirstOrDefault(t => t.TestName == item.TestName)
                    : null;
                if (template != null) Report.TemplateId = template.Id;
            }

            ExistingImages = m_Report.GetImages_ByReportId(saved.Id);
            IsEditingExisting = true;
        }

        private IActionResult ReloadWithError(string message)
        {
            LoadDropdowns(null);
            ErrorMessage = message;
            if (Report.TestOrderItemId > 0)
            {
                RPT_Report? saved = m_Report.GetReport_ByTestOrderItemId(Report.TestOrderItemId);
                if (saved != null)
                {
                    ExistingImages = m_Report.GetImages_ByReportId(saved.Id);
                    IsEditingExisting = true;
                }
            }
            return Page();
        }

        private static string? ValidateImageFiles(IList<IFormFile> files)
        {
            foreach (var f in files)
            {
                string ext = Path.GetExtension(f.FileName ?? string.Empty).ToLowerInvariant();
                if (!AllowedImageExt.Contains(ext))
                    return $"'{Path.GetFileName(f.FileName)}' is not a supported image. Please use JPG, PNG, WEBP, GIF or BMP.";
                if (f.Length > MaxImageBytes)
                    return $"'{Path.GetFileName(f.FileName)}' is larger than 10 MB.";
            }
            return null;
        }

        private static string ResolveContentType(string? contentType, string ext)
        {
            if (!string.IsNullOrWhiteSpace(contentType) && contentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
                return contentType!;

            return ext switch
            {
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".webp" => "image/webp",
                ".bmp" => "image/bmp",
                ".jpg" or ".jpeg" => "image/jpeg",
                _ => "application/octet-stream"
            };
        }

        private void LoadDropdowns(int? orderId)
        {
            PatientList = m_Patient.GetAllPatients();

            var allTemplates = m_Template.GetAllTemplates();
            Templates = allTemplates.Select(t =>
            {
                var full = m_Template.GetTemplate(t.Id);
                return new RPT_TemplateWithFieldsDTO
                {
                    Id = t.Id,
                    TestId = t.TestId,
                    TestName = t.TestName,
                    TemplateName = t.TemplateName,
                    FieldsJson = full?.FieldsJson ?? "[]",
                    InterpretationHtml = ReportNotes.FromPlainTextForEditor(full?.Interpretation)
                };
            }).ToList();

            // Lab order items that can receive a report (when opened from an order, only that order's items)
            var orders = m_Order.GetAllTestOrders()
                .Where(o => !orderId.HasValue || o.Id == orderId.Value)
                .ToList();

            foreach (var order in orders)
            {
                var orderEntity = m_Order.GetTestOrder(order.Id);
                int orderPatientId = orderEntity?.PatientId ?? 0;

                foreach (var item in m_Order.GetTestOrderItems_ByOrderId(order.Id))
                {
                    if (!item.TestId.HasValue) continue; // custom (non-test) billing lines cannot receive a report
                    OrderItems.Add(new OrderItemOption
                    {
                        ItemId = item.Id,
                        OrderId = order.Id,
                        PatientId = orderPatientId,
                        PatientCode = order.PatientCode,
                        PatientName = order.PatientName,
                        TestId = item.TestId ?? 0,
                        TestName = item.TestName,
                        Status = item.Status
                    });
                }
            }
        }
    }

    public class RPT_TemplateWithFieldsDTO
    {
        public int Id { get; set; }
        public int TestId { get; set; }
        public string TestName { get; set; } = string.Empty;
        public string TemplateName { get; set; } = string.Empty;
        public string FieldsJson { get; set; } = "[]";

        /// <summary>Template's default interpretation / comments, pre-converted to editor HTML.</summary>
        public string InterpretationHtml { get; set; } = string.Empty;
    }

    public class OrderItemOption
    {
        public int ItemId { get; set; }
        public int OrderId { get; set; }
        public int PatientId { get; set; }
        public int TestId { get; set; }
        public string PatientCode { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public string TestName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Label => $"#{OrderId} — {PatientCode} {PatientName} — {TestName} ({Status})";
    }
}
