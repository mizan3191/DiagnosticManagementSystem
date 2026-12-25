using Diagnostic.DataAccess;
using Diagnostic.Domain.Security;
using Diagnostic.Web.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace Diagnostic.Web.Pages.Security
{
    public class LoginModel(ISecurity security, IDbLogger logger) : PageModel
    {
        [BindProperty]
        public string Username { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        public string ErrorMessage { get; set; } = string.Empty;

        private readonly ISecurity m_Security = security;
        private readonly IDbLogger m_Log = logger;

        public IActionResult OnGet(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToPage("/Index");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
                {
                    ErrorMessage = "Username and password are required.";
                    return Page();
                }

                SEC_User? user = m_Security.Authenticate(Username.Trim(), Password);
                if (user == null)
                {
                    ErrorMessage = "Invalid username or password.";
                    return Page();
                }

                SEC_Role? role = m_Security.GetRole(user.RoleId);
                IList<string> permissions = m_Security.GetEffectivePermissionsForUser(user);
                ClaimsPrincipal principal = SecurityClaims.Build(user, role?.RoleName ?? string.Empty, permissions);

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    principal,
                    new AuthenticationProperties { IsPersistent = false, ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8) });

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);

                return RedirectToPage("/Index");
            }
            catch (Exception ex)
            {
                m_Log.CriticalEntry(Username ?? "unknown", ex.ToString());
                ErrorMessage = "Login failed. Please try again.";
                return Page();
            }
        }
    }
}
