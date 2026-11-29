using Diagnostic.Domain.HR;
using System.Diagnostics;

namespace Diagnostic.DataAccess.Managers.HR
{
    public class HRStaffManager : BaseDataManager, IHRStaff
    {
        public HRStaffManager(DiagnosticDbConModel context) : base(context) { }

        #region Staff

        public IList<HR_StaffListDTO> GetAllStaff()
        {
            try
            {
                return GetListData<HR_StaffListDTO>("EXEC GetAllStaff");
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public HR_Staff? GetStaff(int staffId)
        {
            try
            {
                return FindEntity<HR_Staff>(staffId);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public int CreateStaff(HR_Staff entity)
        {
            try
            {
                AddUpdateEntity<HR_Staff>(entity);
                return entity.Id;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public bool UpdateStaff(HR_Staff entity)
        {
            try
            {
                var toBeArchived = FindEntity<HR_Staff>(entity.Id);
                return UpdateAndArchiveEntity(entity, toBeArchived);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        #endregion Staff
    }
}
