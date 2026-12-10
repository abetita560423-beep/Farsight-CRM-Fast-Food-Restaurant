using Farsight.api.Attributes;
using Farsight.api.Common;
using Farsight.domain.entities;
using Farsight.infrastructure.data;
using Farsight.infrastructure.services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Farsight.api.Controllers
{
    public class ReviewLoyaltyPointRequestDto
    {
        public string? ReviewNote { get; set; }
    }

    [ApiController]
    [Route("api/loyalty")]
    public class ApproveLoyaltyRequestController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;
        private readonly MasterCRMDbContext _masterDb;
        private readonly ITenantClaimContext _claimContext;

        public ApproveLoyaltyRequestController(
            ITenantDatabaseContextFactory tenantFactory,
            MasterCRMDbContext masterDb,
            ITenantClaimContext claimContext)
        {
            _tenantFactory = tenantFactory;
            _masterDb = masterDb;
            _claimContext = claimContext;
        }

        [HttpPost("requests/{id:int}/approve")]
        [RoleAuthorize("Admin")]
        public async Task<IActionResult> ApproveRequest(int id, [FromBody] ReviewLoyaltyPointRequestDto? body)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            int adminUserId = _claimContext.UserId ?? 0;
            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);

            await using var tx = await tenantDb.Database.BeginTransactionAsync();

            var req = await tenantDb.LoyaltyPointRequests
                .Include(r => r.Customer)
                .Include(r => r.Feedback)
                .FirstOrDefaultAsync(r => r.RequestId == id);

            if (req == null) return NotFound(new { message = $"Request #{id} not found." });
            if (!string.Equals(req.Status, "Pending", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { message = $"Request #{id} has already been {req.Status.ToLowerInvariant()}." });
            }

            if (req.Customer == null)
            {
                return BadRequest(new { message = "Customer linked to this request no longer exists." });
            }

            var requesterName = await _masterDb.AppUsers
                .AsNoTracking()
                .Where(u => u.UserId == req.RequestedByUserId && u.CompanyId == companyId)
                .Select(u => u.FullName)
                .FirstOrDefaultAsync() ?? $"User #{req.RequestedByUserId}";

            DateTime nowUtc = DateTime.UtcNow;
            req.Status = "Approved";
            req.ReviewedByUserId = adminUserId;
            req.ReviewedDate = nowUtc;
            req.ReviewNote = string.IsNullOrWhiteSpace(body?.ReviewNote) ? null : body!.ReviewNote!.Trim();

            req.Customer.LoyaltyPoints += req.Points;

            tenantDb.LoyaltyTransactions.Add(new LoyaltyTransaction
            {
                CustomerId = req.CustomerId,
                Points = req.Points,
                Type = "Bonus",
                Reason = req.Reason,
                RequestId = req.RequestId,
                CreatedByUserId = adminUserId,
                CreatedDate = nowUtc
            });

            string fbType = req.Feedback != null ? req.Feedback.FeedbackType : "Feedback";
            string fbDate = req.Feedback != null ? req.Feedback.CreatedAt.ToString("MMM dd, yyyy") : nowUtc.ToString("MMM dd, yyyy");
            string fbText = req.Feedback != null
                ? (!string.IsNullOrWhiteSpace(req.Feedback.Subject) ? req.Feedback.Subject : req.Feedback.Comments)
                : string.Empty;
            if (fbText.Length > 140) fbText = fbText.Substring(0, 140) + "...";

            tenantDb.BusinessActions.Add(new BusinessAction
            {
                ActionType = "BonusPoints",
                Title = $"Bonus Points ({req.Points} pts) - {req.Customer.CustomerName}",
                Reason = req.Reason,
                InsightSnapshot = $"{fbType} on {fbDate}: \"{fbText}\" — Requested by {requesterName}",
                TargetCustomerId = req.CustomerId,
                CreatedByUserId = req.RequestedByUserId,
                ApprovedByUserId = adminUserId,
                ApprovedDate = nowUtc,
                CreatedDate = nowUtc,
                Status = "Done"
            });

            await tenantDb.SaveChangesAsync();
            await tx.CommitAsync();

            return Ok(new
            {
                message = $"Approved +{req.Points} points for {req.Customer.CustomerName}."
            });
        }
    }
}
