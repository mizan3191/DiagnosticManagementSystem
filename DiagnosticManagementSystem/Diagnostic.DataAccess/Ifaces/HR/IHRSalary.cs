using Diagnostic.Domain.HR;

namespace Diagnostic.DataAccess
{
    public interface IHRSalary
    {
        #region Salary
        IList<HR_SalaryRecordListDTO> GetSalaryRecords_ByStaffId(int staffId);
        IList<HR_SalaryRecordListDTO> GetSalaryRecords_ByMonth(int month, int year);
        HR_SalaryRecord? GetSalaryRecord(int salaryRecordId);
        int CreateSalaryRecord(HR_SalaryRecord entity);
        bool UpdateSalaryRecord(HR_SalaryRecord entity);
        #endregion Salary
    }
}
