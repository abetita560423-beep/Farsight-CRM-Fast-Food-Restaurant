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
    [Route("api/dashboard")]
    public class ToggleBranchStatusController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;

        public ToggleBranchStatusController(ITenantDatabaseContextFactory tenantFactory)
        {
            _tenantFactory = tenantFactory;
        }

        [HttpPut("branches/{id:int}/toggle-status")]
        [RoleAuthorize("Admin")]
        public async Task<IActionResult> ToggleBranchStatus(int id)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);
            var branch = await tenantDb.Branches.FirstOrDefaultAsync(b => b.BranchId == id);
            if (branch == null) return NotFound(new { message = "Branch not found." });

            branch.IsActive = !branch.IsActive;
            await tenantDb.SaveChangesAsync();

            return Ok(new { branch.BranchId, Active = branch.IsActive });
        }
    }
}
