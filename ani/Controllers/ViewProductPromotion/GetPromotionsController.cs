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
    public class GetPromotionsController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;
        public GetPromotionsController(ITenantDatabaseContextFactory tenantFactory)
        {
            _tenantFactory = tenantFactory;
        }

        [HttpGet("promotions")]
        public async Task<IActionResult> GetPromotions([FromQuery] bool activeOnly = false)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);
            DateTime nowUtc = DateTime.UtcNow;

            var query = tenantDb.Promotions
                .AsNoTracking()
                .Include(p => p.Items)
                    .ThenInclude(pi => pi.Product)
                .AsQueryable();

            if (activeOnly)
            {
                query = query.Where(p => p.IsActive && p.StartDate <= nowUtc && p.EndDate >= nowUtc);
            }

            var promos = await query.OrderByDescending(p => p.CreatedAt).ToListAsync();
            var result = promos.Select(p => new
            {
                p.PromotionId,
                p.PromoCode,
                p.PromoName,
                BundledProducts = p.Items.Count > 0
                    ? string.Join(" + ", p.Items.Select(i => i.Product != null ? i.Product.ProductName : $"Product #{i.ProductId}"))
                    : p.BundledProducts,
                p.DiscountPercent,
                p.StartDate,
                p.EndDate,
                Active = p.IsActive,
                Status = GetRetentionWorkspaceController.ComputePromoStatus(p, nowUtc)
            }).ToList();

            return Ok(result);
        }

    }
}
