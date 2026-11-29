using Diagnostic.Domain.HR;
using System.Diagnostics;

namespace Diagnostic.DataAccess.Managers.HR
{
    public class HRSalaryManager : BaseDataManager, IHRSalary
    {
        public HRSalaryManager(DiagnosticDbConModel context) : base(context) { }

        #region Salary

        public IList<HR_SalaryRecordListDTO> GetSalaryRecords_ByStaffId(int staffId)
        {
            try
            {
                return GetListData<HR_SalaryRecordListDTO>($"EXEC GetSalaryRecords_ByStaffId @staffId={staffId}");
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public IList<HR_SalaryRecordListDTO> GetSalaryRecords_ByMonth(int month, int year)
        {
            try
            {
                return GetListData<HR_SalaryRecordListDTO>($"EXEC GetSalaryRecords_ByMonth @month={month}, @year={year}");
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public HR_SalaryRecord? GetSalaryRecord(int salaryRecordId)
        {
            try
            {
                return FindEntity<HR_SalaryRecord>(salaryRecordId);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public int CreateSalaryRecord(HR_SalaryRecord entity)
        {
            try
            {
                AddUpdateEntity<HR_SalaryRecord>(entity);
                return entity.Id;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public bool UpdateSalaryRecord(HR_SalaryRecord entity)
        {
            try
            {
                var toBeArchived = FindEntity<HR_SalaryRecord>(entity.Id);
                return UpdateAndArchiveEntity(entity, toBeArchived);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        #endregion Salary
    }
}
