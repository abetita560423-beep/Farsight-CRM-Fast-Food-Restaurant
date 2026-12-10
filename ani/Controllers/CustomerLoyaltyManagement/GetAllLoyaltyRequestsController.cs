using Farsight.api.Attributes;
using Farsight.api.Common;
using Farsight.infrastructure.data;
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
    public class GetAllLoyaltyRequestsController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;
        private readonly MasterCRMDbContext _masterDb;

        public GetAllLoyaltyRequestsController(
            ITenantDatabaseContextFactory tenantFactory,
            MasterCRMDbContext masterDb)
        {
            _tenantFactory = tenantFactory;
            _masterDb = masterDb;
        }

        [HttpGet("requests")]
        [RoleAuthorize("Admin")]
        public async Task<IActionResult> GetAllRequests()
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);

            var branchMap = await tenantDb.Branches
                .AsNoTracking()
                .ToDictionaryAsync(b => b.BranchId, b => b.BranchName);

            var userMap = await _masterDb.AppUsers
                .AsNoTracking()
                .Where(u => u.CompanyId == companyId)
                .ToDictionaryAsync(u => u.UserId, u => u.FullName);

            var rows = await tenantDb.LoyaltyPointRequests
                .AsNoTracking()
                .Include(r => r.Customer)
                .Include(r => r.Feedback)
                .OrderByDescending(r => r.Status == "Pending")
                .ThenByDescending(r => r.CreatedDate)
                .ToListAsync();

            var result = rows.Select(r => new
            {
                r.RequestId,
                r.CustomerId,
                CustomerName = r.Customer != null ? r.Customer.CustomerName : $"Customer #{r.CustomerId}",
                r.FeedbackId,
                FeedbackType = r.Feedback != null ? r.Feedback.FeedbackType : "-",
                FeedbackSubject = r.Feedback != null ? r.Feedback.Subject : string.Empty,
                FeedbackMessage = r.Feedback != null ? r.Feedback.Comments : string.Empty,
                r.BranchId,
                BranchName = branchMap.TryGetValue(r.BranchId, out var bn) ? bn : $"Branch #{r.BranchId}",
                r.RequestedByUserId,
                RequestedByName = userMap.TryGetValue(r.RequestedByUserId, out var un) ? un : $"User #{r.RequestedByUserId}",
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
