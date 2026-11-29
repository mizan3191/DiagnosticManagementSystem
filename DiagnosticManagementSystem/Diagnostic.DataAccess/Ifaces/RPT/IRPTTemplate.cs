using Diagnostic.Domain.RPT;

namespace Diagnostic.DataAccess
{
    public interface IRPTTemplate
    {
        #region Template
        IList<RPT_TemplateListDTO> GetAllTemplates();
        RPT_ReportTemplate? GetTemplate(int templateId);
        IList<RPT_ReportTemplate> GetTemplates_ByTestId(int testId);
        int CreateTemplate(RPT_ReportTemplate entity);
        bool UpdateTemplate(RPT_ReportTemplate entity);
        #endregion Template
    }
}
