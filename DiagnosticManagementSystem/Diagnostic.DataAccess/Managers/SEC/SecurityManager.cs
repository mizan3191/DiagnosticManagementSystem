using Diagnostic.Common;
using Diagnostic.Domain.Security;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Diagnostic.DataAccess.Managers.SEC
{
    public class SecurityManager : BaseDataManager, ISecurity
    {
        public SecurityManager(DiagnosticDbConModel context) : base(context) { }

        #region Authentication

        public SEC_User? Authenticate(string userName, string password)
        {
            try
            {
                var user = GetEntityFirstRowData<SEC_User>(u => u.UserName == userName);
                if (user == null || !user.IsActive) return null;
                if (!PasswordHasher.Verify(password, user.PasswordHash)) return null;

                var role = FindEntity<SEC_Role>(user.RoleId);
                if (role == null || !role.IsActive) return null;

                // Upgrade legacy plain-text passwords to PBKDF2 on first successful login
                if (!PasswordHasher.IsHashed(user.PasswordHash))
                    user.PasswordHash = PasswordHasher.Hash(password);

                user.LastLoginOn = DateTime.Now;
                dbModel.SaveChanges();
                return user;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        #endregion Authentication

        #region Users

        public IList<SEC_UserListDTO> GetAllUsers()
        {
            try
            {
                return GetListData<SEC_UserListDTO>("EXEC GetAllUsers");
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public SEC_User? GetUser(int userId)
        {
            try
            {
                return FindEntity<SEC_User>(userId);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public SEC_User? GetUserByUserName(string userName)
        {
            try
            {
                return GetEntityFirstRowData<SEC_User>(u => u.UserName == userName);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public int CreateUser(SEC_User user, string password)
        {
            try
            {
                user.PasswordHash = PasswordHasher.Hash(password);
                user.RecordedOn = DateTime.Now;
                AddUpdateEntity(user);
                return user.Id;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public bool UpdateUser(SEC_User user, string? newPassword)
        {
            try
            {
                var existing = FindEntity<SEC_User>(user.Id);
                if (existing == null) return false;

                existing.FullName = user.FullName ?? string.Empty;
                existing.RoleId = user.RoleId;
                existing.IsActive = user.IsActive;
                existing.DoctorId = user.DoctorId;

                if (!string.IsNullOrWhiteSpace(newPassword))
                    existing.PasswordHash = PasswordHasher.Hash(newPassword);

                dbModel.SaveChanges();
                return true;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public bool DeleteUser(int userId)
        {
            try
            {
                var existing = FindEntity<SEC_User>(userId);
                if (existing == null) return false;
                dbModel.Set<SEC_User>().Remove(existing);
                dbModel.SaveChanges();
                return true;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public HashSet<int> GetLinkedDoctorIds(int? excludeUserId = null)
        {
            try
            {
                var query = dbModel.Set<SEC_User>()
                    .Where(u => u.IsActive && u.DoctorId.HasValue);

                if (excludeUserId.HasValue && excludeUserId.Value > 0)
                    query = query.Where(u => u.Id != excludeUserId.Value);

                return query.Select(u => u.DoctorId!.Value).ToHashSet();
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        #endregion Users

        #region Roles & permissions

        public IList<SEC_RoleListDTO> GetAllRolesWithCounts()
        {
            try
            {
                return GetListData<SEC_RoleListDTO>("EXEC GetAllRoles");
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public IList<SEC_Role> GetAllRoles()
        {
            try
            {
                return dbModel.Set<SEC_Role>().AsNoTracking().OrderBy(r => r.RoleName).ToList();
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public SEC_Role? GetRole(int roleId)
        {
            try
            {
                return FindEntity<SEC_Role>(roleId);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public SEC_Role? GetRoleByName(string roleName)
        {
            try
            {
                string trimmed = (roleName ?? string.Empty).Trim().ToLower();
                return dbModel.Set<SEC_Role>().AsNoTracking()
                    .FirstOrDefault(r => r.RoleName.ToLower() == trimmed);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public IList<string> GetPermissionsByRoleId(int roleId)
        {
            try
            {
                return dbModel.Set<SEC_RolePermission>().AsNoTracking()
                    .Where(p => p.RoleId == roleId)
                    .Select(p => p.ModuleKey)
                    .ToList();
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public int CreateRole(SEC_Role role, IEnumerable<string> moduleKeys)
        {
            try
            {
                role.RecordedOn = DateTime.Now;
                dbModel.Set<SEC_Role>().Add(role);
                dbModel.SaveChanges();

                foreach (string key in NormalizeModules(moduleKeys))
                    dbModel.Set<SEC_RolePermission>().Add(new SEC_RolePermission { RoleId = role.Id, ModuleKey = key });
                dbModel.SaveChanges();

                return role.Id;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public bool UpdateRole(SEC_Role role, IEnumerable<string> moduleKeys)
        {
            try
            {
                var existing = FindEntity<SEC_Role>(role.Id);
                if (existing == null) return false;

                existing.RoleName = role.RoleName;
                existing.Description = role.Description ?? string.Empty;
                existing.IsActive = role.IsActive;

                var oldPerms = dbModel.Set<SEC_RolePermission>().Where(p => p.RoleId == role.Id).ToList();
                dbModel.Set<SEC_RolePermission>().RemoveRange(oldPerms);

                foreach (string key in NormalizeModules(moduleKeys))
                    dbModel.Set<SEC_RolePermission>().Add(new SEC_RolePermission { RoleId = role.Id, ModuleKey = key });

                dbModel.SaveChanges();
                return true;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public bool DeleteRole(int roleId)
        {
            try
            {
                var existing = FindEntity<SEC_Role>(roleId);
                if (existing == null) return false;
                if (dbModel.Set<SEC_User>().Any(u => u.RoleId == roleId)) return false;

                var perms = dbModel.Set<SEC_RolePermission>().Where(p => p.RoleId == roleId).ToList();
                dbModel.Set<SEC_RolePermission>().RemoveRange(perms);
                dbModel.Set<SEC_Role>().Remove(existing);
                dbModel.SaveChanges();
                return true;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public int GetUserCountByRoleId(int roleId)
        {
            try
            {
                return dbModel.Set<SEC_User>().Count(u => u.RoleId == roleId);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        private static List<string> NormalizeModules(IEnumerable<string>? moduleKeys)
        {
            if (moduleKeys == null) return new List<string>();
            return moduleKeys
                .Where(k => SecurityModules.All.Any(m => m.Key == k))
                .Distinct()
                .ToList();
        }

        #endregion Roles & permissions
    }
}
