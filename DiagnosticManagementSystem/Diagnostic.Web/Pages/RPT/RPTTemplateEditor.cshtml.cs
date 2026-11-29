using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.RPT;
using Diagnostic.Domain.LAB;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.RPT
{
    [Authorize]
    public class RPTTemplateEditorModel(IRPTTemplate templateMangr, ILABTest testMangr, IDbLogger logger) : SecurityPage
    {
        [BindProperty]
        public RPT_ReportTemplate Template { get; set; } = new();

        public IList<LAB_TestListDTO> TestList { get; set; } = new List<LAB_TestListDTO>();
        public bool IsEdit { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;

        private readonly IRPTTemplate m_Template = templateMangr;
        private readonly ILABTest m_Test = testMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet(int? id)
        {
            try
            {
                TestList = m_Test.GetAllTests();
                if (id.HasValue && id.Value > 0)
                {
                    IsEdit = true;
                    Template = m_Template.GetTemplate(id.Value) ?? new RPT_ReportTemplate();
                }
                else
                {
                    Template.FieldsJson = "[]";
                    Template.ReferenceRangesJson = "[]";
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
                Template.RecordedBy = User.Identity?.Name ?? "system";

                if (IsEdit)
                {
                    var existing = m_Template.GetTemplate(Template.Id);
                    m_Template.UpdateTemplate(Template);
                }
                else
                {
                    m_Template.CreateTemplate(Template);
                }

                return RedirectToPage("/RPT/RPTTemplateList");
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }
    }
}
