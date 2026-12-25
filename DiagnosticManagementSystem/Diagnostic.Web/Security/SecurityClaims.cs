using Diagnostic.Domain.Security;
using System.Security.Claims;

namespace Diagnostic.Web.Security
{
    /// <summary>
    /// Builds the cookie principal for a signed-in user: identity, role, full name,
    /// one "perm" claim per allowed module and a stamp used to detect role/permission changes.
    /// </summary>
    public static class SecurityClaims
    {
        public const string PermissionClaim = "perm";
        public const string FullNameClaim = "fullname";
        public const string RoleIdClaim = "roleid";
        public const string DoctorIdClaim = "doctorid";
        public const string StampClaim = "stamp";

        public static string BuildStamp(SEC_User user, IEnumerable<string> permissions)
        {
            string perms = string.Join(",", permissions.Distinct().OrderBy(p => p, StringComparer.OrdinalIgnoreCase));
            return $"{user.RoleId}|{user.DoctorId}|{user.UserName}|{perms}";
        }

        public static ClaimsPrincipal Build(SEC_User user, string roleName, IEnumerable<string> permissions)
        {
            var perms = permissions.Distinct().ToList();

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.UserName),
                new(ClaimTypes.Role, string.IsNullOrWhiteSpace(roleName) ? "User" : roleName),
                new(FullNameClaim, string.IsNullOrWhiteSpace(user.FullName) ? user.UserName : user.FullName),
                new(RoleIdClaim, user.RoleId.ToString()),
                new(StampClaim, BuildStamp(user, perms))
            };

            // Doctor-linked logins only see their own appointments / patients
            if (user.DoctorId.HasValue && user.DoctorId.Value > 0)
                claims.Add(new Claim(DoctorIdClaim, user.DoctorId.Value.ToString()));

            claims.AddRange(perms.Select(p => new Claim(PermissionClaim, p)));

            var identity = new ClaimsIdentity(claims, "Cookies");
            return new ClaimsPrincipal(identity);
        }
    }
}
