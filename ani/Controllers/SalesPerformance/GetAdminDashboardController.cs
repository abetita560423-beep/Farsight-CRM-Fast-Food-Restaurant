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
    [Route("api/dashboard")]
    public class GetAdminDashboardController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;
        private readonly MasterCRMDbContext _masterDb;
        public GetAdminDashboardController(ITenantDatabaseContextFactory tenantFactory, MasterCRMDbContext masterDb)
        {
            _tenantFactory = tenantFactory;
            _masterDb = masterDb;
        }

        [HttpGet("admin")]

        [RoleAuthorize("Admin")]
        public async Task<IActionResult> GetAdminDashboard(
            [FromQuery] string period = "Month",
            [FromQuery] DateTime? from = null,
            [FromQuery] DateTime? to = null,
            [FromQuery] int? branchId = null)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);

            // 1. Resolve filter date range & granularity (align with client local date when supplied)
            DateTime today = to.HasValue ? to.Value.Date : DateTime.Now.Date;
            DateTime start;
            DateTime endInclusive;
            string normalizedPeriod = string.IsNullOrWhiteSpace(period) ? "Month" : period.Trim();

            if (string.Equals(normalizedPeriod, "Day", StringComparison.OrdinalIgnoreCase))
            {
                start = from.HasValue ? from.Value.Date : today;
                endInclusive = start;
            }
            else if (string.Equals(normalizedPeriod, "Week", StringComparison.OrdinalIgnoreCase))
            {
                endInclusive = today;
                start = from.HasValue ? from.Value.Date : today.AddDays(-6);
            }
            else if (string.Equals(normalizedPeriod, "Year", StringComparison.OrdinalIgnoreCase))
            {
                start = from.HasValue ? from.Value.Date : new DateTime(today.Year, 1, 1);
                endInclusive = today;
            }
            else if (string.Equals(normalizedPeriod, "Custom", StringComparison.OrdinalIgnoreCase) && from.HasValue && to.HasValue)
            {
                start = from.Value.Date;
                endInclusive = to.Value.Date >= start ? to.Value.Date : start;
            }
            else
            {
                normalizedPeriod = "Month";
                start = from.HasValue ? from.Value.Date : new DateTime(today.Year, today.Month, 1);
                endInclusive = today;
            }

            if (endInclusive < start) endInclusive = start;

            DateTime endExclusive = endInclusive.AddDays(1);
            TimeSpan periodLength = endExclusive - start;
            DateTime prevStart = start - periodLength;
            DateTime prevEndExclusive = start;

            string granularity;
            string trendXAxisTitle;
            if (start == endInclusive)
            {
                granularity = "Hourly";
                trendXAxisTitle = "Hour";
            }
            else if (string.Equals(normalizedPeriod, "Year", StringComparison.OrdinalIgnoreCase))
            {
                granularity = "Monthly";
                trendXAxisTitle = "Month";
            }
            else if (string.Equals(normalizedPeriod, "Custom", StringComparison.OrdinalIgnoreCase) && (endInclusive - start).TotalDays > 90)
            {
                granularity = "Weekly";
                trendXAxisTitle = "Week";
            }
            else
            {
                granularity = "Daily";
                trendXAxisTitle = "Date";
            }

            // 2. Scoped queryable for active orders (+ optional branch filter)
            var baseOrders = tenantDb.CustomerOrders
                .AsNoTracking()
                .Where(o => o.IsActive);

            if (branchId.HasValue && branchId.Value > 0)
            {
                baseOrders = baseOrders.Where(o => o.BranchId == branchId.Value);
            }

            // 3. Total Sales & Order Count (Current vs Previous Period) via SQL GroupBy
            var orderBuckets = await baseOrders
                .Where(o => o.OrderDate >= prevStart && o.OrderDate < endExclusive)
                .GroupBy(o => o.OrderDate >= start)
                .Select(g => new
                {
                    IsCurrent = g.Key,
                    Sales = g.Sum(x => x.TotalAmount),
                    Count = g.Count()
                })
                .ToListAsync();

            decimal curSales = orderBuckets.Where(b => b.IsCurrent).Sum(b => b.Sales);
            decimal prevSales = orderBuckets.Where(b => !b.IsCurrent).Sum(b => b.Sales);
            int curOrders = orderBuckets.Where(b => b.IsCurrent).Sum(b => b.Count);
            int prevOrders = orderBuckets.Where(b => !b.IsCurrent).Sum(b => b.Count);

            decimal curAov = curOrders > 0 ? curSales / curOrders : 0m;
            decimal prevAov = prevOrders > 0 ? prevSales / prevOrders : 0m;

            // 4. Distinct Ordering Customers & Repeat Customer Rate via SQL GroupBy
            var curCustCounts = await baseOrders
                .Where(o => o.OrderDate >= start && o.OrderDate < endExclusive)
                .GroupBy(o => o.CustomerId)
                .Select(g => g.Count())
                .ToListAsync();

            var prevCustCounts = await baseOrders
                .Where(o => o.OrderDate >= prevStart && o.OrderDate < prevEndExclusive)
                .GroupBy(o => o.CustomerId)
                .Select(g => g.Count())
                .ToListAsync();

            int curDistinctCustomers = curCustCounts.Count;
            int prevDistinctCustomers = prevCustCounts.Count;
            decimal curRepeatRate = curDistinctCustomers > 0
                ? (decimal)curCustCounts.Count(c => c >= 2) / curDistinctCustomers * 100m
                : 0m;
            decimal prevRepeatRate = prevDistinctCustomers > 0
                ? (decimal)prevCustCounts.Count(c => c >= 2) / prevDistinctCustomers * 100m
                : 0m;

            // 5. Graph (1): Sales Trend aggregated in SQL by granularity
            var salesTrend = new List<object>();
            if (curOrders > 0)
            {
                if (granularity == "Hourly")
                {
                    var hourly = await baseOrders
                        .Where(o => o.OrderDate >= start && o.OrderDate < endExclusive)
                        .GroupBy(o => o.OrderDate.Hour)
                        .Select(g => new { Hour = g.Key, Sales = g.Sum(x => x.TotalAmount) })
                        .ToListAsync();
                    var map = hourly.ToDictionary(x => x.Hour, x => x.Sales);
                    for (int h = 0; h < 24; h++)
                    {
                        decimal val = map.TryGetValue(h, out var s) ? s : 0m;
                        salesTrend.Add(new { Label = $"{h:00}:00", Value = (double)val, DisplayValue = "₱" + val.ToString("#,##0.00") });
                    }
                }
                else if (granularity == "Monthly")
                {
                    var monthly = await baseOrders
                        .Where(o => o.OrderDate >= start && o.OrderDate < endExclusive)
                        .GroupBy(o => new { o.OrderDate.Year, o.OrderDate.Month })
                        .Select(g => new { g.Key.Year, g.Key.Month, Sales = g.Sum(x => x.TotalAmount) })
                        .ToListAsync();
                    var map = monthly.ToDictionary(x => (x.Year, x.Month), x => x.Sales);
                    var cursor = new DateTime(start.Year, start.Month, 1);
                    var endMonth = new DateTime(endInclusive.Year, endInclusive.Month, 1);
                    while (cursor <= endMonth)
                    {
                        decimal val = map.TryGetValue((cursor.Year, cursor.Month), out var s) ? s : 0m;
                        salesTrend.Add(new { Label = cursor.ToString("MMM yyyy"), Value = (double)val, DisplayValue = "₱" + val.ToString("#,##0.00") });
                        cursor = cursor.AddMonths(1);
                    }
                }
                else if (granularity == "Weekly")
                {
                    var daily = await baseOrders
                        .Where(o => o.OrderDate >= start && o.OrderDate < endExclusive)
                        .GroupBy(o => o.OrderDate.Date)
                        .Select(g => new { Day = g.Key, Sales = g.Sum(x => x.TotalAmount) })
                        .ToListAsync();
                    var cursor = start;
                    while (cursor <= endInclusive)
                    {
                        var wkEnd = cursor.AddDays(6);
                        decimal val = daily.Where(d => d.Day >= cursor && d.Day <= wkEnd).Sum(d => d.Sales);
                        salesTrend.Add(new { Label = cursor.ToString("MMM dd"), Value = (double)val, DisplayValue = "₱" + val.ToString("#,##0.00") });
                        cursor = cursor.AddDays(7);
                    }
                }
                else
                {
                    var daily = await baseOrders
                        .Where(o => o.OrderDate >= start && o.OrderDate < endExclusive)
                        .GroupBy(o => o.OrderDate.Date)
                        .Select(g => new { Day = g.Key, Sales = g.Sum(x => x.TotalAmount) })
                        .ToListAsync();
                    var map = daily.ToDictionary(x => x.Day, x => x.Sales);
                    for (var d = start; d <= endInclusive; d = d.AddDays(1))
                    {
                        decimal val = map.TryGetValue(d, out var s) ? s : 0m;
                        salesTrend.Add(new { Label = d.ToString("MMM dd"), Value = (double)val, DisplayValue = "₱" + val.ToString("#,##0.00") });
                    }
                }
            }

            // 6. Graphs (2) & (3): Best Sellers (Top 5) & Lowest Sellers (Bottom 5) via SQL GroupBy
            var itemQuery = tenantDb.CustomerOrderItems
                .AsNoTracking()
                .Where(i => i.CustomerOrder != null &&
                            i.CustomerOrder.IsActive &&
                            i.CustomerOrder.OrderDate >= start &&
                            i.CustomerOrder.OrderDate < endExclusive);

            if (branchId.HasValue && branchId.Value > 0)
            {
                itemQuery = itemQuery.Where(i => i.CustomerOrder!.BranchId == branchId.Value);
            }

            var itemSales = await itemQuery
                .GroupBy(i => i.ProductId)
                .Select(g => new { ProductId = g.Key, Qty = g.Sum(x => x.Quantity) })
                .ToListAsync();

            var catalogProducts = await tenantDb.Products
                .AsNoTracking()
                .Select(p => new { p.ProductId, p.ProductName })
                .ToListAsync();

            var qtyByProduct = itemSales.ToDictionary(x => x.ProductId, x => x.Qty);
            bool hasPeriodSales = itemSales.Count > 0;

            var rankedProducts = catalogProducts
                .Select(p => new
                {
                    p.ProductId,
                    Name = p.ProductName,
                    Qty = qtyByProduct.ContainsKey(p.ProductId) ? qtyByProduct[p.ProductId] : 0
                })
                .OrderByDescending(x => x.Qty)
                .ThenBy(x => x.Name)
                .ToList();

            var bestSellers = hasPeriodSales
                ? rankedProducts.Where(x => x.Qty > 0).Take(5)
                    .Select(x => new { Label = x.Name, Value = (double)x.Qty, DisplayValue = x.Qty.ToString("#,##0") })
                    .ToList()
                : new[] { new { Label = "", Value = 0.0, DisplayValue = "" } }.Take(0).ToList();

            var lowestSellers = hasPeriodSales
                ? rankedProducts.Where(x => x.Qty > 0).OrderBy(x => x.Qty).ThenBy(x => x.Name).Take(5)
                    .Select(x => new { Label = x.Name, Value = (double)x.Qty, DisplayValue = x.Qty.ToString("#,##0") })
                    .ToList()
                : new[] { new { Label = "", Value = 0.0, DisplayValue = "" } }.Take(0).ToList();

            // Promo suggestion
            var orderedNames = rankedProducts.Select(r => r.Name).ToList();
            string lowestName = lowestSellers.FirstOrDefault()?.Label ?? orderedNames.LastOrDefault() ?? "Signature Meal";
            string sideName = orderedNames.FirstOrDefault(n =>
                                  n.Contains("fries", StringComparison.OrdinalIgnoreCase) ||
                                  n.Contains("side", StringComparison.OrdinalIgnoreCase) ||
                                  n.Contains("nugget", StringComparison.OrdinalIgnoreCase) ||
                                  n.Contains("onion", StringComparison.OrdinalIgnoreCase))
                              ?? orderedNames.FirstOrDefault(n => !string.Equals(n, lowestName, StringComparison.OrdinalIgnoreCase))
                              ?? "Crispy Fries";
            string drinkName = orderedNames.FirstOrDefault(n =>
                                   n.Contains("drink", StringComparison.OrdinalIgnoreCase) ||
                                   n.Contains("iced", StringComparison.OrdinalIgnoreCase) ||
                                   n.Contains("beverage", StringComparison.OrdinalIgnoreCase) ||
                                   n.Contains("cola", StringComparison.OrdinalIgnoreCase) ||
                                   n.Contains("tea", StringComparison.OrdinalIgnoreCase) ||
                                   n.Contains("soda", StringComparison.OrdinalIgnoreCase))
                               ?? orderedNames.FirstOrDefault(n => !string.Equals(n, lowestName, StringComparison.OrdinalIgnoreCase) && !string.Equals(n, sideName, StringComparison.OrdinalIgnoreCase))
                               ?? "Iced Beverage";

            // Branches for filter dropdown
            var branches = await tenantDb.Branches
                .AsNoTracking()
                .Where(b => b.IsActive)
                .OrderBy(b => b.BranchId)
                .Select(b => new { b.BranchId, b.BranchName })
                .ToListAsync();

            var company = await _masterDb.Companies.AsNoTracking().FirstOrDefaultAsync(c => c.CompanyId == companyId);
            string defaultBranchName = branches.FirstOrDefault()?.BranchName ?? company?.CompanyName ?? "Main Branch";

            // 7. Graph (4): Sales by Branch via SQL GroupBy
            var branchSalesGrouped = await baseOrders
                .Where(o => o.OrderDate >= start && o.OrderDate < endExclusive)
                .GroupBy(o => o.BranchId)
                .Select(g => new { BranchId = g.Key, TotalSales = g.Sum(x => x.TotalAmount) })
                .ToListAsync();

            var branchMap = branches.ToDictionary(b => b.BranchId, b => b.BranchName);
            var branchSales = branchSalesGrouped
                .Select(g => new
                {
                    Label = g.BranchId.HasValue && branchMap.ContainsKey(g.BranchId.Value)
                        ? branchMap[g.BranchId.Value]
                        : defaultBranchName,
                    Sales = g.TotalSales
                })
                .GroupBy(x => x.Label)
                .Select(g => new
                {
                    Label = g.Key,
                    Value = (double)g.Sum(x => x.Sales),
                    DisplayValue = "₱" + g.Sum(x => x.Sales).ToString("#,##0.00")
                })
                .OrderByDescending(x => x.Value)
                .Take(6)
                .ToList();

            // 8. Graph (5): Sales Share by Product (Donut: top 5 + Others) via SQL GroupBy
            var productShareGrouped = await itemQuery
                .GroupBy(i => i.Product != null ? i.Product.ProductName : "Unknown")
                .Select(g => new { ProductName = g.Key, Revenue = g.Sum(x => x.LineTotal) })
                .Where(x => x.Revenue > 0)
                .OrderByDescending(x => x.Revenue)
                .ToListAsync();

            decimal totalProdShareRev = productShareGrouped.Sum(x => x.Revenue);
            var productShare = new List<object>();
            var topFiveProducts = productShareGrouped.Take(5).ToList();
            foreach (var x in topFiveProducts)
            {
                productShare.Add(new
                {
                    Label = x.ProductName,
                    Value = (double)x.Revenue,
                    DisplayValue = totalProdShareRev > 0 ? $"{(x.Revenue / totalProdShareRev * 100m):0.0}%" : "0.0%"
                });
            }
            if (productShareGrouped.Count > 5)
            {
                decimal othersRev = productShareGrouped.Skip(5).Sum(x => x.Revenue);
                if (othersRev > 0)
                {
                    productShare.Add(new
                    {
                        Label = "Others",
                        Value = (double)othersRev,
                        DisplayValue = totalProdShareRev > 0 ? $"{(othersRev / totalProdShareRev * 100m):0.0}%" : "0.0%"
                    });
                }
            }

            // 9. Graph (6): New vs Returning Customers Over Time via SQL GroupBy
            var newCustomersSeries = new List<object>();
            var returningCustomersSeries = new List<object>();

            if (curOrders > 0)
            {
                // First order date per customer across all active orders in SQL
                var firstOrderByCustomer = await tenantDb.CustomerOrders
                    .AsNoTracking()
                    .Where(o => o.IsActive)
                    .GroupBy(o => o.CustomerId)
                    .Select(g => new { CustomerId = g.Key, FirstDate = g.Min(x => x.OrderDate) })
                    .ToDictionaryAsync(x => x.CustomerId, x => x.FirstDate);

                if (granularity == "Hourly")
                {
                    var hourlyCust = await baseOrders
                        .Where(o => o.OrderDate >= start && o.OrderDate < endExclusive)
                        .GroupBy(o => new { o.OrderDate.Hour, o.CustomerId })
                        .Select(g => new { g.Key.Hour, g.Key.CustomerId })
                        .ToListAsync();

                    for (int h = 0; h < 24; h++)
                    {
                        var bucket = hourlyCust.Where(x => x.Hour == h).ToList();
                        int newCnt = bucket.Count(x => firstOrderByCustomer.TryGetValue(x.CustomerId, out var fd) && fd.Date == start && fd.Hour == h);
                        int retCnt = bucket.Count - newCnt;
                        string lbl = $"{h:00}:00";
                        newCustomersSeries.Add(new { Label = lbl, Value = (double)newCnt, DisplayValue = newCnt.ToString() });
                        returningCustomersSeries.Add(new { Label = lbl, Value = (double)retCnt, DisplayValue = retCnt.ToString() });
                    }
                }
                else if (granularity == "Monthly")
                {
                    var monthlyCust = await baseOrders
                        .Where(o => o.OrderDate >= start && o.OrderDate < endExclusive)
                        .GroupBy(o => new { o.OrderDate.Year, o.OrderDate.Month, o.CustomerId })
                        .Select(g => new { g.Key.Year, g.Key.Month, g.Key.CustomerId })
                        .ToListAsync();

                    var cursor = new DateTime(start.Year, start.Month, 1);
                    var endMonth = new DateTime(endInclusive.Year, endInclusive.Month, 1);
                    while (cursor <= endMonth)
                    {
                        var bucket = monthlyCust.Where(x => x.Year == cursor.Year && x.Month == cursor.Month).ToList();
                        int newCnt = bucket.Count(x => firstOrderByCustomer.TryGetValue(x.CustomerId, out var fd) && fd.Year == cursor.Year && fd.Month == cursor.Month);
                        int retCnt = bucket.Count - newCnt;
                        string lbl = cursor.ToString("MMM yyyy");
                        newCustomersSeries.Add(new { Label = lbl, Value = (double)newCnt, DisplayValue = newCnt.ToString() });
                        returningCustomersSeries.Add(new { Label = lbl, Value = (double)retCnt, DisplayValue = retCnt.ToString() });
                        cursor = cursor.AddMonths(1);
                    }
                }
                else if (granularity == "Weekly")
                {
                    var dailyCust = await baseOrders
                        .Where(o => o.OrderDate >= start && o.OrderDate < endExclusive)
                        .GroupBy(o => new { Day = o.OrderDate.Date, o.CustomerId })
                        .Select(g => new { g.Key.Day, g.Key.CustomerId })
                        .ToListAsync();

                    var cursor = start;
                    while (cursor <= endInclusive)
                    {
                        var wkEnd = cursor.AddDays(6);
                        var custIds = dailyCust.Where(x => x.Day >= cursor && x.Day <= wkEnd).Select(x => x.CustomerId).Distinct().ToList();
                        int newCnt = custIds.Count(id => firstOrderByCustomer.TryGetValue(id, out var fd) && fd.Date >= cursor && fd.Date <= wkEnd);
                        int retCnt = custIds.Count - newCnt;
                        string lbl = cursor.ToString("MMM dd");
                        newCustomersSeries.Add(new { Label = lbl, Value = (double)newCnt, DisplayValue = newCnt.ToString() });
                        returningCustomersSeries.Add(new { Label = lbl, Value = (double)retCnt, DisplayValue = retCnt.ToString() });
                        cursor = cursor.AddDays(7);
                    }
                }
                else
                {
                    var dailyCust = await baseOrders
                        .Where(o => o.OrderDate >= start && o.OrderDate < endExclusive)
                        .GroupBy(o => new { Day = o.OrderDate.Date, o.CustomerId })
                        .Select(g => new { g.Key.Day, g.Key.CustomerId })
                        .ToListAsync();

                    for (var d = start; d <= endInclusive; d = d.AddDays(1))
                    {
                        var bucket = dailyCust.Where(x => x.Day == d).ToList();
                        int newCnt = bucket.Count(x => firstOrderByCustomer.TryGetValue(x.CustomerId, out var fd) && fd.Date == d);
                        int retCnt = bucket.Count - newCnt;
                        string lbl = d.ToString("MMM dd");
                        newCustomersSeries.Add(new { Label = lbl, Value = (double)newCnt, DisplayValue = newCnt.ToString() });
                        returningCustomersSeries.Add(new { Label = lbl, Value = (double)retCnt, DisplayValue = retCnt.ToString() });
                    }
                }
            }

            ComputePct(curSales, prevSales, out string salesCmp, out bool salesPos, out bool salesNeu);
            ComputePct(curOrders, prevOrders, out string ordCmp, out bool ordPos, out bool ordNeu);
            ComputePct(curDistinctCustomers, prevDistinctCustomers, out string custCmp, out bool custPos, out bool custNeu);
            ComputePct(curAov, prevAov, out string aovCmp, out bool aovPos, out bool aovNeu);
            ComputePct(curRepeatRate, prevRepeatRate, out string repCmp, out bool repPos, out bool repNeu);

            return Ok(new
            {
                Period = normalizedPeriod,
                FromDate = start,
                ToDate = endInclusive,
                Granularity = granularity,
                TrendXAxisTitle = trendXAxisTitle,
                TotalSalesText = "₱" + curSales.ToString("#,##0.00"),
                TotalSalesCompareText = salesCmp,
                TotalSalesComparePositive = salesPos,
                TotalSalesCompareNeutral = salesNeu,
                OrdersText = curOrders.ToString("#,##0"),
                OrdersCompareText = ordCmp,
                OrdersComparePositive = ordPos,
                OrdersCompareNeutral = ordNeu,
                CustomersText = curDistinctCustomers.ToString("#,##0"),
                CustomersCompareText = custCmp,
                CustomersComparePositive = custPos,
                CustomersCompareNeutral = custNeu,
                AvgOrderValueText = "₱" + curAov.ToString("#,##0.00"),
                AvgOrderValueCompareText = aovCmp,
                AvgOrderValueComparePositive = aovPos,
                AvgOrderValueCompareNeutral = aovNeu,
                RepeatRateText = $"{curRepeatRate:0.0}%",
                RepeatRateCompareText = repCmp,
                RepeatRateComparePositive = repPos,
                RepeatRateCompareNeutral = repNeu,
                SalesTrend = salesTrend,
                BestSellers = bestSellers,
                LowestSellers = lowestSellers,
                BranchSales = branchSales,
                ProductShare = productShare,
                NewCustomersSeries = newCustomersSeries,
                ReturningCustomersSeries = returningCustomersSeries,
                PromoLowest = lowestName,
                PromoSide = sideName,
                PromoDrink = drinkName,
                PromoText = $"Promo idea: bundle {lowestName} + {sideName} + {drinkName}",
                Branches = branches
            });
        }


        private static void ComputePct(decimal current, decimal previous, out string text, out bool isPositive, out bool isNeutral)
        {
            if (previous <= 0m)
            {
                if (current > 0m)
                {
                    text = "▲ +100.0% vs prev period";
                    isPositive = true;
                    isNeutral = false;
                }
                else
                {
                    text = "0.0% vs prev period";
                    isPositive = false;
                    isNeutral = true;
                }
                return;
            }

            decimal pct = ((current - previous) / previous) * 100m;
            if (pct >= 0)
            {
                text = $"▲ +{pct:0.0}% vs prev period";
                isPositive = true;
                isNeutral = false;
            }
            else
            {
                text = $"▼ {pct:0.0}% vs prev period";
                isPositive = false;
                isNeutral = false;
            }
        }
    }
}
