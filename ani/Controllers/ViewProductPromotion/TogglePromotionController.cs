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
    public class TogglePromotionController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;
        public TogglePromotionController(ITenantDatabaseContextFactory tenantFactory)
        {
            _tenantFactory = tenantFactory;
        }

        [HttpPost("promotions/{id:int}/toggle")]
        [RoleAuthorize("Admin")]
        public async Task<IActionResult> TogglePromotion(int id)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);
            var promo = await tenantDb.Promotions.FindAsync(id);
            if (promo == null) return NotFound(new { message = $"Promotion #{id} not found." });

            promo.IsActive = !promo.IsActive;
            await tenantDb.SaveChangesAsync();
            return Ok(new { promo.PromotionId, Active = promo.IsActive });
        }

    }
}
