using System;
using Farsight.infrastructure.services;
using Microsoft.AspNetCore.Http;

namespace Farsight.api.Services
{
    public class HttpTenantClaimContext : ITenantClaimContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public HttpTenantClaimContext(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public bool IsAuthenticated =>
            _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated == true;

        public int? UserId
        {
            get
            {
                var raw = _httpContextAccessor.HttpContext?.User?.FindFirst("UserId")?.Value;
                return int.TryParse(raw, out var id) && id > 0 ? id : null;
            }
        }

        public string? Role =>
            _httpContextAccessor.HttpContext?.User?.FindFirst("Role")?.Value;

        public int? CompanyId
        {
            get
            {
                var raw = _httpContextAccessor.HttpContext?.User?.FindFirst("CompanyId")?.Value;
                return int.TryParse(raw, out var id) && id > 0 ? id : null;
            }
        }

        public int? BranchId
        {
            get
            {
                var raw = _httpContextAccessor.HttpContext?.User?.FindFirst("BranchId")?.Value;
                return int.TryParse(raw, out var id) && id > 0 ? id : null;
            }
        }
    }
}
