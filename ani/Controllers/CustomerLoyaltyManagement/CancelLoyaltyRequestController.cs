using Farsight.api.Attributes;
using Farsight.api.Common;
using Farsight.infrastructure.services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace Farsight.api.Controllers
{
    [ApiController]
    [Route("api/loyalty")]
    public class CancelLoyaltyRequestController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;
        private readonly ITenantClaimContext _claimContext;

        public CancelLoyaltyRequestController(
            ITenantDatabaseContextFactory tenantFactory,
            ITenantClaimContext claimContext)
        {
            _tenantFactory = tenantFactory;
            _claimContext = claimContext;
        }

        [HttpDelete("requests/{id:int}")]
        [RoleAuthorize("Manager")]
        public async Task<IActionResult> CancelMyRequest(int id)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            int managerUserId = _claimContext.UserId ?? 0;
            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);

            var req = await tenantDb.LoyaltyPointRequests.FindAsync(id);
            if (req == null) return NotFound(new { message = $"Request #{id} not found." });

            if (req.RequestedByUserId != managerUserId)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "You can only cancel your own loyalty point requests." });
            }

            if (!string.Equals(req.Status, "Pending", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { message = "Only pending requests can be cancelled." });
            }

            tenantDb.LoyaltyPointRequests.Remove(req);
            await tenantDb.SaveChangesAsync();

            return Ok(new { message = "Request cancelled." });
        }
    }
}
