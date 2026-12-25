using Diagnostic.Domain.HR;

namespace Diagnostic.DataAccess
{
    public interface IHRStaff
    {
        #region Staff
        IList<HR_StaffListDTO> GetAllStaff();
        HR_Staff? GetStaff(int staffId);
        HR_Staff? GetStaffByUserId(int userId);
        int CreateStaff(HR_Staff entity);
        bool UpdateStaff(HR_Staff entity);
        /// <summary>Returns Doctors.Id values already linked to active staff rows (optionally excluding one staff row).</summary>
        HashSet<int> GetLinkedDoctorIds(int? excludeStaffId = null);
        /// <summary>Returns StaffRoleLookup rows (by default excluding Admin since Admins are not staff).</summary>
        IList<StaffRoleDTO> GetStaffRoles(bool excludeAdmin = true);
        /// <summary>Returns the StaffRoleLookup.Id matching roleName (creating the lookup row if missing).</summary>
        int EnsureStaffRoleLookupId(string roleName);
        #endregion Staff
    }
}
