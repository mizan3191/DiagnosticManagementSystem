using Diagnostic.Domain.RPT;
using System.Diagnostics;

namespace Diagnostic.DataAccess.Managers.RPT
{
    public class RPTReportManager : BaseDataManager, IRPTReport
    {
        public RPTReportManager(DiagnosticDbConModel context) : base(context) { }

        #region Report

        public IList<RPT_ReportListDTO> GetAllReports()
        {
            try
            {
                return GetListData<RPT_ReportListDTO>("EXEC GetAllReports");
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public IList<RPT_ReportListDTO> GetReports_ByPatientId(int patientId)
        {
            try
            {
                return GetListData<RPT_ReportListDTO>($"EXEC GetReports_ByPatientId @patientId={patientId}");
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public RPT_Report? GetReport(int reportId)
        {
            try
            {
                return FindEntity<RPT_Report>(reportId);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public int CreateReport(RPT_Report entity)
        {
            try
            {
                AddUpdateEntity<RPT_Report>(entity);
                return entity.Id;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public bool UpdateReport(RPT_Report entity)
        {
            try
            {
                var toBeArchived = FindEntity<RPT_Report>(entity.Id);
                return UpdateAndArchiveEntity(entity, toBeArchived);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        #endregion Report
    }
}
