using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.RPT;
using Diagnostic.Domain.LAB;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Diagnostic.Web.Pages.RPT
{
    [Authorize]
    public class RPTTemplateEditorModel(IRPTTemplate templateMangr, ILABTest testMangr, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Reports;
        [BindProperty]
        public RPT_ReportTemplate Template { get; set; } = new();

        public IList<LAB_TestListDTO> TestList { get; set; } = new List<LAB_TestListDTO>();
        public bool IsEdit { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;

        /// <summary>Optional local URL to return to after saving (e.g. the Lab Test Catalog when the editor is opened from a test).</summary>
        [BindProperty]
        public string? ReturnUrl { get; set; }

        public string BackUrl => !string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl) ? ReturnUrl : "/RPT/RPTTemplateList";

        public string BackLabel => BackUrl.StartsWith("/LAB/LABTestCatalog", StringComparison.OrdinalIgnoreCase)
            ? "Back to Lab Test Catalog"
            : "Back to Templates";

        private readonly IRPTTemplate m_Template = templateMangr;
        private readonly ILABTest m_Test = testMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet(int? id, int? testId, string? returnUrl)
        {
            try
            {
                TestList = m_Test.GetAllTests();
                ReturnUrl = !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : null;

                if (id.HasValue && id.Value > 0)
                {
                    IsEdit = true;
                    Template = m_Template.GetTemplate(id.Value) ?? new RPT_ReportTemplate();
                }
                else
                {
                    Template.FieldsJson = "[]";
                    Template.ReferenceRangesJson = "[]";

                    // Opened from a test in the Lab Test Catalog: pre-select that test and suggest its name as the template name.
                    if (testId.HasValue && testId.Value > 0)
                    {
                        LAB_TestListDTO? test = TestList.FirstOrDefault(t => t.Id == testId.Value);
                        if (test != null)
                        {
                            Template.TestId = test.Id;
                            Template.TemplateName = test.TestName;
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

        public IActionResult OnPost()
        {
            try
            {
                TestList = m_Test.GetAllTests();
                IsEdit = Template.Id > 0;

                Template.TemplateName = (Template.TemplateName ?? string.Empty).Trim();

                if (string.IsNullOrWhiteSpace(Template.TemplateName))
                {
                    ErrorMessage = "Template name is required.";
                    return Page();
                }

                if (Template.TestId <= 0)
                {
                    ErrorMessage = "Please select the test this template belongs to.";
                    return Page();
                }

                // Validate and normalise the dynamic fields + age/sex reference values
                List<ReportTemplateField> fields;
                try
                {
                    fields = string.IsNullOrWhiteSpace(Template.FieldsJson)
                        ? new List<ReportTemplateField>()
                        : JsonSerializer.Deserialize<List<ReportTemplateField>>(Template.FieldsJson, ReportSchema.JsonOptions) ?? new List<ReportTemplateField>();
                }
                catch (JsonException)
                {
                    ErrorMessage = "Report parameters could not be read. Please re-open the page and try again.";
                    return Page();
                }

                fields = fields.Where(f => !string.IsNullOrWhiteSpace(f.Label)).ToList();
                if (fields.Count == 0 || fields.All(f => f.IsHeading))
                {
                    ErrorMessage = "Add at least one report parameter (a heading alone is not enough).";
                    return Page();
                }

                foreach (ReportTemplateField f in fields)
                {
                    f.Label = f.Label.Trim();
                    f.Type = string.IsNullOrWhiteSpace(f.Type) ? "text" : f.Type.Trim().ToLowerInvariant();
                    f.Unit = (f.Unit ?? string.Empty).Trim();
                    f.Options = (f.Options ?? string.Empty).Trim();
                    f.Ranges ??= new List<ReportReferenceRange>();

                    if (f.IsHeading)
                    {
                        f.Ranges = new List<ReportReferenceRange>();
                        continue;
                    }

                    foreach (ReportReferenceRange r in f.Ranges)
                    {
                        r.Gender = string.IsNullOrWhiteSpace(r.Gender) ? "Any" : r.Gender.Trim();
                        r.Text = (r.Text ?? string.Empty).Trim();
                        if (r.MinAge.HasValue && r.MaxAge.HasValue && r.MinAge > r.MaxAge)
                        {
                            (r.MinAge, r.MaxAge) = (r.MaxAge, r.MinAge);
                        }
                    }
                }

                Template.FieldsJson = ReportSchema.SerializeFields(fields);
                Template.Interpretation = string.IsNullOrWhiteSpace(Template.Interpretation)
                    ? null
                    : Template.Interpretation.Replace("\r\n", "\n").Trim();
                Template.RecordedBy = User.Identity?.Name ?? "system";
                Template.IsActive = true;

                if (IsEdit)
                {
                    m_Template.UpdateTemplate(Template);
                    TempData["SuccessMessage"] = $"Template '{Template.TemplateName}' updated successfully.";
                    TempData["TemplateMessage"] = $"Template '{Template.TemplateName}' updated successfully.";
                }
                else
                {
                    m_Template.CreateTemplate(Template);
                    TempData["SuccessMessage"] = $"Template '{Template.TemplateName}' created successfully.";
                    TempData["TemplateMessage"] = $"Report template '{Template.TemplateName}' is ready for this test. Reports for it will now open with these parameters automatically.";
                }

                // Opened from the Lab Test Catalog (or any other local page): go back there after saving.
                if (!string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
                    return Redirect(ReturnUrl);

                return RedirectToPage("/RPT/RPTTemplateList");
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                ErrorMessage = "An error occurred while saving the template. Please try again.";
                return Page();
            }
        }
    }
}
