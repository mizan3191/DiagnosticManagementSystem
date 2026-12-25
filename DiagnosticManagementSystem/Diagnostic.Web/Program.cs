using Diagnostic.DataAccess;
using Diagnostic.Domain.Security;
using Diagnostic.Web.DependencyInjection;
using Diagnostic.Web.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// EF Core — SQL Server
builder.Services.AddDbContext<DiagnosticDbConModel>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// App Services
builder.Services.AddDataAccessServices();
builder.Services.AddWebServices();

// Cookie Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
    {
        options.LoginPath = "/Security/Login";
        options.AccessDeniedPath = "/Security/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;

        // Re-check the user, role and permissions from the DB on every request so that
        // deactivating a user or changing a role's permissions takes effect immediately.
        options.Events = new CookieAuthenticationEvents
        {
            OnValidatePrincipal = async ctx =>
            {
                var security = ctx.HttpContext.RequestServices.GetRequiredService<ISecurity>();
                string? idClaim = ctx.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);

                if (!int.TryParse(idClaim, out int userId))
                {
                    ctx.RejectPrincipal();
                    await ctx.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                    return;
                }

                SEC_User? user = security.GetUser(userId);
                SEC_Role? role = user != null ? security.GetRole(user.RoleId) : null;

                if (user == null || !user.IsActive || role == null || !role.IsActive)
                {
                    ctx.RejectPrincipal();
                    await ctx.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                    return;
                }

                IList<string> permissions = security.GetEffectivePermissionsForUser(user);
                string stamp = SecurityClaims.BuildStamp(user, permissions);

                if (ctx.Principal?.FindFirstValue(SecurityClaims.StampClaim) != stamp)
                {
                    ctx.ReplacePrincipal(SecurityClaims.Build(user, role.RoleName, permissions));
                    ctx.ShouldRenew = true;
                }
            }
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();

app.Run();
