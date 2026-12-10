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
    public class BranchEmployeeAssignRequest
    {
        public int UserId { get; set; }
    }

    [ApiController]
    [Route("api/dashboard")]
    public class AssignBranchEmployeeController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;
        private readonly MasterCRMDbContext _masterDb;

        public AssignBranchEmployeeController(ITenantDatabaseContextFactory tenantFactory, MasterCRMDbContext masterDb)
        {
            _tenantFactory = tenantFactory;
            _masterDb = masterDb;
        }

        [HttpPut("branches/{id:int}/assign-employee")]
        [RoleAuthorize("Admin")]
        public async Task<IActionResult> AssignEmployeeToBranch(int id, [FromBody] BranchEmployeeAssignRequest request)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            if (request == null || request.UserId <= 0)
            {
                return BadRequest(new { message = "Valid employee selection is required." });
            }

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);
            var branch = await tenantDb.Branches.FirstOrDefaultAsync(b => b.BranchId == id);
            if (branch == null) return NotFound(new { message = "Branch not found." });

            var user = await _masterDb.AppUsers.FirstOrDefaultAsync(u =>
                u.UserId == request.UserId &&
                u.CompanyId == companyId &&
                (u.Role == "Manager" || u.Role == "Staff"));

            if (user == null)
            {
                return NotFound(new { message = "Employee not found in your company." });
            }

            int? previousBranchId = user.BranchId;
            user.BranchId = branch.BranchId;
            user.BranchName = branch.BranchName;
            await _masterDb.SaveChangesAsync();

            if (string.Equals(user.Role, "Manager", StringComparison.OrdinalIgnoreCase))
            {
                branch.ManagerName = user.FullName;

                if (previousBranchId.HasValue && previousBranchId.Value != branch.BranchId)
                {
                    var prevBranch = await tenantDb.Branches.FirstOrDefaultAsync(b => b.BranchId == previousBranchId.Value);
                    if (prevBranch != null && string.Equals(prevBranch.ManagerName, user.FullName, StringComparison.OrdinalIgnoreCase))
                    {
                        var otherManager = await _masterDb.AppUsers
                            .AsNoTracking()
                            .Where(u => u.CompanyId == companyId && u.BranchId == prevBranch.BranchId && u.Role == "Manager" && u.IsActive)
                            .Select(u => u.FullName)
                            .FirstOrDefaultAsync();
                        prevBranch.ManagerName = otherManager ?? "Unassigned";
                    }
                }

                await tenantDb.SaveChangesAsync();
            }

            return Ok(new { message = $"{user.FullName} assigned to {branch.BranchName}." });
        }
    }
}
