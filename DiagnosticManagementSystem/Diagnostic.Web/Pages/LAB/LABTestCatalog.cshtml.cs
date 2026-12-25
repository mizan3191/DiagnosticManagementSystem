using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.LAB;
using Diagnostic.Domain.RPT;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.LAB
{
    [Authorize]
    public class LABTestCatalogModel(ILABTest testMangr, IRPTTemplate templateMangr, IDbLogger logger) : SecurityPage
    {
        protected override string ModuleKey => SecurityModules.Laboratory;
        public IList<LAB_TestCategory> Categories { get; set; } = new List<LAB_TestCategory>();
        public IList<LAB_TestListDTO> Tests { get; set; } = new List<LAB_TestListDTO>();
        public IList<RPT_TemplateListDTO> Templates { get; set; } = new List<RPT_TemplateListDTO>();
        public string SuccessMessage { get; set; } = string.Empty;

        /// <summary>Message handed over by the report template editor after a template is saved.</summary>
        [TempData]
        public string? TemplateMessage { get; set; }

        private readonly ILABTest m_Test = testMangr;
        private readonly IRPTTemplate m_Template = templateMangr;
        private readonly IDbLogger m_Log = logger;

        public int TestsWithTemplate => Tests.Count(t => Templates.Any(x => x.TestId == t.Id));
        public int TestsWithoutTemplate => Tests.Count - TestsWithTemplate;

        /// <summary>Active report templates that belong to the given lab test.</summary>
        public IList<RPT_TemplateListDTO> TemplatesFor(int testId)
        {
            return Templates.Where(x => x.TestId == testId).ToList();
        }

        public void OnGet()
        {
            try
            {
                LoadPageData();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        public IActionResult OnPostAddCategory(string categoryName, string categoryDescription)
        {
            try
            {
                var entity = new LAB_TestCategory
                {
                    Name = categoryName,
                    Description = categoryDescription,
                    RecordedBy = User.Identity?.Name ?? "system"
                };
                m_Test.CreateTestCategory(entity);
                SuccessMessage = $"Category '{categoryName}' added.";
                LoadPageData();
                return Page();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        public IActionResult OnPostAddTest(int categoryId, string testName, string testCode,
            decimal price, int turnaroundHours, string sampleType)
        {
            try
            {
                var entity = new LAB_Test
                {
                    CategoryId = categoryId,
                    TestName = testName,
                    TestCode = testCode.ToUpper(),
                    Price = price,
                    TurnaroundHours = turnaroundHours,
                    SampleType = sampleType,
                    RecordedBy = User.Identity?.Name ?? "system"
                };
                m_Test.CreateTest(entity);
                SuccessMessage = $"Test '{testName}' added.";
                LoadPageData();
                return Page();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        private void LoadPageData()
        {
            Categories = m_Test.GetAllTestCategories();
            Tests = m_Test.GetAllTests();
            Templates = m_Template.GetAllTemplates();
        }
    }
}
