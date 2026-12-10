using Farsight.api.Attributes;
using Farsight.api.Common;
using Farsight.infrastructure.services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Farsight.api.Controllers
{
    [ApiController]
    [Route("api/feedback")]
    public class GetFeedbackController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;

        public GetFeedbackController(ITenantDatabaseContextFactory tenantFactory)
        {
            _tenantFactory = tenantFactory;
        }

        [HttpGet]
        [RoleAuthorize("Admin", "Manager", "Staff")]
        public async Task<IActionResult> GetAll()
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);

            var feedbacks = await tenantDb.CustomerFeedbacks
                .AsNoTracking()
                .Include(f => f.Customer)
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();

            var branchMap = await tenantDb.Branches
                .AsNoTracking()
                .ToDictionaryAsync(b => b.BranchId, b => b.BranchName);

            var openRequestFeedbackIds = await tenantDb.LoyaltyPointRequests
                .AsNoTracking()
                .Where(r => r.Status == "Pending")
                .Select(r => r.FeedbackId)
                .Distinct()
                .ToListAsync();
            var openReqSet = openRequestFeedbackIds.ToHashSet();

            var missingBranchCustIds = feedbacks
                .Where(f => !f.BranchId.HasValue && f.CustomerId > 0)
                .Select(f => f.CustomerId)
                .Distinct()
                .ToList();

            var latestOrderBranchByCust = missingBranchCustIds.Count > 0
                ? await tenantDb.CustomerOrders
                    .AsNoTracking()
                    .Where(o => o.IsActive && o.BranchId.HasValue && missingBranchCustIds.Contains(o.CustomerId))
                    .GroupBy(o => o.CustomerId)
                    .Select(g => new
                    {
                        CustomerId = g.Key,
                        BranchId = g.OrderByDescending(x => x.OrderDate).Select(x => x.BranchId).FirstOrDefault()
                    })
                    .ToDictionaryAsync(x => x.CustomerId, x => x.BranchId)
                : new Dictionary<int, int?>();

            var result = feedbacks.Select(f =>
            {
                int? resolvedBranchId = f.BranchId;
                if (!resolvedBranchId.HasValue && latestOrderBranchByCust.TryGetValue(f.CustomerId, out var ordBranch))
                {
                    resolvedBranchId = ordBranch;
                }

                string branchName = resolvedBranchId.HasValue && branchMap.TryGetValue(resolvedBranchId.Value, out var bn)
                    ? bn
                    : "-";

                return new
                {
                    f.FeedbackId,
                    f.FeedbackCode,
                    f.CustomerId,
                    CustomerName = f.Customer != null ? f.Customer.CustomerName : string.Empty,
                    BranchId = resolvedBranchId,
                    BranchName = branchName,
                    f.FeedbackType,
                    f.Subject,
                    f.Comments,
                    f.Rating,
                    f.Status,
                    f.CreatedAt,
                    HasOpenLoyaltyRequest = openReqSet.Contains(f.FeedbackId)
                };
            }).ToList();

            return Ok(result);
        }
    }
}
