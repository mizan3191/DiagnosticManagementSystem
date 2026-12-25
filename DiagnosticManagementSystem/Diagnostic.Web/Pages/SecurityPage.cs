using Diagnostic.Web.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Diagnostic.Web.Pages
{
    /// <summary>
    /// Base class for all page models. Pages declare the module they belong to via
    /// <see cref="ModuleKey"/>; access is granted only when the signed-in user's role
    /// has that module permission (claims are refreshed from the DB on every request).
    /// </summary>
    public abstract class SecurityPage : PageModel
    {
        /// <summary>Module key (see SecurityModules) required to open the page. Empty = any signed-in user.</summary>
        protected virtual string ModuleKey => string.Empty;

        public bool CanAccess(string moduleKey)
        {
            return User.Identity?.IsAuthenticated == true
                && User.HasClaim(SecurityClaims.PermissionClaim, moduleKey);
        }

        public override void OnPageHandlerExecuting(PageHandlerExecutingContext context)
        {
            if (string.IsNullOrEmpty(ModuleKey)) return;

            if (User.Identity?.IsAuthenticated != true)
            {
                context.Result = new ChallengeResult();
                return;
            }

            if (!CanAccess(ModuleKey))
            {
                context.Result = new RedirectToPageResult("/Security/AccessDenied", new { module = ModuleKey });
            }
        }
    }
}
