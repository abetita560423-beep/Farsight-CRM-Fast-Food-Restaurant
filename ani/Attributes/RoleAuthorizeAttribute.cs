using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Linq;
using System.Security.Claims;

namespace Farsight.api.Attributes
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class RoleAuthorizeAttribute : Attribute, IAuthorizationFilter
    {
        private readonly string[] _allowedRoles;

        public RoleAuthorizeAttribute(params string[] allowedRoles)
        {
            _allowedRoles = allowedRoles;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var user = context.HttpContext.User;
            if (user?.Identity?.IsAuthenticated != true)
            {
                context.Result = new ObjectResult(new { message = "Unauthorized: Valid authentication token is required." })
                {
                    StatusCode = StatusCodes.Status401Unauthorized
                };
                return;
            }

            var roleClaim = user.FindFirst("Role")?.Value ?? user.FindFirst(ClaimTypes.Role)?.Value;
            if (string.IsNullOrWhiteSpace(roleClaim))
            {
                context.Result = new ObjectResult(new { message = "Forbidden: Missing Role claim in token." })
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
                return;
            }

            var hasRole = _allowedRoles.Any(r => string.Equals(r, roleClaim, StringComparison.OrdinalIgnoreCase));
            if (!hasRole)
            {
                context.Result = new ObjectResult(new
                {
                    message = $"Forbidden: Role '{roleClaim}' is not authorized. Allowed roles: {string.Join(", ", _allowedRoles)}"
                })
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
            }
        }
    }
}
