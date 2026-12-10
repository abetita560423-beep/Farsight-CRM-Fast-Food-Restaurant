using Farsight.api.Attributes;
using Farsight.api.Common;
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
    [ApiController]
    [Route("api/dashboard")]
    public class UnassignBranchEmployeeController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;
        private readonly MasterCRMDbContext _masterDb;

        public UnassignBranchEmployeeController(ITenantDatabaseContextFactory tenantFactory, MasterCRMDbContext masterDb)
        {
            _tenantFactory = tenantFactory;
            _masterDb = masterDb;
        }

        [HttpPut("branches/{id:int}/unassign-employee")]
        [RoleAuthorize("Admin")]
        public async Task<IActionResult> UnassignEmployeeFromBranch(int id, [FromBody] BranchEmployeeAssignRequest request)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            if (request == null || request.UserId <= 0)
            {
                return BadRequest(new { message = "Valid employee selection is required." });
            }

            var user = await _masterDb.AppUsers.FirstOrDefaultAsync(u =>
                u.UserId == request.UserId &&
                u.CompanyId == companyId &&
                u.BranchId == id);

            if (user == null)
            {
                return NotFound(new { message = "Employee is not assigned to this branch." });
            }

            user.BranchId = null;
            user.BranchName = null;
            await _masterDb.SaveChangesAsync();

            if (string.Equals(user.Role, "Manager", StringComparison.OrdinalIgnoreCase))
            {
                await using var tenantDb = await _tenantFactory.CreateAsync(companyId);
                var branch = await tenantDb.Branches.FirstOrDefaultAsync(b => b.BranchId == id);
                if (branch != null && string.Equals(branch.ManagerName, user.FullName, StringComparison.OrdinalIgnoreCase))
                {
                    var otherManager = await _masterDb.AppUsers
                        .AsNoTracking()
                        .Where(u => u.CompanyId == companyId && u.BranchId == id && u.Role == "Manager" && u.IsActive)
                        .Select(u => u.FullName)
                        .FirstOrDefaultAsync();
                    branch.ManagerName = otherManager ?? "Unassigned";
                    await tenantDb.SaveChangesAsync();
                }
            }

            return Ok(new { message = $"{user.FullName} unassigned from branch." });
        }
    }
}
