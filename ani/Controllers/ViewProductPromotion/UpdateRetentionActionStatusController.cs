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
    public class UpdateBusinessActionStatusRequest
    {
        public string Status { get; set; } = string.Empty;
        public string? OutcomeNote { get; set; }
    }

    [ApiController]
    [Route("api/retention")]
    [RoleAuthorize("Admin", "Manager")]
    public class UpdateRetentionActionStatusController : ControllerBase
    {
        private static readonly HashSet<string> AllowedStatuses = new(StringComparer.OrdinalIgnoreCase)
        {
            "Planned",
            "Done",
            "Cancelled"
        };

        private readonly ITenantDatabaseContextFactory _tenantFactory;
        public UpdateRetentionActionStatusController(ITenantDatabaseContextFactory tenantFactory)
        {
            _tenantFactory = tenantFactory;
        }

        [HttpPut("actions/{id:int}/status")]
        public async Task<IActionResult> UpdateActionStatus(int id, [FromBody] UpdateBusinessActionStatusRequest request)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            string status = (request.Status ?? string.Empty).Trim();
            if (!AllowedStatuses.Contains(status))
            {
                return BadRequest(new { message = "Invalid status. Allowed: Planned, Done, Cancelled." });
            }

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);
            var entity = await tenantDb.BusinessActions.FindAsync(id);
            if (entity == null) return NotFound(new { message = $"Business action #{id} not found." });

            entity.Status = status;
            entity.OutcomeNote = string.IsNullOrWhiteSpace(request.OutcomeNote) ? null : request.OutcomeNote.Trim();
            await tenantDb.SaveChangesAsync();

            return Ok(new
            {
                entity.ActionId,
                entity.Status,
                OutcomeNote = entity.OutcomeNote ?? string.Empty
            });
        }

    }
}
