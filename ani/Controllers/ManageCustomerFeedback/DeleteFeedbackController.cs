using Farsight.api.Attributes;
using Farsight.api.Common;
using Farsight.infrastructure.services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Farsight.api.Controllers
{
    [ApiController]
    [Route("api/feedback")]
    public class DeleteFeedbackController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;

        public DeleteFeedbackController(ITenantDatabaseContextFactory tenantFactory)
        {
            _tenantFactory = tenantFactory;
        }

        [HttpDelete("{id:int}")]
        [RoleAuthorize("Admin", "Manager")]
        public async Task<IActionResult> Delete(int id)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);
            var feedback = await tenantDb.CustomerFeedbacks.FindAsync(id);
            if (feedback == null) return NotFound(new { message = $"Feedback {id} not found." });

            tenantDb.CustomerFeedbacks.Remove(feedback);
            await tenantDb.SaveChangesAsync();

            return Ok(new { message = $"Feedback {id} deleted successfully." });
        }
    }
}
