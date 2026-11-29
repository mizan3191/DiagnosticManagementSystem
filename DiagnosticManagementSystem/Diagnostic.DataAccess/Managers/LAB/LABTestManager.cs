using Diagnostic.Domain.LAB;
using System.Diagnostics;

namespace Diagnostic.DataAccess.Managers.LAB
{
    public class LABTestManager : BaseDataManager, ILABTest
    {
        public LABTestManager(DiagnosticDbConModel context) : base(context) { }

        #region TestCategory

        public IList<LAB_TestCategory> GetAllTestCategories()
        {
            try
            {
                return GetEntityListDataNoTracking<LAB_TestCategory>(x => x.IsActive);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public int CreateTestCategory(LAB_TestCategory entity)
        {
            try
            {
                AddUpdateEntity<LAB_TestCategory>(entity);
                return entity.Id;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public bool UpdateTestCategory(LAB_TestCategory entity)
        {
            try
            {
                var toBeArchived = FindEntity<LAB_TestCategory>(entity.Id);
                return UpdateAndArchiveEntity(entity, toBeArchived);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        #endregion TestCategory

        #region Test

        public IList<LAB_TestListDTO> GetAllTests()
        {
            try
            {
                return GetListData<LAB_TestListDTO>("EXEC GetAllTests");
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public IList<LAB_TestListDTO> GetTests_ByCategoryId(int categoryId)
        {
            try
            {
                return GetListData<LAB_TestListDTO>($"EXEC GetTests_ByCategoryId @categoryId={categoryId}");
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public LAB_Test? GetTest(int testId)
        {
            try
            {
                return FindEntity<LAB_Test>(testId);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public int CreateTest(LAB_Test entity)
        {
            try
            {
                AddUpdateEntity<LAB_Test>(entity);
                return entity.Id;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public bool UpdateTest(LAB_Test entity)
        {
            try
            {
                var toBeArchived = FindEntity<LAB_Test>(entity.Id);
                return UpdateAndArchiveEntity(entity, toBeArchived);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        #endregion Test
    }
}
