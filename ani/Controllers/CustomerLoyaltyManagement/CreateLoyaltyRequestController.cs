using Farsight.api.Attributes;
using Farsight.api.Common;
using Farsight.domain.entities;
using Farsight.infrastructure.services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Farsight.api.Controllers
{
    public class CreateLoyaltyPointRequestDto
    {
        public int FeedbackId { get; set; }
        public int Points { get; set; }
        public string Reason { get; set; } = string.Empty;
    }

    [ApiController]
    [Route("api/loyalty")]
    public class CreateLoyaltyRequestController : ControllerBase
    {
        public const int MaxPointsPerRequest = 100;
        public const int MinReasonLength = 15;

        private readonly ITenantDatabaseContextFactory _tenantFactory;
        private readonly ITenantClaimContext _claimContext;

        public CreateLoyaltyRequestController(
            ITenantDatabaseContextFactory tenantFactory,
            ITenantClaimContext claimContext)
        {
            _tenantFactory = tenantFactory;
            _claimContext = claimContext;
        }

        [HttpPost("requests")]
        [RoleAuthorize("Manager")]
        public async Task<IActionResult> CreateRequest([FromBody] CreateLoyaltyPointRequestDto request)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            int managerUserId = _claimContext.UserId ?? 0;
            int? managerBranchId = _claimContext.BranchId;
            if (managerUserId <= 0 || !managerBranchId.HasValue || managerBranchId.Value <= 0)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "Manager branch assignment is required to submit a loyalty point request." });
            }

            if (request == null || request.FeedbackId <= 0)
            {
                return BadRequest(new { message = "A valid feedback item must be selected." });
            }

            if (request.Points < 1 || request.Points > MaxPointsPerRequest)
            {
                return BadRequest(new { message = $"Points must be between 1 and {MaxPointsPerRequest} per request." });
            }

            string cleanReason = (request.Reason ?? string.Empty).Trim();
            if (cleanReason.Length < MinReasonLength)
            {
                return BadRequest(new { message = $"Reason is required and must be at least {MinReasonLength} characters." });
            }

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);

            var feedback = await tenantDb.CustomerFeedbacks
                .AsNoTracking()
                .Include(f => f.Customer)
                .FirstOrDefaultAsync(f => f.FeedbackId == request.FeedbackId);

            if (feedback == null)
            {
                return NotFound(new { message = "Selected feedback item was not found." });
            }

            if (feedback.CustomerId <= 0 || feedback.Customer == null)
            {
                return BadRequest(new { message = "The selected feedback does not have an existing customer." });
            }

            int? effectiveBranchId = feedback.BranchId;
            if (!effectiveBranchId.HasValue)
            {
                effectiveBranchId = await tenantDb.CustomerOrders
                    .AsNoTracking()
                    .Where(o => o.IsActive && o.CustomerId == feedback.CustomerId && o.BranchId.HasValue)
                    .OrderByDescending(o => o.OrderDate)
                    .Select(o => o.BranchId)
                    .FirstOrDefaultAsync();
            }

            if (effectiveBranchId.HasValue && effectiveBranchId.Value != managerBranchId.Value)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "You can only request loyalty points for feedback from your own branch." });
            }

            bool hasOpenRequest = await tenantDb.LoyaltyPointRequests
                .AnyAsync(r => r.FeedbackId == feedback.FeedbackId && r.Status == "Pending");
            if (hasOpenRequest)
            {
                return Conflict(new { message = "There is already a pending loyalty point request for this feedback item." });
            }

            var entity = new LoyaltyPointRequest
            {
                CustomerId = feedback.CustomerId,
                FeedbackId = feedback.FeedbackId,
                BranchId = managerBranchId.Value,
                RequestedByUserId = managerUserId,
                Points = request.Points,
                Reason = cleanReason,
                Status = "Pending",
                CreatedDate = DateTime.UtcNow
            };

            tenantDb.LoyaltyPointRequests.Add(entity);
            await tenantDb.SaveChangesAsync();

            return Created($"/api/loyalty/requests/{entity.RequestId}", new
            {
                entity.RequestId,
                entity.CustomerId,
                entity.FeedbackId,
                entity.BranchId,
                entity.Points,
                entity.Reason,
                entity.Status,
                entity.CreatedDate
            });
        }
    }
}
