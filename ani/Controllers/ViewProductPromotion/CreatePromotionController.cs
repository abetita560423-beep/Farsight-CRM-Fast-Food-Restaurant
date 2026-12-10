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
    public class CreatePromotionRequest
    {
        public string? PromoCode { get; set; }
        public string PromoName { get; set; } = string.Empty;
        public string? BundledProducts { get; set; }
        public List<int>? ProductIds { get; set; }
        public decimal? DiscountPercent { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Reason { get; set; }
        public string? InsightSnapshot { get; set; }
    }

    [ApiController]
    [Route("api/retention")]
    [RoleAuthorize("Admin", "Manager")]
    public class CreatePromotionController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;
        private readonly ITenantClaimContext _claimContext;
        public CreatePromotionController(ITenantDatabaseContextFactory tenantFactory, ITenantClaimContext claimContext)
        {
            _tenantFactory = tenantFactory;
            _claimContext = claimContext;
        }

        [HttpPost("promotions")]
        [RoleAuthorize("Admin")]
        public async Task<IActionResult> CreatePromotion([FromBody] CreatePromotionRequest request)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            string promoName = (request.PromoName ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(promoName))
            {
                return BadRequest(new { message = "Promotion name is required." });
            }

            var productIds = request.ProductIds?.Where(id => id > 0).Distinct().ToList() ?? new List<int>();
            if (productIds.Count == 0)
            {
                return BadRequest(new { message = "Select at least one menu product for this promotion." });
            }

            decimal discountPercent = request.DiscountPercent ?? 0m;
            if (discountPercent <= 0m || discountPercent > 100m)
            {
                return BadRequest(new { message = "Discount percent must be between 1 and 100." });
            }

            DateTime startDate = (request.StartDate ?? DateTime.UtcNow.Date).Date;
            DateTime endDate = (request.EndDate ?? startDate.AddDays(30)).Date;
            if (endDate < startDate)
            {
                return BadRequest(new { message = "End date must be on or after start date." });
            }

            string reason = (request.Reason ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(reason) || reason.Length < 15)
            {
                return BadRequest(new { message = "Reason is required and must be at least 15 characters." });
            }

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);

            var selectedProducts = await tenantDb.Products
                .AsNoTracking()
                .Where(p => productIds.Contains(p.ProductId))
                .ToListAsync();

            if (selectedProducts.Count != productIds.Count)
            {
                return BadRequest(new { message = "One or more selected products do not exist." });
            }

            string code = string.IsNullOrWhiteSpace(request.PromoCode)
                ? $"PRM-{DateTime.UtcNow:yyMMddHHmmss}"
                : request.PromoCode.Trim();

            if (await tenantDb.Promotions.AnyAsync(p => p.PromoCode == code))
            {
                return Conflict(new { message = $"Promotion with code '{code}' already exists." });
            }

            string joinedNames = string.Join(" + ", selectedProducts.Select(p => p.ProductName));

            var promo = new Promotion
            {
                PromoCode = code,
                PromoName = promoName,
                BundledProducts = joinedNames,
                DiscountPercent = discountPercent,
                StartDate = startDate,
                EndDate = endDate,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            foreach (int pid in productIds)
            {
                promo.Items.Add(new PromotionItem { ProductId = pid });
            }

            tenantDb.Promotions.Add(promo);
            await tenantDb.SaveChangesAsync();

            string snapshot = string.IsNullOrWhiteSpace(request.InsightSnapshot)
                ? $"Promotion '{promo.PromoName}' ({joinedNames}), {startDate:MMM dd}-{endDate:MMM dd, yyyy}"
                : request.InsightSnapshot.Trim();

            var action = new BusinessAction
            {
                ActionType = "SlowProductPromo",
                Title = $"Created Promotion: {promo.PromoName}",
                Reason = reason,
                InsightSnapshot = snapshot,
                TargetProductId = productIds[0],
                PromotionId = promo.PromotionId,
                CreatedByUserId = _claimContext.UserId ?? 0,
                CreatedDate = DateTime.UtcNow,
                Status = "Planned"
            };
            tenantDb.BusinessActions.Add(action);
            await tenantDb.SaveChangesAsync();

            return Created($"/api/retention/promotions/{promo.PromotionId}", new
            {
                promo.PromotionId,
                promo.PromoCode,
                promo.PromoName,
                BundledProducts = joinedNames,
                promo.DiscountPercent,
                promo.StartDate,
                promo.EndDate,
                Active = promo.IsActive
            });
        }

    }
}
