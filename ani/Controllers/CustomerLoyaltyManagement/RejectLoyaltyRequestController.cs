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
    public class RejectLoyaltyRequestController : ControllerBase
    {
        public const int MinRejectNoteLength = 10;

        private readonly ITenantDatabaseContextFactory _tenantFactory;
        private readonly ITenantClaimContext _claimContext;

        public RejectLoyaltyRequestController(
            ITenantDatabaseContextFactory tenantFactory,
            ITenantClaimContext claimContext)
        {
            _tenantFactory = tenantFactory;
            _claimContext = claimContext;
        }

        [HttpPost("requests/{id:int}/reject")]
        [RoleAuthorize("Admin")]
        public async Task<IActionResult> RejectRequest(int id, [FromBody] ReviewLoyaltyPointRequestDto? body)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            string note = (body?.ReviewNote ?? string.Empty).Trim();
            if (note.Length < MinRejectNoteLength)
            {
                return BadRequest(new { message = $"Review note is required and must be at least {MinRejectNoteLength} characters." });
            }

            int adminUserId = _claimContext.UserId ?? 0;
            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);

            var req = await tenantDb.LoyaltyPointRequests.FindAsync(id);
            if (req == null) return NotFound(new { message = $"Request #{id} not found." });
            if (!string.Equals(req.Status, "Pending", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { message = $"Request #{id} has already been {req.Status.ToLowerInvariant()}." });
            }

            req.Status = "Rejected";
            req.ReviewedByUserId = adminUserId;
            req.ReviewedDate = DateTime.UtcNow;
            req.ReviewNote = note;

            await tenantDb.SaveChangesAsync();

            return Ok(new { message = "Request rejected." });
        }
    }
}
