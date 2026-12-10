using Farsight.api.Attributes;
using Farsight.api.Common;
using Farsight.infrastructure.services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Farsight.api.Controllers
{
    [ApiController]
    [Route("api/loyalty")]
    public class GetMyLoyaltyRequestsController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;
        private readonly ITenantClaimContext _claimContext;

        public GetMyLoyaltyRequestsController(
            ITenantDatabaseContextFactory tenantFactory,
            ITenantClaimContext claimContext)
        {
            _tenantFactory = tenantFactory;
            _claimContext = claimContext;
        }

        [HttpGet("requests/mine")]
        [RoleAuthorize("Manager")]
        public async Task<IActionResult> GetMyRequests()
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            int managerUserId = _claimContext.UserId ?? 0;
            if (managerUserId <= 0)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "Authenticated user claim is missing." });
            }

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);

            var branchMap = await tenantDb.Branches
                .AsNoTracking()
                .ToDictionaryAsync(b => b.BranchId, b => b.BranchName);

            var rows = await tenantDb.LoyaltyPointRequests
                .AsNoTracking()
                .Include(r => r.Customer)
                .Include(r => r.Feedback)
                .Where(r => r.RequestedByUserId == managerUserId)
                .OrderByDescending(r => r.CreatedDate)
                .ToListAsync();

            var result = rows.Select(r => new
            {
                r.RequestId,
                r.CustomerId,
                CustomerName = r.Customer != null ? r.Customer.CustomerName : $"Customer #{r.CustomerId}",
                r.FeedbackId,
                FeedbackType = r.Feedback != null ? r.Feedback.FeedbackType : "-",
                FeedbackSubject = r.Feedback != null ? r.Feedback.Subject : string.Empty,
                r.BranchId,
                BranchName = branchMap.TryGetValue(r.BranchId, out var bn) ? bn : $"Branch #{r.BranchId}",
                r.RequestedByUserId,
                r.Points,
                r.Reason,
                r.Status,
                ReviewNote = r.ReviewNote ?? string.Empty,
                r.CreatedDate,
                CreatedDateText = r.CreatedDate.ToString("MMM dd, yyyy"),
                r.ReviewedDate
            }).ToList();

            return Ok(result);
        }
    }
}
