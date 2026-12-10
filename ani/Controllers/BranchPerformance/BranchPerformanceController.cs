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
    public class BranchPerformanceController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;
        private readonly MasterCRMDbContext _masterDb;
        private readonly ITenantClaimContext _claimContext;

        public BranchPerformanceController(
            ITenantDatabaseContextFactory tenantFactory,
            MasterCRMDbContext masterDb,
            ITenantClaimContext claimContext)
        {
            _tenantFactory = tenantFactory;
            _masterDb = masterDb;
            _claimContext = claimContext;
        }


        [HttpGet("branch-performance")]
        public async Task<IActionResult> GetBranchPerformance()
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);

            bool isManager = string.Equals(_claimContext.Role, "Manager", StringComparison.OrdinalIgnoreCase);
            int? lockedBranchId = isManager ? _claimContext.BranchId : null;

            var orderQuery = tenantDb.CustomerOrders.AsNoTracking().Where(o => o.IsActive);
            if (lockedBranchId.HasValue && lockedBranchId.Value > 0)
            {
                orderQuery = orderQuery.Where(o => o.BranchId == lockedBranchId.Value);
            }

            var orderAgg = await orderQuery
                .GroupBy(o => o.BranchId)
                .Select(g => new
                {
                    BranchId = g.Key,
                    OrdersCount = g.Count(),
                    TotalSales = g.Sum(x => x.TotalAmount)
                })
                .ToListAsync();

            var branches = await tenantDb.Branches
                .AsNoTracking()
                .Where(b => !lockedBranchId.HasValue || b.BranchId == lockedBranchId.Value)
                .OrderBy(b => b.BranchId)
                .ToListAsync();

            var company = await _masterDb.Companies.AsNoTracking().FirstOrDefaultAsync(c => c.CompanyId == companyId);
            string companyName = company?.CompanyName ?? "Main Branch";

            int totalOrders = orderAgg.Sum(x => x.OrdersCount);
            decimal totalSales = orderAgg.Sum(x => x.TotalSales);
            decimal avgOrder = totalOrders > 0 ? totalSales / totalOrders : 0m;

            var aggMap = orderAgg.Where(x => x.BranchId.HasValue).ToDictionary(x => x.BranchId!.Value);
            var unassignedAgg = orderAgg.FirstOrDefault(x => !x.BranchId.HasValue);

            var rows = new List<object>();
            var bars = new List<object>();
            string leadingBranch = "No sales yet";
            string leadingSub = "Awaiting orders";
            double maxSales = 1.0;

            if (branches.Count == 0)
            {
                rows.Add(new
                {
                    BranchCode = "BR-001",
                    BranchName = companyName,
                    Manager = "Branch Manager",
                    OrdersCount = totalOrders,
                    TotalSales = totalSales,
                    AvgOrderValue = avgOrder,
                    Active = true
                });

                if (totalOrders > 0)
                {
                    leadingBranch = companyName;
                    leadingSub = "₱" + totalSales.ToString("#,##0.00");
                    maxSales = Math.Max(1.0, (double)totalSales);
                    bars.Add(new { Label = companyName, Value = (double)totalSales, DisplayValue = leadingSub });
                }
            }
            else
            {
                var computed = new List<(string Code, string Name, string Manager, int Orders, decimal Sales, decimal Aov, bool Active)>();
                for (int i = 0; i < branches.Count; i++)
                {
                    var b = branches[i];
                    int cnt = aggMap.TryGetValue(b.BranchId, out var stat) ? stat.OrdersCount : 0;
                    decimal sales = stat != null ? stat.TotalSales : 0m;

                    if (i == 0 && unassignedAgg != null && !lockedBranchId.HasValue)
                    {
                        cnt += unassignedAgg.OrdersCount;
                        sales += unassignedAgg.TotalSales;
                    }

                    decimal aov = cnt > 0 ? sales / cnt : 0m;
                    computed.Add((b.BranchCode, b.BranchName, b.ManagerName ?? "Unassigned", cnt, sales, aov, b.IsActive));
                }

                computed = computed.OrderByDescending(x => x.Sales).ThenBy(x => x.Name).ToList();
                foreach (var c in computed)
                {
                    rows.Add(new
                    {
                        BranchCode = c.Code,
                        BranchName = c.Name,
                        Manager = c.Manager,
                        OrdersCount = c.Orders,
                        TotalSales = c.Sales,
                        AvgOrderValue = c.Aov,
                        Active = c.Active
                    });
                }

                if (totalOrders > 0 && computed.Count > 0)
                {
                    leadingBranch = computed[0].Name;
                    leadingSub = "₱" + computed[0].Sales.ToString("#,##0.00");
                    maxSales = Math.Max(1.0, (double)computed.Take(4).Max(x => x.Sales));
                    foreach (var c in computed.Take(4))
                    {
                        bars.Add(new { Label = c.Name, Value = (double)c.Sales, DisplayValue = "₱" + c.Sales.ToString("#,##0.00") });
                    }
                }
            }

            return Ok(new
            {
                LeadingBranch = leadingBranch,
                LeadingBranchSub = leadingSub,
                AvgOrderValueText = "₱" + avgOrder.ToString("#,##0.00"),
                AvgOrderValueSub = $"{totalOrders} completed orders",
                ActiveBranchesText = branches.Count > 0 ? branches.Count(b => b.IsActive).ToString() : "1",
                ActiveBranchesSub = $"{Math.Max(1, branches.Count)} registered branches",
                BranchBarsMax = maxSales,
                BranchBars = bars,
                Rows = rows
            });
        }
    }
}