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
    public class GenerateReportController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;
        private readonly MasterCRMDbContext _masterDb;
        private readonly ITenantClaimContext _claimContext;

        public GenerateReportController(
            ITenantDatabaseContextFactory tenantFactory,
            MasterCRMDbContext masterDb,
            ITenantClaimContext claimContext)
        {
            _tenantFactory = tenantFactory;
            _masterDb = masterDb;
            _claimContext = claimContext;
        }


        [HttpGet("summary")]
        public async Task<IActionResult> GetSummaryReport(
            [FromQuery] string type = "Sales",
            [FromQuery] string period = "Month",
            [FromQuery] DateTime? from = null,
            [FromQuery] DateTime? to = null,
            [FromQuery] int? branchId = null)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);

            // Manager is strictly locked to their own BranchId claim (never from query/field)
            bool isManager = string.Equals(_claimContext.Role, "Manager", StringComparison.OrdinalIgnoreCase);
            int? effectiveBranchId = isManager ? _claimContext.BranchId : branchId;

            ResolveDateRange(period, from, to, out DateTime start, out DateTime endInclusive, out DateTime endExclusive);

            var branches = await tenantDb.Branches
                .AsNoTracking()
                .Where(b => b.IsActive && (!isManager || !effectiveBranchId.HasValue || b.BranchId == effectiveBranchId.Value))
                .OrderBy(b => b.BranchId)
                .Select(b => new { b.BranchId, b.BranchName })
                .ToListAsync();

            var company = await _masterDb.Companies.AsNoTracking().FirstOrDefaultAsync(c => c.CompanyId == companyId);
            string defaultBranchName = branches.FirstOrDefault()?.BranchName ?? company?.CompanyName ?? "Main Branch";
            string branchLabel = effectiveBranchId.HasValue && effectiveBranchId.Value > 0
                ? (branches.FirstOrDefault(b => b.BranchId == effectiveBranchId.Value)?.BranchName ?? $"Branch #{effectiveBranchId.Value}")
                : (isManager ? defaultBranchName : "All Branches");

            string filterSummary = $"{start:MMM dd, yyyy} - {endInclusive:MMM dd, yyyy} | {branchLabel}";

            var scopedOrders = tenantDb.CustomerOrders
                .AsNoTracking()
                .Where(o => o.IsActive && o.OrderDate >= start && o.OrderDate < endExclusive);

            if (effectiveBranchId.HasValue && effectiveBranchId.Value > 0)
            {
                scopedOrders = scopedOrders.Where(o => o.BranchId == effectiveBranchId.Value);
            }

            if (string.Equals(type, "Product Performance", StringComparison.OrdinalIgnoreCase))
            {
                var itemAgg = await tenantDb.CustomerOrderItems
                    .AsNoTracking()
                    .Where(i => i.CustomerOrder != null &&
                                i.CustomerOrder.IsActive &&
                                i.CustomerOrder.OrderDate >= start &&
                                i.CustomerOrder.OrderDate < endExclusive &&
                                (!effectiveBranchId.HasValue || effectiveBranchId.Value <= 0 || i.CustomerOrder.BranchId == effectiveBranchId.Value))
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
                    .OrderBy(p => p.ProductName)
                    .ToListAsync();

                var aggMap = itemAgg.ToDictionary(x => x.ProductId);
                decimal totalRev = itemAgg.Sum(x => x.Revenue);
                int totalUnits = itemAgg.Sum(x => x.UnitsSold);

                var rows = products
                    .Select(p =>
                    {
                        int units = aggMap.TryGetValue(p.ProductId, out var s) ? s.UnitsSold : 0;
                        decimal rev = s != null ? s.Revenue : 0m;
                        decimal share = totalRev > 0 ? rev / totalRev * 100m : 0m;
                        return new { p.ProductCode, p.ProductName, p.UnitPrice, units, rev, share };
                    })
                    .OrderByDescending(x => x.rev)
                    .ThenBy(x => x.ProductName)
                    .Select(x => new List<string>
                    {
                        x.ProductCode,
                        x.ProductName,
                        "₱" + x.UnitPrice.ToString("#,##0.00"),
                        x.units.ToString("#,##0"),
                        "₱" + x.rev.ToString("#,##0.00"),
                        $"{x.share:0.0}%"
                    })
                    .ToList();

                return Ok(new
                {
                    ReportTitle = "Product Performance Report",
                    FilterSummary = filterSummary,
                    IsBranchLocked = isManager,
                    Branches = branches,
                    Headers = new[] { "Product Code", "Product Name", "Unit Price", "Units Sold", "Revenue", "Share" },
                    Rows = rows,
                    TotalsRow = new[] { "TOTAL", $"{rows.Count} items", "", totalUnits.ToString("#,##0"), "₱" + totalRev.ToString("#,##0.00"), totalRev > 0 ? "100.0%" : "0.0%" }
                });
            }

            if (string.Equals(type, "Branch Performance", StringComparison.OrdinalIgnoreCase))
            {
                var orderAgg = await scopedOrders
                    .GroupBy(o => o.BranchId)
                    .Select(g => new { BranchId = g.Key, Orders = g.Count(), Sales = g.Sum(x => x.TotalAmount) })
                    .ToListAsync();

                var allBranches = await tenantDb.Branches
                    .AsNoTracking()
                    .Where(b => !effectiveBranchId.HasValue || effectiveBranchId.Value <= 0 || b.BranchId == effectiveBranchId.Value)
                    .OrderBy(b => b.BranchId)
                    .ToListAsync();

                var aggMap = orderAgg.Where(x => x.BranchId.HasValue).ToDictionary(x => x.BranchId!.Value);
                var unassigned = orderAgg.FirstOrDefault(x => !x.BranchId.HasValue);

                var rows = new List<List<string>>();
                int totalOrd = 0;
                decimal totalSales = 0m;

                if (allBranches.Count == 0)
                {
                    totalOrd = orderAgg.Sum(x => x.Orders);
                    totalSales = orderAgg.Sum(x => x.Sales);
                    decimal aov = totalOrd > 0 ? totalSales / totalOrd : 0m;
                    rows.Add(new List<string> { "BR-001", defaultBranchName, "Branch Manager", totalOrd.ToString("#,##0"), "₱" + totalSales.ToString("#,##0.00"), "₱" + aov.ToString("#,##0.00") });
                }
                else
                {
                    for (int i = 0; i < allBranches.Count; i++)
                    {
                        var b = allBranches[i];
                        int cnt = aggMap.TryGetValue(b.BranchId, out var s) ? s.Orders : 0;
                        decimal sales = s != null ? s.Sales : 0m;
                        if (i == 0 && unassigned != null && !effectiveBranchId.HasValue)
                        {
                            cnt += unassigned.Orders;
                            sales += unassigned.Sales;
                        }
                        decimal aov = cnt > 0 ? sales / cnt : 0m;
                        totalOrd += cnt;
                        totalSales += sales;
                        rows.Add(new List<string> { b.BranchCode, b.BranchName, b.ManagerName ?? "Unassigned", cnt.ToString("#,##0"), "₱" + sales.ToString("#,##0.00"), "₱" + aov.ToString("#,##0.00") });
                    }
                }

                decimal overallAov = totalOrd > 0 ? totalSales / totalOrd : 0m;

                return Ok(new
                {
                    ReportTitle = "Branch Performance Report",
                    FilterSummary = filterSummary,
                    IsBranchLocked = isManager,
                    Branches = branches,
                    Headers = new[] { "Branch Code", "Branch Name", "Manager", "Orders", "Total Sales", "Avg Order Value" },
                    Rows = rows,
                    TotalsRow = new[] { "TOTAL", $"{rows.Count} branches", "", totalOrd.ToString("#,##0"), "₱" + totalSales.ToString("#,##0.00"), "₱" + overallAov.ToString("#,##0.00") }
                });
            }

            if (string.Equals(type, "Customer Retention", StringComparison.OrdinalIgnoreCase))
            {
                var custAgg = await scopedOrders
                    .GroupBy(o => o.CustomerId)
                    .Select(g => new
                    {
                        CustomerId = g.Key,
                        Orders = g.Count(),
                        TotalSpent = g.Sum(x => x.TotalAmount),
                        LastOrderDate = g.Max(x => x.OrderDate)
                    })
                    .OrderByDescending(x => x.TotalSpent)
                    .ToListAsync();

                var custIds = custAgg.Select(x => x.CustomerId).ToList();
                var custMap = await tenantDb.Customers
                    .AsNoTracking()
                    .Where(c => custIds.Contains(c.CustomerId))
                    .ToDictionaryAsync(c => c.CustomerId);

                var todayUtc = DateTime.UtcNow.Date;
                int totalOrd = 0;
                decimal totalSpent = 0m;
                int repeatCount = 0;

                var rows = new List<List<string>>();
                foreach (var item in custAgg)
                {
                    custMap.TryGetValue(item.CustomerId, out var cust);
                    int daysSince = Math.Max(0, (int)(todayUtc - item.LastOrderDate.Date).TotalDays);
                    if (item.Orders >= 2) repeatCount++;
                    totalOrd += item.Orders;
                    totalSpent += item.TotalSpent;

                    rows.Add(new List<string>
                    {
                        cust?.CustomerCode ?? $"CUST-{item.CustomerId}",
                        cust?.CustomerName ?? $"Customer #{item.CustomerId}",
                        item.Orders.ToString("#,##0"),
                        "₱" + item.TotalSpent.ToString("#,##0.00"),
                        item.LastOrderDate.ToString("MMM dd, yyyy"),
                        $"{daysSince}d"
                    });
                }

                decimal repeatPct = custAgg.Count > 0 ? (decimal)repeatCount / custAgg.Count * 100m : 0m;

                return Ok(new
                {
                    ReportTitle = "Customer Retention Report",
                    FilterSummary = filterSummary,
                    IsBranchLocked = isManager,
                    Branches = branches,
                    Headers = new[] { "Customer Code", "Customer Name", "Orders", "Total Spent", "Last Order Date", "Days Since Last Order" },
                    Rows = rows,
                    TotalsRow = new[] { "TOTAL", $"{rows.Count} customers", totalOrd.ToString("#,##0"), "₱" + totalSpent.ToString("#,##0.00"), "", $"{repeatPct:0.0}% Repeat" }
                });
            }

            // Default: Sales Report
            var salesOrders = await scopedOrders
                .Include(o => o.Customer)
                .Include(o => o.Branch)
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new
                {
                    o.OrderCode,
                    Customer = o.Customer != null ? o.Customer.CustomerName : $"Customer #{o.CustomerId}",
                    Branch = o.Branch != null ? o.Branch.BranchName : defaultBranchName,
                    o.TotalAmount,
                    o.OrderDate
                })
                .ToListAsync();

            decimal grandTotal = salesOrders.Sum(o => o.TotalAmount);
            var salesRows = salesOrders.Select(o => new List<string>
            {
                o.OrderCode,
                o.Customer,
                o.Branch,
                "₱" + o.TotalAmount.ToString("#,##0.00"),
                o.OrderDate.ToString("MMM dd, yyyy")
            }).ToList();

            return Ok(new
            {
                ReportTitle = "Sales Report",
                FilterSummary = filterSummary,
                IsBranchLocked = isManager,
                Branches = branches,
                Headers = new[] { "Order", "Customer", "Branch", "Total", "Date" },
                Rows = salesRows,
                TotalsRow = new[] { "TOTAL", $"{salesRows.Count} orders", "", "₱" + grandTotal.ToString("#,##0.00"), "" }
            });
        }

        private static void ResolveDateRange(string period, DateTime? from, DateTime? to, out DateTime start, out DateTime endInclusive, out DateTime endExclusive)
        {
            DateTime today = DateTime.UtcNow.Date;
            if (string.Equals(period, "Day", StringComparison.OrdinalIgnoreCase))
            {
                start = today;
                endInclusive = today;
            }
            else if (string.Equals(period, "Week", StringComparison.OrdinalIgnoreCase))
            {
                start = today.AddDays(-6);
                endInclusive = today;
            }
            else if (string.Equals(period, "Year", StringComparison.OrdinalIgnoreCase))
            {
                start = new DateTime(today.Year, 1, 1);
                endInclusive = today;
            }
            else if (string.Equals(period, "Custom", StringComparison.OrdinalIgnoreCase) && from.HasValue && to.HasValue)
            {
                start = from.Value.Date;
                endInclusive = to.Value.Date >= start ? to.Value.Date : start;
            }
            else
            {
                start = new DateTime(today.Year, today.Month, 1);
                endInclusive = today;
            }

            endExclusive = endInclusive.AddDays(1);
        }
    }
}