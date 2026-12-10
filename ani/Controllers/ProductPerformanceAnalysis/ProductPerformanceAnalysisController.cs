using Farsight.api.Attributes;
using Farsight.api.Common;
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
    [Route("api/reports")]
    [RoleAuthorize("Admin", "Manager")]
    public class ProductPerformanceAnalysisController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;
        private readonly MasterCRMDbContext _masterDb;
        private readonly ITenantClaimContext _claimContext;

        public ProductPerformanceAnalysisController(
            ITenantDatabaseContextFactory tenantFactory,
            MasterCRMDbContext masterDb,
            ITenantClaimContext claimContext)
        {
            _tenantFactory = tenantFactory;
            _masterDb = masterDb;
            _claimContext = claimContext;
        }


        [HttpGet("product-performance")]
        public async Task<IActionResult> GetProductPerformance()
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);

            bool isManager = string.Equals(_claimContext.Role, "Manager", StringComparison.OrdinalIgnoreCase);
            int? lockedBranchId = isManager ? _claimContext.BranchId : null;

            var itemQuery = tenantDb.CustomerOrderItems
                .AsNoTracking()
                .Where(i => i.CustomerOrder != null && i.CustomerOrder.IsActive);

            if (lockedBranchId.HasValue && lockedBranchId.Value > 0)
            {
                itemQuery = itemQuery.Where(i => i.CustomerOrder!.BranchId == lockedBranchId.Value);
            }

            var itemAgg = await itemQuery
                .GroupBy(i => i.ProductId)
                .Select(g => new
                {
                    ProductId = g.Key,
                    UnitsSold = g.Sum(x => x.Quantity),
                    Revenue = g.Sum(x => x.LineTotal)
                })
                .ToListAsync();

            var products = await tenantDb.Products
                .AsNoTracking()
                .Select(p => new
                {
                    p.ProductId,
                    p.ProductCode,
                    p.ProductName,
                    p.UnitPrice,
                    p.IsActive
                })
                .ToListAsync();

            int activeOrdersCount = await tenantDb.CustomerOrders
                .AsNoTracking()
                .CountAsync(o => o.IsActive && (!lockedBranchId.HasValue || o.BranchId == lockedBranchId.Value));

            var statsMap = itemAgg.ToDictionary(x => x.ProductId);
            decimal grandRev = itemAgg.Sum(x => x.Revenue);
            int grandUnits = itemAgg.Sum(x => x.UnitsSold);

            var rows = products.Select(p =>
            {
                bool found = statsMap.TryGetValue(p.ProductId, out var stats);
                int unitsSold = found && stats != null ? stats.UnitsSold : 0;
                decimal revenue = found && stats != null ? stats.Revenue : 0m;
                decimal share = grandRev > 0 ? (revenue / grandRev) * 100m : 0m;
                return new
                {
                    p.ProductCode,
                    p.ProductName,
                    p.UnitPrice,
                    UnitsSold = unitsSold,
                    Revenue = revenue,
                    Share = $"{share:0.0}%",
                    Active = p.IsActive
                };
            })
            .OrderByDescending(r => r.Revenue)
            .ThenBy(r => r.ProductName)
            .ToList();

            var top = rows.FirstOrDefault(r => r.UnitsSold > 0);
            var top4 = rows.Where(r => r.Revenue > 0).Take(4).ToList();

            return Ok(new
            {
                TopProductName = top != null ? top.ProductName : "No sales yet",
                TopProductSub = top != null ? $"{top.UnitsSold} units sold" : "Awaiting first order",
                UnitsSoldText = grandUnits.ToString("#,##0"),
                UnitsSoldSub = $"Across {products.Count} menu items",
                TotalRevenueText = "₱" + grandRev.ToString("#,##0.00"),
                TotalRevenueSub = $"{activeOrdersCount} active orders",
                TopRevenueMax = top4.Count > 0 ? Math.Max(1.0, (double)top4.Max(r => r.Revenue)) : 1.0,
                TopRevenueBars = top4.Select(r => new
                {
                    Label = r.ProductName,
                    Value = (double)r.Revenue,
                    DisplayValue = "₱" + r.Revenue.ToString("#,##0.00")
                }).ToList(),
                Rows = rows
            });
        }
    }
}