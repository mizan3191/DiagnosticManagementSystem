using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.LAB;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.LAB
{
    [Authorize]
    public class LABTestCatalogModel(ILABTest testMangr, IDbLogger logger) : SecurityPage
    {
        public IList<LAB_TestCategory> Categories { get; set; } = new List<LAB_TestCategory>();
        public IList<LAB_TestListDTO> Tests { get; set; } = new List<LAB_TestListDTO>();
        public string SuccessMessage { get; set; } = string.Empty;

        private readonly ILABTest m_Test = testMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet()
        {
            try
            {
                Categories = m_Test.GetAllTestCategories();
                Tests = m_Test.GetAllTests();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        public IActionResult OnPostAddCategory(string categoryName, string? categoryDescription)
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
                Categories = m_Test.GetAllTestCategories();
                Tests = m_Test.GetAllTests();
                return Page();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }

        public IActionResult OnPostAddTest(int categoryId, string testName, string testCode,
            decimal price, int turnaroundHours, string? sampleType)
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
                Categories = m_Test.GetAllTestCategories();
                Tests = m_Test.GetAllTests();
                return Page();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }
    }
}
