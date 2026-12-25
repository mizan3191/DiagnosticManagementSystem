using Diagnostic.Domain.Security;

namespace Diagnostic.DataAccess
{
    public interface ISecurity
    {
        #region Authentication
        /// <summary>Validates credentials and active role; returns the user or null. Updates LastLoginOn.</summary>
        SEC_User? Authenticate(string userName, string password);
        #endregion Authentication

        #region Users
        IList<SEC_UserListDTO> GetAllUsers();
        SEC_User? GetUser(int userId);
        SEC_User? GetUserByUserName(string userName);
        int CreateUser(SEC_User user, string password);
        bool UpdateUser(SEC_User user, string? newPassword);
        bool DeleteUser(int userId);
        /// <summary>Returns Doctors.Id values already linked to active user accounts (optionally excluding one user).</summary>
        HashSet<int> GetLinkedDoctorIds(int? excludeUserId = null);
        #endregion Users

        #region Roles & permissions
        IList<SEC_RoleListDTO> GetAllRolesWithCounts();
        IList<SEC_Role> GetAllRoles();
        SEC_Role? GetRole(int roleId);
        SEC_Role? GetRoleByName(string roleName);
        IList<string> GetPermissionsByRoleId(int roleId);
        IList<string> GetUserCustomPermissions(int userId);
        IList<string> GetEffectivePermissionsForUser(SEC_User user);
        bool SaveUserPermissions(int userId, IEnumerable<string> moduleKeys);
        bool ResetUserPermissionsToRole(int userId);
        int CreateRole(SEC_Role role, IEnumerable<string> moduleKeys);
        bool UpdateRole(SEC_Role role, IEnumerable<string> moduleKeys);
        bool DeleteRole(int roleId);
        int GetUserCountByRoleId(int roleId);
        #endregion Roles & permissions
    }
}
