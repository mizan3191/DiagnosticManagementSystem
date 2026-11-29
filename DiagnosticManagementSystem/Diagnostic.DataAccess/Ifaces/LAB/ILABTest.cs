using Diagnostic.Domain.LAB;

namespace Diagnostic.DataAccess
{
    public interface ILABTest
    {
        #region TestCategory
        IList<LAB_TestCategory> GetAllTestCategories();
        int CreateTestCategory(LAB_TestCategory entity);
        bool UpdateTestCategory(LAB_TestCategory entity);
        #endregion TestCategory

        #region Test
        IList<LAB_TestListDTO> GetAllTests();
        IList<LAB_TestListDTO> GetTests_ByCategoryId(int categoryId);
        LAB_Test? GetTest(int testId);
        int CreateTest(LAB_Test entity);
        bool UpdateTest(LAB_Test entity);
        #endregion Test
    }
}
