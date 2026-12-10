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
    public class GetRetentionOverviewController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;
        public GetRetentionOverviewController(ITenantDatabaseContextFactory tenantFactory)
        {
            _tenantFactory = tenantFactory;
        }

        [HttpGet("overview")]
        public async Task<IActionResult> GetOverview()
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);
            var cutoff30Days = DateTime.UtcNow.AddDays(-30);

            var customerAgg = await tenantDb.CustomerOrders
                .AsNoTracking()
                .Where(o => o.IsActive)
                .GroupBy(o => o.CustomerId)
                .Select(g => new
                {
                    CustomerId = g.Key,
                    OrderCount = g.Count(),
                    TotalSpent = g.Sum(x => x.TotalAmount),
                    LastOrderDate = g.Max(x => x.OrderDate)
                })
                .ToListAsync();

            int totalCustomers = await tenantDb.Customers.AsNoTracking().CountAsync();
            int repeatCustomers = customerAgg.Count(c => c.OrderCount >= 2);
            int atRiskCustomers = customerAgg.Count(c => c.LastOrderDate < cutoff30Days);
            decimal repeatRate = totalCustomers > 0 ? Math.Round((decimal)repeatCustomers / totalCustomers * 100m, 1) : 0m;

            DateTime nowUtc = DateTime.UtcNow;
            var promos = await tenantDb.Promotions
                .AsNoTracking()
                .Include(p => p.Items)
                    .ThenInclude(pi => pi.Product)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            var promotions = promos.Select(p => new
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

            return Ok(new
            {
                TotalCustomers = totalCustomers,
                RepeatCustomers = repeatCustomers,
                AtRiskCustomers = atRiskCustomers,
                RepeatRateText = $"{repeatRate:0.0}%",
                ActivePromotionsCount = promotions.Count(p => p.Status == "Active"),
                Promotions = promotions
            });
        }

    }
}
