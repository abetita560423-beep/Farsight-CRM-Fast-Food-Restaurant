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
    public class UpdatePromotionRequest
    {
        public string PromoName { get; set; } = string.Empty;
        public List<int>? ProductIds { get; set; }
        public decimal? DiscountPercent { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    [ApiController]
    [Route("api/retention")]
    [RoleAuthorize("Admin", "Manager")]
    public class UpdatePromotionController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;
        public UpdatePromotionController(ITenantDatabaseContextFactory tenantFactory)
        {
            _tenantFactory = tenantFactory;
        }

        [HttpPut("promotions/{id:int}")]
        [RoleAuthorize("Admin")]
        public async Task<IActionResult> UpdatePromotion(int id, [FromBody] UpdatePromotionRequest request)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            string promoName = (request.PromoName ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(promoName))
            {
                return BadRequest(new { message = "Promotion name is required." });
            }

            var productIds = request.ProductIds?.Where(pid => pid > 0).Distinct().ToList() ?? new List<int>();
            if (productIds.Count == 0)
            {
                return BadRequest(new { message = "Select at least one menu product for this promotion." });
            }

            decimal discountPercent = request.DiscountPercent ?? 0m;
            if (discountPercent <= 0m || discountPercent > 100m)
            {
                return BadRequest(new { message = "Discount percent must be between 1 and 100." });
            }

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);
            var promo = await tenantDb.Promotions
                .Include(p => p.Items)
                .FirstOrDefaultAsync(p => p.PromotionId == id);

            if (promo == null) return NotFound(new { message = $"Promotion #{id} not found." });

            DateTime startDate = (request.StartDate ?? promo.StartDate).Date;
            DateTime endDate = (request.EndDate ?? promo.EndDate).Date;
            if (endDate < startDate)
            {
                return BadRequest(new { message = "End date must be on or after start date." });
            }

            var selectedProducts = await tenantDb.Products
                .AsNoTracking()
                .Where(p => productIds.Contains(p.ProductId))
                .ToListAsync();

            if (selectedProducts.Count != productIds.Count)
            {
                return BadRequest(new { message = "One or more selected products do not exist." });
            }

            promo.PromoName = promoName;
            promo.BundledProducts = string.Join(" + ", selectedProducts.Select(p => p.ProductName));
            promo.DiscountPercent = discountPercent;
            promo.StartDate = startDate;
            promo.EndDate = endDate;

            tenantDb.PromotionItems.RemoveRange(promo.Items);
            foreach (int pid in productIds)
            {
                promo.Items.Add(new PromotionItem { PromotionId = promo.PromotionId, ProductId = pid });
            }

            await tenantDb.SaveChangesAsync();
            return Ok(new { promo.PromotionId, promo.PromoName });
        }

    }
}
