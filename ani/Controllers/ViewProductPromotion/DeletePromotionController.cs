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
    public class DeletePromotionController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;
        public DeletePromotionController(ITenantDatabaseContextFactory tenantFactory)
        {
            _tenantFactory = tenantFactory;
        }

        [HttpDelete("promotions/{id:int}")]
        [RoleAuthorize("Admin")]
        public async Task<IActionResult> DeletePromotion(int id)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);
            var promo = await tenantDb.Promotions.FindAsync(id);
            if (promo == null) return NotFound(new { message = $"Promotion #{id} not found." });

            tenantDb.Promotions.Remove(promo);
            await tenantDb.SaveChangesAsync();
            return Ok(new { message = "Promotion deleted." });
        }
    }
}
