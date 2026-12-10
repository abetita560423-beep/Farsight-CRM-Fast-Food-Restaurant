using Farsight.api.Attributes;
using Farsight.api.Common;
using Farsight.domain.entities;
using Farsight.infrastructure.services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Farsight.api.Controllers
{
    [ApiController]
    [Route("api/feedback")]
    public class UpdateFeedbackController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;

        public UpdateFeedbackController(ITenantDatabaseContextFactory tenantFactory)
        {
            _tenantFactory = tenantFactory;
        }

        [HttpPut("{id:int}")]
        [RoleAuthorize("Admin", "Manager")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateFeedbackStatusRequest request)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);
            var feedback = await tenantDb.CustomerFeedbacks.FindAsync(id);
            if (feedback == null) return NotFound(new { message = $"Feedback {id} not found." });

            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                feedback.Status = request.Status.Trim();
            }

            if (request.Rating.HasValue)
            {
                feedback.Rating = request.Rating.Value;
            }

            if (!string.IsNullOrWhiteSpace(request.Comments))
            {
                feedback.Comments = request.Comments.Trim();
            }

            await tenantDb.SaveChangesAsync();
            return Ok(feedback);
        }
    }
}
