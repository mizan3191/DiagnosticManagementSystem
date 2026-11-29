using Diagnostic.DataAccess;
using Diagnostic.Common;
using Diagnostic.Domain.RPT;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.RPT
{
    [Authorize]
    public class RPTTemplateListModel(IRPTTemplate templateMangr, IDbLogger logger) : SecurityPage
    {
        public IList<RPT_TemplateListDTO> Templates { get; set; } = new List<RPT_TemplateListDTO>();
        public string SuccessMessage { get; set; } = string.Empty;

        private readonly IRPTTemplate m_Template = templateMangr;
        private readonly IDbLogger m_Log = logger;

        public void OnGet()
        {
            try
            {
                Templates = m_Template.GetAllTemplates();
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(User.Identity?.Name ?? "unknown", ex.ToString());
                throw;
            }
        }
    }
}
