using Diagnostic.Domain.HR;
using Microsoft.EntityFrameworkCore;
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

        public HR_Staff? GetStaffByUserId(int userId)
        {
            try
            {
                return GetEntityFirstRowData<HR_Staff>(s => s.UserId == userId);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public IList<StaffRoleDTO> GetStaffRoles(bool excludeAdmin = true)
        {
            try
            {
                var roles = dbModel.Database
                    .SqlQueryRaw<StaffRoleDTO>("SELECT Id, Name FROM dbo.StaffRoleLookup ORDER BY Name")
                    .ToList();

                if (excludeAdmin)
                    roles = roles.Where(r => !string.Equals(r.Name?.Trim(), "Admin", StringComparison.OrdinalIgnoreCase)).ToList();

                return roles;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public int EnsureStaffRoleLookupId(string roleName)
        {
            try
            {
                string trimmed = (roleName ?? string.Empty).Trim();
                if (string.IsNullOrEmpty(trimmed)) throw new ArgumentException("Role name is required.", nameof(roleName));

                var existing = dbModel.Database
                    .SqlQueryRaw<StaffRoleDTO>(
                        "SELECT TOP 1 Id, Name FROM dbo.StaffRoleLookup WHERE LOWER(LTRIM(RTRIM(Name))) = LOWER(LTRIM(RTRIM({0})))",
                        trimmed)
                    .FirstOrDefault();

                if (existing != null) return existing.Id;

                dbModel.Database.ExecuteSqlRaw(
                    "INSERT INTO dbo.StaffRoleLookup (Name) VALUES ({0})",
                    trimmed);

                var created = dbModel.Database
                    .SqlQueryRaw<StaffRoleDTO>(
                        "SELECT TOP 1 Id, Name FROM dbo.StaffRoleLookup WHERE LOWER(LTRIM(RTRIM(Name))) = LOWER(LTRIM(RTRIM({0})))",
                        trimmed)
                    .FirstOrDefault();

                return created?.Id ?? 0;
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

        public HashSet<int> GetLinkedDoctorIds(int? excludeStaffId = null)
        {
            try
            {
                var query = dbModel.Set<HR_Staff>()
                    .Where(s => s.IsActive && s.DoctorId.HasValue);

                if (excludeStaffId.HasValue && excludeStaffId.Value > 0)
                    query = query.Where(s => s.Id != excludeStaffId.Value);

                return query.Select(s => s.DoctorId!.Value).ToHashSet();
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        #endregion Staff
    }
}
