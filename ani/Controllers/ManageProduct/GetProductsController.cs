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
    public class GetProductsController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;

        public GetProductsController(ITenantDatabaseContextFactory tenantFactory)
        {
            _tenantFactory = tenantFactory;
        }

        [HttpGet]
        [RoleAuthorize("Admin", "Manager", "Staff")]
        public async Task<IActionResult> GetAll()
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);
            DateTime nowUtc = DateTime.UtcNow;

            var products = await tenantDb.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .OrderBy(p => p.ProductId)
                .ToListAsync();

            var activePromos = await tenantDb.Promotions
                .AsNoTracking()
                .Include(p => p.Items)
                .Where(p => p.IsActive && p.StartDate <= nowUtc && p.EndDate >= nowUtc)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            var result = products.Select(p =>
            {
                var matching = activePromos
                    .Where(pr => pr.Items.Any(i => i.ProductId == p.ProductId))
                    .ToList();

                string activePromo = matching.Count > 0
                    ? string.Join(", ", matching.Select(pr => pr.PromoName))
                    : "-";

                string promoDetails = "-";
                if (matching.Count > 0)
                {
                    var top = matching[0];
                    if (top.DiscountPercent > 0m)
                    {
                        decimal discounted = Math.Round(p.UnitPrice * (1m - (top.DiscountPercent / 100m)), 2);
                        promoDetails = top.Items.Count > 1
                            ? $"{top.DiscountPercent:0.##}% off bundle"
                            : $"{top.DiscountPercent:0.##}% off (₱{discounted:N2})";
                    }
                }

                return new
                {
                    p.ProductId,
                    p.ProductCode,
                    p.ProductName,
                    p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.Name : "-",
                    p.UnitPrice,
                    ActivePromo = activePromo,
                    PromoDetails = promoDetails,
                    p.IsActive,
                    p.CreatedDate
                };
            }).ToList();

            return Ok(result);
        }
    }
}
