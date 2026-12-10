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
    [ApiController]
    [Route("api/retention")]
    [RoleAuthorize("Admin", "Manager")]
    public class ApproveRetentionActionController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;
        private readonly MasterCRMDbContext _masterDb;
        private readonly ITenantClaimContext _claimContext;
        public ApproveRetentionActionController(ITenantDatabaseContextFactory tenantFactory, MasterCRMDbContext masterDb, ITenantClaimContext claimContext)
        {
            _tenantFactory = tenantFactory;
            _masterDb = masterDb;
            _claimContext = claimContext;
        }

        [HttpPost("actions/{id:int}/approve")]
        [RoleAuthorize("Admin")]
        public async Task<IActionResult> ApproveAction(int id)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);
            var entity = await tenantDb.BusinessActions.FindAsync(id);
            if (entity == null) return NotFound(new { message = $"Business action #{id} not found." });

            entity.ApprovedByUserId = _claimContext.UserId ?? 0;
            entity.ApprovedDate = DateTime.UtcNow;
            await tenantDb.SaveChangesAsync();

            string approverName = await _masterDb.AppUsers
                .AsNoTracking()
                .Where(u => u.UserId == entity.ApprovedByUserId)
                .Select(u => u.FullName)
                .FirstOrDefaultAsync() ?? "Admin";

            return Ok(new
            {
                entity.ActionId,
                entity.ApprovedByUserId,
                ApprovedByName = $"{approverName} ({entity.ApprovedDate:MMM dd})",
                Message = $"Action '{entity.Title}' approved by {approverName}."
            });
        }

    }
}
