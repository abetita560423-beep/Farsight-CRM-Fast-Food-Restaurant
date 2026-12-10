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
    public class GetSalesDrilldownController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;
        public GetSalesDrilldownController(ITenantDatabaseContextFactory tenantFactory)
        {
            _tenantFactory = tenantFactory;
        }

        [HttpGet("drilldown")]
        [RoleAuthorize("Admin")]
        public async Task<IActionResult> GetDrilldown(
            [FromQuery] string chart,
            [FromQuery] string label,
            [FromQuery] string period = "Month",
            [FromQuery] DateTime? from = null,
            [FromQuery] DateTime? to = null,
            [FromQuery] int? branchId = null)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);

            DateTime today = to.HasValue ? to.Value.Date : DateTime.Now.Date;
            DateTime start = from.HasValue ? from.Value.Date : new DateTime(today.Year, today.Month, 1);
            DateTime endInclusive = to.HasValue ? to.Value.Date : today;
            if (endInclusive < start) endInclusive = start;
            DateTime endExclusive = endInclusive.AddDays(1);

            string cleanLabel = (label ?? string.Empty).Trim();
            string chartKey = (chart ?? string.Empty).Trim();

            var baseOrders = tenantDb.CustomerOrders
                .AsNoTracking()
                .Where(o => o.IsActive && o.OrderDate >= start && o.OrderDate < endExclusive);

            if (branchId.HasValue && branchId.Value > 0)
            {
                baseOrders = baseOrders.Where(o => o.BranchId == branchId.Value);
            }

            var branches = await tenantDb.Branches
                .AsNoTracking()
                .OrderBy(b => b.BranchId)
                .Select(b => new { b.BranchId, b.BranchName })
                .ToListAsync();
            var branchMap = branches.ToDictionary(b => b.BranchId, b => b.BranchName);

            string branchScopeLabel = branchId.HasValue && branchId.Value > 0
                ? (branchMap.TryGetValue(branchId.Value, out var bName) ? bName : $"Branch #{branchId.Value}")
                : "All branches";

            string periodRangeText = start == endInclusive
                ? $"Period {start:MMM dd, yyyy}"
                : $"Period {start:MMM dd} - {endInclusive:MMM dd, yyyy}";

            decimal periodTotalRevenue = await baseOrders.SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;
            int periodDays = Math.Max(1, (endInclusive - start).Days + 1);

            IQueryable<CustomerOrder> bucketOrders = baseOrders;
            string graphTag;
            string fullTitle = cleanLabel;
            string bucketShortName = cleanLabel;
            string? prevBucket = null;
            string? nextBucket = null;
            string breakdownMode = "hour"; // "hour", "day", "month"
            string topItemsTitle = "Top items that day";

            if (string.Equals(chartKey, "KpiSummary", StringComparison.OrdinalIgnoreCase))
            {
                var kpiOrder = new List<string> { "Total Sales", "Orders", "Customers", "Avg Order Value", "Repeat Rate" };
                int kIdx = kpiOrder.FindIndex(k => string.Equals(k, cleanLabel, StringComparison.OrdinalIgnoreCase));
                if (kIdx > 0) prevBucket = kpiOrder[kIdx - 1];
                if (kIdx >= 0 && kIdx < kpiOrder.Count - 1) nextBucket = kpiOrder[kIdx + 1];

                graphTag = "KPI • " + cleanLabel.ToUpperInvariant();
                fullTitle = $"{cleanLabel} ({start:MMM dd} - {endInclusive:MMM dd, yyyy})";
                bucketShortName = cleanLabel;
                topItemsTitle = "Top items in period";

                if (string.Equals(cleanLabel, "Repeat Rate", StringComparison.OrdinalIgnoreCase))
                {
                    var repeatCustIds = await tenantDb.CustomerOrders
                        .AsNoTracking()
                        .Where(o => o.IsActive && o.CustomerId > 0)
                        .GroupBy(o => o.CustomerId)
                        .Where(g => g.Count() >= 2)
                        .Select(g => g.Key)
                        .ToListAsync();
                    bucketOrders = baseOrders.Where(o => repeatCustIds.Contains(o.CustomerId));
                }
                else
                {
                    bucketOrders = baseOrders;
                }

                if (periodDays > 92) breakdownMode = "month";
                else if (periodDays > 1) breakdownMode = "day";
                else breakdownMode = "hour";
            }
            else if (string.Equals(chartKey, "BestSellers", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(chartKey, "LowestSellers", StringComparison.OrdinalIgnoreCase))
            {
                bool isBest = string.Equals(chartKey, "BestSellers", StringComparison.OrdinalIgnoreCase);
                graphTag = isBest ? "BEST SELLERS" : "LOWEST SELLERS";
                topItemsTitle = "Co-ordered top items";

                var rankedProducts = await tenantDb.CustomerOrderItems
                    .AsNoTracking()
                    .Where(i => i.CustomerOrder != null &&
                                i.CustomerOrder.IsActive &&
                                i.CustomerOrder.OrderDate >= start &&
                                i.CustomerOrder.OrderDate < endExclusive &&
                                (!branchId.HasValue || branchId.Value <= 0 || i.CustomerOrder.BranchId == branchId.Value) &&
                                i.Product != null)
                    .GroupBy(i => i.Product!.ProductName)
                    .Select(g => new { Name = g.Key, Qty = g.Sum(x => x.Quantity) })
                    .ToListAsync();

                var orderedNames = (isBest
                    ? rankedProducts.OrderByDescending(x => x.Qty).ThenBy(x => x.Name).Take(5)
                    : rankedProducts.OrderBy(x => x.Qty).ThenBy(x => x.Name).Take(5))
                    .Select(x => x.Name)
                    .ToList();

                int idx = orderedNames.FindIndex(n => string.Equals(n, cleanLabel, StringComparison.OrdinalIgnoreCase));
                if (idx > 0) prevBucket = orderedNames[idx - 1];
                if (idx >= 0 && idx < orderedNames.Count - 1) nextBucket = orderedNames[idx + 1];

                bucketOrders = baseOrders.Where(o => o.OrderItems.Any(i => i.Product != null && i.Product.ProductName == cleanLabel));
                if (periodDays > 92) breakdownMode = "month";
                else if (periodDays > 1) breakdownMode = "day";
            }
            else if (string.Equals(chartKey, "BranchSales", StringComparison.OrdinalIgnoreCase))
            {
                graphTag = "SALES BY BRANCH";
                topItemsTitle = "Top items in branch";

                var branchBuckets = await baseOrders
                    .GroupBy(o => o.BranchId)
                    .Select(g => new { BranchId = g.Key, Sales = g.Sum(x => x.TotalAmount) })
                    .OrderByDescending(x => x.Sales)
                    .ToListAsync();

                var orderedNames = branchBuckets
                    .Select(x => x.BranchId.HasValue && branchMap.TryGetValue(x.BranchId.Value, out var n) ? n : "Unassigned Branch")
                    .Distinct()
                    .ToList();

                int idx = orderedNames.FindIndex(n => string.Equals(n, cleanLabel, StringComparison.OrdinalIgnoreCase));
                if (idx > 0) prevBucket = orderedNames[idx - 1];
                if (idx >= 0 && idx < orderedNames.Count - 1) nextBucket = orderedNames[idx + 1];

                if (string.Equals(cleanLabel, "Unassigned Branch", StringComparison.OrdinalIgnoreCase))
                {
                    bucketOrders = baseOrders.Where(o => !o.BranchId.HasValue);
                }
                else
                {
                    var matchedBranch = branches.FirstOrDefault(b => string.Equals(b.BranchName, cleanLabel, StringComparison.OrdinalIgnoreCase));
                    if (matchedBranch != null)
                    {
                        int targetBid = matchedBranch.BranchId;
                        bucketOrders = baseOrders.Where(o => o.BranchId == targetBid);
                    }
                    else
                    {
                        bucketOrders = baseOrders.Where(o => o.Branch != null && o.Branch.BranchName == cleanLabel);
                    }
                }

                if (periodDays > 92) breakdownMode = "month";
                else if (periodDays > 1) breakdownMode = "day";
            }
            else if (string.Equals(chartKey, "ProductShare", StringComparison.OrdinalIgnoreCase))
            {
                graphTag = "SALES SHARE BY PRODUCT";
                topItemsTitle = "Top items in selection";

                int parenIdx = cleanLabel.LastIndexOf(" (", StringComparison.Ordinal);
                string prodName = parenIdx > 0 ? cleanLabel.Substring(0, parenIdx).Trim() : cleanLabel;
                fullTitle = prodName;
                bucketShortName = prodName;

                var prodBuckets = await tenantDb.CustomerOrderItems
                    .AsNoTracking()
                    .Where(i => i.CustomerOrder != null &&
                                i.CustomerOrder.IsActive &&
                                i.CustomerOrder.OrderDate >= start &&
                                i.CustomerOrder.OrderDate < endExclusive &&
                                (!branchId.HasValue || branchId.Value <= 0 || i.CustomerOrder.BranchId == branchId.Value))
                    .GroupBy(i => i.Product != null ? i.Product.ProductName : "Unknown")
                    .Select(g => new { Name = g.Key, Rev = g.Sum(x => x.LineTotal) })
                    .Where(x => x.Rev > 0)
                    .OrderByDescending(x => x.Rev)
                    .ToListAsync();

                var topFiveNames = prodBuckets.Take(5).Select(x => x.Name).ToList();
                var orderedNames = new List<string>(topFiveNames);
                if (prodBuckets.Count > 5) orderedNames.Add("Others");

                int idx = orderedNames.FindIndex(n => string.Equals(n, prodName, StringComparison.OrdinalIgnoreCase));
                if (idx > 0) prevBucket = orderedNames[idx - 1];
                if (idx >= 0 && idx < orderedNames.Count - 1) nextBucket = orderedNames[idx + 1];

                bucketOrders = string.Equals(prodName, "Others", StringComparison.OrdinalIgnoreCase)
                    ? baseOrders.Where(o => o.OrderItems.Any(i => i.Product == null || !topFiveNames.Contains(i.Product.ProductName)))
                    : baseOrders.Where(o => o.OrderItems.Any(i => i.Product != null && i.Product.ProductName == prodName));

                if (periodDays > 92) breakdownMode = "month";
                else if (periodDays > 1) breakdownMode = "day";
            }
            else
            {
                bool isCustChart = string.Equals(chartKey, "NewVsReturning", StringComparison.OrdinalIgnoreCase);
                graphTag = isCustChart ? "NEW VS RETURNING" : "SALES TREND";

                if (start == endInclusive)
                {
                    // Hourly buckets for single day
                    int parsedHour = 0;
                    if (cleanLabel.Length >= 2 && int.TryParse(cleanLabel.Substring(0, 2), out int h)) parsedHour = h;
                    DateTime bStart = start.AddHours(parsedHour);
                    DateTime bEnd = bStart.AddHours(1);
                    bucketOrders = baseOrders.Where(o => o.OrderDate >= bStart && o.OrderDate < bEnd);
                    fullTitle = $"{start:dddd, MMMM dd, yyyy} • {FormatHourRange(parsedHour)}";
                    bucketShortName = FormatHourRange(parsedHour);
                    if (parsedHour > 0) prevBucket = $"{parsedHour - 1:00}:00";
                    if (parsedHour < 23) nextBucket = $"{parsedHour + 1:00}:00";
                    breakdownMode = "hour";
                }
                else if (periodDays > 92)
                {
                    // Monthly buckets
                    DateTime monthStart = new DateTime(start.Year, start.Month, 1);
                    if (DateTime.TryParseExact(cleanLabel, "MMM yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime parsedMonth))
                    {
                        monthStart = new DateTime(parsedMonth.Year, parsedMonth.Month, 1);
                    }
                    DateTime monthEnd = monthStart.AddMonths(1);
                    DateTime effStart = monthStart < start ? start : monthStart;
                    DateTime effEnd = monthEnd > endExclusive ? endExclusive : monthEnd;
                    bucketOrders = baseOrders.Where(o => o.OrderDate >= effStart && o.OrderDate < effEnd);
                    fullTitle = monthStart.ToString("MMMM yyyy");
                    bucketShortName = monthStart.ToString("MMM yyyy");
                    topItemsTitle = "Top items that month";
                    breakdownMode = "day";

                    DateTime prevM = monthStart.AddMonths(-1);
                    DateTime nextM = monthStart.AddMonths(1);
                    if (prevM >= new DateTime(start.Year, start.Month, 1)) prevBucket = prevM.ToString("MMM yyyy");
                    if (nextM <= new DateTime(endInclusive.Year, endInclusive.Month, 1)) nextBucket = nextM.ToString("MMM yyyy");
                }
                else
                {
                    // Daily buckets
                    DateTime dayDate = start;
                    bool parsed = false;
                    for (var d = start; d <= endInclusive; d = d.AddDays(1))
                    {
                        if (string.Equals(d.ToString("MMM dd"), cleanLabel, StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(d.ToString("MMM dd, yyyy"), cleanLabel, StringComparison.OrdinalIgnoreCase))
                        {
                            dayDate = d;
                            parsed = true;
                            break;
                        }
                    }
                    if (!parsed && DateTime.TryParse(cleanLabel, out DateTime fallbackDate))
                    {
                        dayDate = fallbackDate.Date;
                    }

                    DateTime nextDay = dayDate.AddDays(1);
                    bucketOrders = baseOrders.Where(o => o.OrderDate >= dayDate && o.OrderDate < nextDay);
                    fullTitle = dayDate.ToString("dddd, MMMM dd, yyyy");
                    bucketShortName = dayDate.ToString("MMM dd");
                    topItemsTitle = "Top items that day";
                    breakdownMode = "hour";

                    if (dayDate > start) prevBucket = dayDate.AddDays(-1).ToString("MMM dd");
                    if (dayDate < endInclusive) nextBucket = dayDate.AddDays(1).ToString("MMM dd");
                }
            }

            // SQL-level KPI aggregation
            var kpiAgg = await bucketOrders
                .GroupBy(o => 1)
                .Select(g => new
                {
                    OrderCount = g.Count(),
                    TotalSales = g.Sum(x => x.TotalAmount),
                    BranchCount = g.Select(x => x.BranchId).Distinct().Count()
                })
                .FirstOrDefaultAsync();

            int bucketOrderCount = kpiAgg?.OrderCount ?? 0;
            decimal bucketSales = kpiAgg?.TotalSales ?? 0m;
            int bucketBranchCount = kpiAgg?.BranchCount ?? 0;
            decimal avgOrderValue = bucketOrderCount > 0 ? bucketSales / bucketOrderCount : 0m;
            decimal periodSharePct = periodTotalRevenue > 0m ? (bucketSales / periodTotalRevenue) * 100m : 0m;

            // SQL-level Peak Hour aggregation
            var hourlyAgg = await bucketOrders
                .GroupBy(o => o.OrderDate.Hour)
                .Select(g => new { Hour = g.Key, Count = g.Count() })
                .OrderBy(x => x.Hour)
                .ToListAsync();

            var peakHourRow = hourlyAgg.OrderByDescending(x => x.Count).ThenBy(x => x.Hour).FirstOrDefault();
            int peakHour = peakHourRow?.Hour ?? -1;
            int peakHourOrders = peakHourRow?.Count ?? 0;
            string peakHourText = peakHour >= 0 ? FormatHourRange(peakHour) : "—";
            string peakHourSub = peakHour >= 0 ? $"{peakHourOrders} {(peakHourOrders == 1 ? "order" : "orders")}" : "No orders";

            // SQL-level Breakdown chart aggregation
            string breakdownTitle;
            var breakdownPoints = new List<object>();

            if (breakdownMode == "day")
            {
                breakdownTitle = "Orders by day";
                var dailyAgg = await bucketOrders
                    .GroupBy(o => o.OrderDate.Day)
                    .Select(g => new { Day = g.Key, Count = g.Count() })
                    .OrderBy(x => x.Day)
                    .ToListAsync();
                int maxCnt = dailyAgg.Count > 0 ? dailyAgg.Max(x => x.Count) : 0;
                foreach (var d in dailyAgg)
                {
                    breakdownPoints.Add(new { Label = d.Day.ToString(), Count = d.Count, IsPeak = d.Count == maxCnt && maxCnt > 0 });
                }
            }
            else if (breakdownMode == "month")
            {
                breakdownTitle = "Orders by month";
                var monthlyAgg = await bucketOrders
                    .GroupBy(o => o.OrderDate.Month)
                    .Select(g => new { Month = g.Key, Count = g.Count() })
                    .OrderBy(x => x.Month)
                    .ToListAsync();
                int maxCnt = monthlyAgg.Count > 0 ? monthlyAgg.Max(x => x.Count) : 0;
                foreach (var m in monthlyAgg)
                {
                    string mLabel = new DateTime(2000, m.Month, 1).ToString("MMM");
                    breakdownPoints.Add(new { Label = mLabel, Count = m.Count, IsPeak = m.Count == maxCnt && maxCnt > 0 });
                }
            }
            else
            {
                breakdownTitle = "Orders by hour";
                foreach (var h in hourlyAgg)
                {
                    breakdownPoints.Add(new { Label = FormatShortHour(h.Hour), Count = h.Count, IsPeak = h.Hour == peakHour && peakHourOrders > 0 });
                }
            }

            // SQL-level Top 4 Items & Lowest-Selling Item in this bucket
            var bucketOrderIds = bucketOrders.Select(o => o.CustomerOrderId);
            var itemRankAgg = await tenantDb.CustomerOrderItems
                .AsNoTracking()
                .Where(i => bucketOrderIds.Contains(i.CustomerOrderId) && i.Product != null)
                .GroupBy(i => i.Product!.ProductName)
                .Select(g => new { Name = g.Key, Quantity = g.Sum(x => x.Quantity) })
                .OrderByDescending(x => x.Quantity)
                .ThenBy(x => x.Name)
                .ToListAsync();

            int maxItemQty = itemRankAgg.Count > 0 ? itemRankAgg[0].Quantity : 1;
            var topItems = itemRankAgg.Take(4).Select(x => new
            {
                x.Name,
                x.Quantity,
                MaxQuantity = maxItemQty
            }).ToList();

            // SQL-level Branch share aggregation
            var branchAgg = await bucketOrders
                .GroupBy(o => o.BranchId)
                .Select(g => new { BranchId = g.Key, Amount = g.Sum(x => x.TotalAmount) })
                .OrderByDescending(x => x.Amount)
                .ToListAsync();

            var branchShares = branchAgg.Select(b =>
            {
                string bName = b.BranchId.HasValue && branchMap.TryGetValue(b.BranchId.Value, out var n) ? n : "Main Branch";
                decimal pct = bucketSales > 0m ? (b.Amount / bucketSales) * 100m : 0m;
                return new
                {
                    BranchName = bName,
                    Amount = b.Amount,
                    AmountText = $"₱{b.Amount:#,##0.00}",
                    SharePercent = Math.Round(pct, 1)
                };
            }).ToList();

            // Orders list for the grid (projected with items for double-click inspection)
            var orderRows = await bucketOrders
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new
                {
                    OrderId = o.CustomerOrderId,
                    Receipt = o.OrderCode,
                    OrderDate = o.OrderDate,
                    Customer = o.Customer != null ? o.Customer.CustomerName : "Walk-in",
                    Branch = o.Branch != null ? o.Branch.BranchName : "Main Branch",
                    Total = o.TotalAmount,
                    Items = o.OrderItems.Select(i => new
                    {
                        i.CustomerOrderItemId,
                        i.ProductId,
                        ProductName = i.Product != null ? i.Product.ProductName : $"Product #{i.ProductId}",
                        i.Quantity,
                        i.UnitPrice,
                        i.LineTotal
                    }).ToList()
                })
                .ToListAsync();

            var formattedOrders = orderRows.Select(o => new
            {
                o.OrderId,
                o.Receipt,
                Time = o.OrderDate.ToString("h:mm tt"),
                DateTimeText = o.OrderDate.ToString("MMM dd, yyyy h:mm tt"),
                o.Customer,
                o.Branch,
                o.Total,
                TotalText = $"₱{o.Total:#,##0.00}",
                o.Items
            }).ToList();

            // Rule-based Insight summary
            string insightText;

            if (bucketOrderCount == 0)
            {
                insightText = $"No orders were recorded for {bucketShortName} in this period.";
            }
            else
            {
                string afterPeakPhrase = string.Empty;
                if (peakHour >= 0 && hourlyAgg.Count > 1)
                {
                    int laterMaxHour = hourlyAgg.Max(x => x.Hour);
                    if (laterMaxHour > peakHour)
                    {
                        afterPeakPhrase = $", then thin out after {FormatShortHour(Math.Min(23, peakHour + 2))}";
                    }
                }

                insightText = $"{bucketShortName} brought in ₱{bucketSales:#,##0.00} from {bucketOrderCount:#,##0} {(bucketOrderCount == 1 ? "order" : "orders")}, {periodSharePct:0.0}% of this period's revenue. Sales peak at {peakHourText}{afterPeakPhrase}.";
            }

            return Ok(new
            {
                GraphTag = graphTag,
                Title = fullTitle,
                Subtitle = $"{periodRangeText} - {branchScopeLabel} - {bucketOrderCount:#,##0} {(bucketOrderCount == 1 ? "order" : "orders")}",
                CurrentBucket = cleanLabel,
                PrevBucket = prevBucket,
                NextBucket = nextBucket,
                HasOrders = bucketOrderCount > 0,
                TotalSalesText = $"₱{bucketSales:#,##0.00}",
                TotalSalesSub = $"{periodSharePct:0.0}% of period revenue",
                OrdersCountText = bucketOrderCount.ToString("#,##0"),
                OrdersCountSub = $"{Math.Max(1, bucketBranchCount)} {(bucketBranchCount == 1 ? "branch" : "branches")}",
                AvgOrderValueText = $"₱{avgOrderValue:#,##0.00}",
                AvgOrderValueSub = "per receipt",
                PeakHourText = peakHourText,
                PeakHourSub = peakHourSub,
                BreakdownTitle = breakdownTitle,
                BreakdownPoints = breakdownPoints,
                InsightText = insightText,
                TopItemsTitle = topItemsTitle,
                TopItems = topItems,
                BranchShares = branchShares,
                TotalOrderCount = bucketOrderCount,
                Orders = formattedOrders
            });
        }

        private static string FormatHourRange(int hour)
        {
            int next = (hour + 1) % 24;
            string startStr = FormatShortHour(hour);
            string endStr = FormatShortHour(next);
            bool sameMeridiem = (hour < 12 && next < 12) || (hour >= 12 && next >= 12);
            if (sameMeridiem)
            {
                string startNum = startStr.Replace(" AM", "").Replace(" PM", "");
                return $"{startNum} - {endStr}";
            }
            return $"{startStr} - {endStr}";
        }

        private static string FormatShortHour(int hour)
        {
            int h = hour % 24;
            string suffix = h >= 12 ? "PM" : "AM";
            int h12 = h % 12;
            if (h12 == 0) h12 = 12;
            return $"{h12} {suffix}";
        }

    }
}
