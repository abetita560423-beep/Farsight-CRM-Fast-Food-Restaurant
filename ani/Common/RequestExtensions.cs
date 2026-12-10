using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Farsight.api.Common
{
    public static class RequestExtensions
    {
        public static string? GetRoleHeader(this HttpRequest request)
        {
            var user = request.HttpContext.User;
            if (user?.Identity?.IsAuthenticated != true) return null;
            return user.FindFirst("Role")?.Value ?? user.FindFirst(ClaimTypes.Role)?.Value;
        }

        public static int? GetUserIdClaim(this HttpRequest request)
        {
            var user = request.HttpContext.User;
            if (user?.Identity?.IsAuthenticated != true) return null;
            var raw = user.FindFirst("UserId")?.Value ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(raw, out var id) && id > 0 ? id : null;
        }

        public static int? GetCompanyIdHeader(this HttpRequest request)
        {
            var user = request.HttpContext.User;
            if (user?.Identity?.IsAuthenticated != true) return null;
            var raw = user.FindFirst("CompanyId")?.Value;
            return int.TryParse(raw, out var companyId) && companyId > 0 ? companyId : null;
        }

        public static (bool isValid, int companyId, string? error) TryGetCompanyId(this HttpRequest request)
        {
            var companyId = request.GetCompanyIdHeader();
            if (!companyId.HasValue || companyId.Value <= 0)
            {
                return (false, 0, "Missing or invalid CompanyId token claim.");
            }
            return (true, companyId.Value, null);
        }
    }
}
