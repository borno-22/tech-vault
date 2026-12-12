using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace TechVault.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class CustomAuthorizeAttribute : Attribute, IAuthorizationFilter
    {
        private readonly string[] _roles;

        public CustomAuthorizeAttribute(params string[] roles)
        {
            _roles = roles;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var httpContext = context.HttpContext;
            var isAuthenticated = httpContext.User.Identity?.IsAuthenticated == true;

            if (!isAuthenticated)
            {
                string? returnUrl;
                if (HttpMethods.IsGet(httpContext.Request.Method))
                {
                    returnUrl = httpContext.Request.Path + httpContext.Request.QueryString;
                }
                else
                {
                    // Avoid redirecting POST actions back to a POST-only URL (which causes 405 on Login redirect)
                    var formReturnUrl = httpContext.Request.HasFormContentType
                        ? httpContext.Request.Form["returnUrl"].ToString()
                        : null;
                    returnUrl = !string.IsNullOrWhiteSpace(formReturnUrl) ? formReturnUrl : "/";
                }

                context.Result = new RedirectToActionResult(
                    "Login",
                    "Account",
                    new { returnUrl });
                return;
            }

            // If specific roles are required, check Session first, then fall back to Cookie Claims (Module 10)
            if (_roles.Length > 0)
            {
                var role = httpContext.Session.GetString("UserRole");

                if (string.IsNullOrEmpty(role))
                {
                    role = httpContext.User.FindFirstValue(ClaimTypes.Role);
                    if (!string.IsNullOrEmpty(role))
                    {
                        httpContext.Session.SetString("UserRole", role);
                    }
                }

                bool hasRole = !string.IsNullOrEmpty(role) &&
                               _roles.Any(r => string.Equals(r, role, StringComparison.OrdinalIgnoreCase));

                if (!hasRole)
                {
                    context.Result = new RedirectToActionResult("AccessDenied", "Account", null);
                    return;
                }
            }
        }
    }
}