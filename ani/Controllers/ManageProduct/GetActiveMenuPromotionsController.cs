using Farsight.api.Attributes;
using Farsight.api.Common;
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
    [Route("api/products")]
    public class GetActiveMenuPromotionsController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;

        public GetActiveMenuPromotionsController(ITenantDatabaseContextFactory tenantFactory)
        {
            _tenantFactory = tenantFactory;
        }

        [HttpGet("active-promotions")]
        [RoleAuthorize("Admin", "Manager", "Staff")]
        public async Task<IActionResult> GetActiveMenuPromotions()
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);
            DateTime nowUtc = DateTime.UtcNow;

            var promos = await tenantDb.Promotions
                .AsNoTracking()
                .Include(p => p.Items)
                    .ThenInclude(pi => pi.Product)
                .Where(p => p.IsActive && p.StartDate <= nowUtc && p.EndDate >= nowUtc)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            var result = promos.Select(p => new
            {
                p.PromotionId,
                p.PromoCode,
                p.PromoName,
                ProductIds = p.Items.Select(i => i.ProductId).Distinct().ToList(),
                BundledProducts = p.Items.Count > 0
                    ? string.Join(" + ", p.Items.Select(i => i.Product != null ? i.Product.ProductName : $"Product #{i.ProductId}"))
                    : p.BundledProducts,
                p.DiscountPercent,
                p.StartDate,
                p.EndDate,
                Active = p.IsActive
            }).ToList();

            return Ok(result);
        }
    }
}
