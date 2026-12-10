using Farsight.api.Attributes;
using Farsight.api.Common;
using Farsight.domain.entities;
using Farsight.infrastructure.data;
using Farsight.infrastructure.services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Farsight.api.Controllers
{
    public class BranchBulkAssignRequest
    {
        public List<int> UserIds { get; set; } = new List<int>();
    }

    [ApiController]
    [Route("api/dashboard")]
    public class AssignBranchEmployeesController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;
        private readonly MasterCRMDbContext _masterDb;

        public AssignBranchEmployeesController(ITenantDatabaseContextFactory tenantFactory, MasterCRMDbContext masterDb)
        {
            _tenantFactory = tenantFactory;
            _masterDb = masterDb;
        }

        [HttpPut("branches/{id:int}/assign-employees")]
        [RoleAuthorize("Admin")]
        public async Task<IActionResult> AssignEmployeesToBranch(int id, [FromBody] BranchBulkAssignRequest request)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            var userIds = (request?.UserIds ?? new List<int>()).Where(x => x > 0).Distinct().ToList();
            if (userIds.Count == 0)
            {
                return BadRequest(new { message = "Select at least one employee to assign." });
            }

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);
            var branch = await tenantDb.Branches.FirstOrDefaultAsync(b => b.BranchId == id);
            if (branch == null) return NotFound(new { message = "Branch not found." });

            var users = await _masterDb.AppUsers
                .Where(u => userIds.Contains(u.UserId) && u.CompanyId == companyId && (u.Role == "Manager" || u.Role == "Staff"))
                .ToListAsync();

            if (users.Count == 0)
            {
                return NotFound(new { message = "No matching employees found in your company." });
            }

            var prevBranchIdsToSync = new HashSet<int>();
            AppUser? assignedManager = null;

            foreach (var user in users)
            {
                if (user.BranchId.HasValue && user.BranchId.Value != branch.BranchId &&
                    string.Equals(user.Role, "Manager", StringComparison.OrdinalIgnoreCase))
                {
                    prevBranchIdsToSync.Add(user.BranchId.Value);
                }

                user.BranchId = branch.BranchId;
                user.BranchName = branch.BranchName;

                if (string.Equals(user.Role, "Manager", StringComparison.OrdinalIgnoreCase))
                {
                    assignedManager = user;
                }
            }

            await _masterDb.SaveChangesAsync();

            if (assignedManager != null)
            {
                branch.ManagerName = assignedManager.FullName;

                foreach (int prevId in prevBranchIdsToSync)
                {
                    var prevBranch = await tenantDb.Branches.FirstOrDefaultAsync(b => b.BranchId == prevId);
                    if (prevBranch != null)
                    {
                        var otherMgr = await _masterDb.AppUsers
                            .AsNoTracking()
                            .Where(u => u.CompanyId == companyId && u.BranchId == prevId && u.Role == "Manager" && u.IsActive)
                            .Select(u => u.FullName)
                            .FirstOrDefaultAsync();
                        prevBranch.ManagerName = otherMgr ?? "Unassigned";
                    }
                }

                await tenantDb.SaveChangesAsync();
            }

            string word = users.Count == 1 ? "employee" : "employees";
            return Ok(new
            {
                AssignedCount = users.Count,
                Message = $"{users.Count} {word} assigned to {branch.BranchName}"
            });
        }
    }
}
