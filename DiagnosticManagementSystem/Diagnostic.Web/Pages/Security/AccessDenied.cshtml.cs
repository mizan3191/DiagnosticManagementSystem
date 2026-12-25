using Diagnostic.Domain.Security;
using Microsoft.AspNetCore.Authorization;

namespace Diagnostic.Web.Pages.Security
{
    [Authorize]
    public class AccessDeniedModel : SecurityPage
    {
        public string ModuleName { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;

        public void OnGet(string? module)
        {
            ModuleName = SecurityModules.GetLabel(module);
            RoleName = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? string.Empty;
        }
    }
}
