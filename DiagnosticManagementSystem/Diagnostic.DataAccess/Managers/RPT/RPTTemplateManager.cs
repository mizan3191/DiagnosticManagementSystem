using Diagnostic.Domain.RPT;
using System.Diagnostics;

namespace Diagnostic.DataAccess.Managers.RPT
{
    public class RPTTemplateManager : BaseDataManager, IRPTTemplate
    {
        public RPTTemplateManager(DiagnosticDbConModel context) : base(context) { }

        #region Template

        public IList<RPT_TemplateListDTO> GetAllTemplates()
        {
            try
            {
                return GetListData<RPT_TemplateListDTO>("EXEC GetAllReportTemplates");
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public RPT_ReportTemplate? GetTemplate(int templateId)
        {
            try
            {
                return FindEntity<RPT_ReportTemplate>(templateId);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public IList<RPT_ReportTemplate> GetTemplates_ByTestId(int testId)
        {
            try
            {
                return GetEntityListDataNoTracking<RPT_ReportTemplate>(x => x.TestId == testId && x.IsActive);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public int CreateTemplate(RPT_ReportTemplate entity)
        {
            try
            {
                AddUpdateEntity<RPT_ReportTemplate>(entity);
                return entity.Id;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public bool UpdateTemplate(RPT_ReportTemplate entity)
        {
            try
            {
                var toBeArchived = FindEntity<RPT_ReportTemplate>(entity.Id);
                return UpdateAndArchiveEntity(entity, toBeArchived);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        #endregion Template
    }
}
