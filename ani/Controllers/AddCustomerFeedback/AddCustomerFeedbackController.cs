using Farsight.api.Attributes;
using Farsight.api.Common;
using Farsight.domain.entities;
using Farsight.infrastructure.services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace Farsight.api.Controllers
{
    [ApiController]
    [Route("api/feedback")]
    public class AddCustomerFeedbackController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;
        private readonly ITenantClaimContext _claimContext;

        public AddCustomerFeedbackController(
            ITenantDatabaseContextFactory tenantFactory,
            ITenantClaimContext claimContext)
        {
            _tenantFactory = tenantFactory;
            _claimContext = claimContext;
        }

        [HttpPost]
        [RoleAuthorize("Admin", "Staff")]
        public async Task<IActionResult> Create([FromBody] CreateFeedbackRequest request)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            if (string.IsNullOrWhiteSpace(request.Subject))
            {
                return BadRequest(new { message = "Subject is required." });
            }

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);

            int fbCount = await tenantDb.CustomerFeedbacks.CountAsync();
            int fbSuffix = fbCount + 1;
            string feedbackCode = $"FB-{fbSuffix:D5}";
            while (await tenantDb.CustomerFeedbacks.AnyAsync(f => f.FeedbackCode == feedbackCode))
            {
                fbSuffix++;
                feedbackCode = $"FB-{fbSuffix:D5}";
            }

            var customerExists = await tenantDb.Customers.AnyAsync(c => c.CustomerId == request.CustomerId);
            if (!customerExists)
            {
                return BadRequest(new { message = $"Customer {request.CustomerId} not found in this tenant." });
            }

            var feedback = new CustomerFeedback
            {
                FeedbackCode = feedbackCode,
                CustomerId = request.CustomerId,
                BranchId = _claimContext.BranchId,
                FeedbackType = string.IsNullOrWhiteSpace(request.FeedbackType) ? "Feedback" : request.FeedbackType.Trim(),
                Subject = request.Subject.Trim(),
                Comments = request.Comments?.Trim() ?? string.Empty,
                Rating = request.Rating,
                Status = "Open",
                CreatedAt = DateTime.UtcNow
            };

            tenantDb.CustomerFeedbacks.Add(feedback);
            await tenantDb.SaveChangesAsync();

            return Created($"/api/feedback/{feedback.FeedbackId}", feedback);
        }
    }
}
