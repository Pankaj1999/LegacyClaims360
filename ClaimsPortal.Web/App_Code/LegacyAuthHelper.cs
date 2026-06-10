using System;
using System.Security.Principal;
using System.Web;

namespace ClaimsPortal.Web.App_Code
{
    public static class LegacyAuthHelper
    {
        public static string ResolveUser(HttpContext context)
        {
            IPrincipal user = context.User;
            if (user == null || user.Identity == null || !user.Identity.IsAuthenticated)
            {
                return "UNKNOWN_USER";
            }

            string[] segments = user.Identity.Name.Split('\\');
            return segments.Length == 2 ? segments[1].ToUpperInvariant() : user.Identity.Name.ToUpperInvariant();
        }

        public static bool IsClaimsAdjuster(HttpContext context)
        {
            return context.User != null && context.User.IsInRole("CORP\\ClaimsAdjusters");
        }
    }
}
