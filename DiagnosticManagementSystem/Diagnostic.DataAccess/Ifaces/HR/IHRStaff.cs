using Diagnostic.Domain.HR;

namespace Diagnostic.DataAccess
{
    public interface IHRStaff
    {
        #region Staff
        IList<HR_StaffListDTO> GetAllStaff();
        HR_Staff? GetStaff(int staffId);
        int CreateStaff(HR_Staff entity);
        bool UpdateStaff(HR_Staff entity);
        #endregion Staff
    }
}
