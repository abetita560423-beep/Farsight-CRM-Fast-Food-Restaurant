using Farsight.api.Attributes;
using Farsight.api.Common;
using Farsight.infrastructure.services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Farsight.api.Controllers
{
    [ApiController]
    [Route("api/feedback")]
    public class GetFeedbackByIdController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;

        public GetFeedbackByIdController(ITenantDatabaseContextFactory tenantFactory)
        {
            _tenantFactory = tenantFactory;
        }

        [HttpGet("{id:int}")]
        [RoleAuthorize("Admin", "Manager", "Staff")]
        public async Task<IActionResult> GetById(int id)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);
            var feedback = await tenantDb.CustomerFeedbacks
                .AsNoTracking()
                .Include(f => f.Customer)
                .FirstOrDefaultAsync(f => f.FeedbackId == id);

            if (feedback == null) return NotFound(new { message = $"Feedback {id} not found." });

            return Ok(feedback);
        }
    }
}
