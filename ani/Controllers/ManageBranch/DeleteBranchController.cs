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
    [Route("api/dashboard")]
    public class DeleteBranchController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;
        private readonly MasterCRMDbContext _masterDb;

        public DeleteBranchController(ITenantDatabaseContextFactory tenantFactory, MasterCRMDbContext masterDb)
        {
            _tenantFactory = tenantFactory;
            _masterDb = masterDb;
        }

        [HttpDelete("branches/{id:int}")]
        [RoleAuthorize("Admin")]
        public async Task<IActionResult> DeleteBranch(int id)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);
            var branch = await tenantDb.Branches.FirstOrDefaultAsync(b => b.BranchId == id);
            if (branch == null) return NotFound(new { message = "Branch not found." });

            bool hasOrders = await tenantDb.CustomerOrders.AnyAsync(o => o.BranchId == id);
            if (hasOrders)
            {
                return BadRequest(new { message = $"Cannot delete '{branch.BranchName}' because it has existing order history. Use Deactivate instead." });
            }

            var assignedUsers = await _masterDb.AppUsers
                .Where(u => u.CompanyId == companyId && u.BranchId == id)
                .ToListAsync();
            foreach (var u in assignedUsers)
            {
                u.BranchId = null;
                u.BranchName = null;
            }
            if (assignedUsers.Count > 0)
            {
                await _masterDb.SaveChangesAsync();
            }

            tenantDb.Branches.Remove(branch);
            await tenantDb.SaveChangesAsync();
            return Ok(new { message = $"Branch '{branch.BranchName}' deleted." });
        }
    }
}
