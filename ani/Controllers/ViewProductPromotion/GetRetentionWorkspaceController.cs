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
    public class GetRetentionWorkspaceController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;
        private readonly MasterCRMDbContext _masterDb;
        private readonly ITenantClaimContext _claimContext;
        public GetRetentionWorkspaceController(ITenantDatabaseContextFactory tenantFactory, MasterCRMDbContext masterDb, ITenantClaimContext claimContext)
        {
            _tenantFactory = tenantFactory;
            _masterDb = masterDb;
            _claimContext = claimContext;
        }

        [HttpGet("workspace")]
        public async Task<IActionResult> GetWorkspace(
            [FromQuery] int inactiveDays = 30,
            [FromQuery] string? period = "Month",
            [FromQuery] DateTime? from = null,
            [FromQuery] DateTime? to = null,
            [FromQuery] int? branchId = null,
            [FromQuery] bool inactiveOnly = false,
            [FromQuery] DateTime? logFrom = null,
            [FromQuery] DateTime? logTo = null,
            [FromQuery] string? actionType = "All",
            [FromQuery] string? status = "All")
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            if (inactiveDays < 1) inactiveDays = 1;
            if (inactiveDays > 3650) inactiveDays = 3650;

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);

            bool isManager = string.Equals(_claimContext.Role, "Manager", StringComparison.OrdinalIgnoreCase);
            int? effectiveBranchId = isManager
                ? _claimContext.BranchId
                : (branchId.HasValue && branchId.Value > 0 ? branchId : null);

            var activeBranches = await tenantDb.Branches
                .AsNoTracking()
                .Where(b => b.IsActive)
                .OrderBy(b => b.BranchName)
                .Select(b => new { b.BranchId, b.BranchName })
                .ToListAsync();

            var branchOptions = new List<object>();
            if (isManager && effectiveBranchId.HasValue)
            {
                var own = activeBranches.FirstOrDefault(b => b.BranchId == effectiveBranchId.Value);
                branchOptions.Add(new { BranchId = effectiveBranchId.Value, BranchName = own?.BranchName ?? $"Branch #{effectiveBranchId.Value}" });
            }
            else
            {
                branchOptions.Add(new { BranchId = 0, BranchName = "All Branches" });
                foreach (var b in activeBranches)
                {
                    branchOptions.Add(new { b.BranchId, b.BranchName });
                }
            }

            string branchLabel = effectiveBranchId.HasValue
                ? (activeBranches.FirstOrDefault(b => b.BranchId == effectiveBranchId.Value)?.BranchName ?? $"Branch #{effectiveBranchId.Value}")
                : "all branches";

            DateTime nowUtc = DateTime.UtcNow;
            DateTime today = nowUtc.Date;
            DateTime startDate;
            DateTime endDate;
            string pNorm = (period ?? "Month").Trim();

            if (string.Equals(pNorm, "Day", StringComparison.OrdinalIgnoreCase))
            {
                startDate = from?.Date ?? today;
                endDate = startDate;
            }
            else if (string.Equals(pNorm, "Week", StringComparison.OrdinalIgnoreCase))
            {
                endDate = to?.Date ?? today;
                startDate = from?.Date ?? endDate.AddDays(-6);
            }
            else if (string.Equals(pNorm, "Year", StringComparison.OrdinalIgnoreCase))
            {
                startDate = from?.Date ?? new DateTime(today.Year, 1, 1);
                endDate = to?.Date ?? today;
            }
            else if (string.Equals(pNorm, "Custom", StringComparison.OrdinalIgnoreCase))
            {
                endDate = to?.Date ?? today;
                startDate = from?.Date ?? endDate.AddDays(-29);
            }
            else
            {
                startDate = from?.Date ?? new DateTime(today.Year, today.Month, 1);
                endDate = to?.Date ?? today;
            }

            if (endDate < startDate) endDate = startDate;
            DateTime endExclusive = endDate.AddDays(1);
            string periodLabel = startDate == endDate
                ? startDate.ToString("MMM dd, yyyy")
                : $"{startDate:MMM dd}-{endDate:MMM dd, yyyy}";

            // -- 1. Customers Activity (SQL GroupBy) ----------------------------
            DateTime cutoffUtc = nowUtc.AddDays(-inactiveDays);

            var allOrdersQuery = tenantDb.CustomerOrders
                .AsNoTracking()
                .Where(o => o.IsActive);

            if (effectiveBranchId.HasValue)
            {
                allOrdersQuery = allOrdersQuery.Where(o => o.BranchId == effectiveBranchId.Value);
            }

            var customerAgg = await allOrdersQuery
                .GroupBy(o => o.CustomerId)
                .Select(g => new
                {
                    CustomerId = g.Key,
                    LastOrderDate = g.Max(x => x.OrderDate),
                    TotalSpent = g.Sum(x => x.TotalAmount),
                    OrdersCount = g.Count()
                })
                .ToListAsync();

            var aggMap = customerAgg.ToDictionary(x => x.CustomerId);

            var allCustomers = await tenantDb.Customers
                .AsNoTracking()
                .Where(c => c.IsActive && c.CustomerCode != GetCustomersController.WalkInCustomerCode)
                .OrderBy(c => c.CustomerName)
                .Select(c => new { c.CustomerId, c.CustomerName, c.LoyaltyPoints })
                .ToListAsync();

            int totalCustomers = allCustomers.Count;
            int repeatCustomers = customerAgg.Count(c => c.OrdersCount >= 2);
            decimal repeatRate = totalCustomers > 0
                ? Math.Round((decimal)repeatCustomers / totalCustomers * 100m, 1)
                : 0m;

            var customerRowsAll = allCustomers.Select(c =>
            {
                bool hasOrders = aggMap.TryGetValue(c.CustomerId, out var agg) && agg != null;
                int ordersCount = hasOrders ? agg!.OrdersCount : 0;
                decimal totalSpent = hasOrders ? agg!.TotalSpent : 0m;
                DateTime? lastOrder = hasOrders ? agg!.LastOrderDate : (DateTime?)null;
                int? daysSince = lastOrder.HasValue
                    ? Math.Max(0, (int)(today - lastOrder.Value.Date).TotalDays)
                    : (int?)null;
                bool isInactive = !lastOrder.HasValue || lastOrder.Value < cutoffUtc;

                return new
                {
                    c.CustomerId,
                    c.CustomerName,
                    LastOrderDate = lastOrder,
                    LastOrderDateText = lastOrder.HasValue ? lastOrder.Value.ToString("MMM dd, yyyy") : "Never",
                    DaysSinceLastOrder = daysSince,
                    DaysSinceText = daysSince.HasValue ? $"{daysSince.Value}d" : "Never",
                    OrdersCount = ordersCount,
                    TotalSpent = totalSpent,
                    TotalSpentText = $"₱{totalSpent:N2}",
                    c.LoyaltyPoints,
                    IsInactive = isInactive
                };
            }).ToList();

            int atRiskCount = customerRowsAll.Count(x => x.OrdersCount > 0 && x.LastOrderDate.HasValue && x.LastOrderDate.Value < cutoffUtc);

            var filteredCustomers = inactiveOnly
                ? customerRowsAll.Where(x => x.IsInactive).ToList()
                : customerRowsAll;

            // -- 2. Product Rankings (ONLY products WITH sales in period, SQL GroupBy) -
            var periodItemQuery = tenantDb.CustomerOrderItems
                .AsNoTracking()
                .Where(i => i.CustomerOrder != null &&
                            i.CustomerOrder.IsActive &&
                            i.CustomerOrder.OrderDate >= startDate &&
                            i.CustomerOrder.OrderDate < endExclusive);

            if (effectiveBranchId.HasValue)
            {
                periodItemQuery = periodItemQuery.Where(i => i.CustomerOrder!.BranchId == effectiveBranchId.Value);
            }

            var productSalesAgg = await periodItemQuery
                .GroupBy(i => i.ProductId)
                .Select(g => new
                {
                    ProductId = g.Key,
                    UnitsSold = g.Sum(x => x.Quantity),
                    Revenue = g.Sum(x => x.LineTotal)
                })
                .Where(x => x.UnitsSold > 0)
                .ToListAsync();

            var menuProductsRaw = await tenantDb.Products
                .AsNoTracking()
                .Where(p => p.IsActive)
                .OrderBy(p => p.ProductName)
                .Select(p => new
                {
                    p.ProductId,
                    p.ProductName,
                    p.UnitPrice
                })
                .ToListAsync();

            var productInfoMap = menuProductsRaw.ToDictionary(p => p.ProductId);
            int topSellerUnits = productSalesAgg.Count > 0 ? productSalesAgg.Max(x => x.UnitsSold) : 0;

            var rankedProducts = productSalesAgg
                .OrderByDescending(x => x.UnitsSold)
                .ThenByDescending(x => x.Revenue)
                .Select((x, idx) =>
                {
                    bool hasInfo = productInfoMap.TryGetValue(x.ProductId, out var info);
                    string pName = hasInfo && info != null ? info.ProductName : $"Product #{x.ProductId}";
                    decimal pct = topSellerUnits > 0 ? Math.Round((decimal)x.UnitsSold / topSellerUnits * 100m, 1) : 0m;
                    return new
                    {
                        Rank = idx + 1,
                        x.ProductId,
                        ProductName = pName,
                        x.UnitsSold,
                        x.Revenue,
                        RevenueText = $"₱{x.Revenue:N2}",
                        PctOfTopSeller = pct,
                        PctOfTopSellerText = $"{pct:0.0}%",
                        PeriodLabel = periodLabel,
                        BranchLabel = branchLabel
                    };
                })
                .ToList();

            var bestSellers = rankedProducts.Take(5).ToList();
            var lowestSellers = rankedProducts
                .OrderBy(x => x.UnitsSold)
                .ThenBy(x => x.Revenue)
                .Take(5)
                .ToList();

            // Suggestion box: slowest product + best-selling side + best-selling drink (real names)
            var slowest = lowestSellers.FirstOrDefault();
            var bestSide = rankedProducts.FirstOrDefault(p =>
                (slowest == null || p.ProductId != slowest.ProductId) &&
                (IsSideProductName(p.ProductName)))
                ?? rankedProducts.FirstOrDefault(p => slowest == null || p.ProductId != slowest.ProductId);

            var bestDrink = rankedProducts.FirstOrDefault(p =>
                (slowest == null || p.ProductId != slowest.ProductId) &&
                (bestSide == null || p.ProductId != bestSide.ProductId) &&
                (IsDrinkProductName(p.ProductName)))
                ?? rankedProducts.FirstOrDefault(p =>
                    (slowest == null || p.ProductId != slowest.ProductId) &&
                    (bestSide == null || p.ProductId != bestSide.ProductId));

            var suggestedIds = new List<int>();
            if (slowest != null) suggestedIds.Add(slowest.ProductId);
            if (bestSide != null) suggestedIds.Add(bestSide.ProductId);
            if (bestDrink != null) suggestedIds.Add(bestDrink.ProductId);

            object? bundleSuggestion = slowest != null
                ? new
                {
                    HasSuggestion = true,
                    SlowestProductId = slowest.ProductId,
                    SlowestProductName = slowest.ProductName,
                    SlowestUnits = slowest.UnitsSold,
                    BestSideName = bestSide?.ProductName ?? string.Empty,
                    BestDrinkName = bestDrink?.ProductName ?? string.Empty,
                    SuggestedProductIds = suggestedIds,
                    SummaryText = BuildBundleSuggestionText(slowest.ProductName, slowest.UnitsSold, bestSide?.ProductName, bestDrink?.ProductName),
                    SnapshotText = $"{slowest.ProductName}: {slowest.UnitsSold} units, {slowest.PctOfTopSellerText} of top seller, {periodLabel}, {branchLabel}"
                }
                : new
                {
                    HasSuggestion = false,
                    SlowestProductId = 0,
                    SlowestProductName = string.Empty,
                    SlowestUnits = 0,
                    BestSideName = string.Empty,
                    BestDrinkName = string.Empty,
                    SuggestedProductIds = new List<int>(),
                    SummaryText = "No sales in this period to suggest a bundle.",
                    SnapshotText = string.Empty
                };

            // -- 3. Promotions & Promo Sales -----------------------------------
            var promoSalesQuery = tenantDb.CustomerOrders
                .AsNoTracking()
                .Where(o => o.IsActive &&
                            o.PromotionId != null &&
                            o.OrderDate >= startDate &&
                            o.OrderDate < endExclusive);

            if (effectiveBranchId.HasValue)
            {
                promoSalesQuery = promoSalesQuery.Where(o => o.BranchId == effectiveBranchId.Value);
            }

            decimal promoSales = await promoSalesQuery.SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;
            int promoOrdersCount = await promoSalesQuery.CountAsync();

            var promosRaw = await tenantDb.Promotions
                .AsNoTracking()
                .Include(p => p.Items)
                    .ThenInclude(pi => pi.Product)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            var promotions = promosRaw.Select(p =>
            {
                bool hasItems = p.Items != null && p.Items.Count > 0;
                string productsDisplay = hasItems
                    ? string.Join(" + ", p.Items!.Select(i => i.Product != null ? i.Product.ProductName : $"Product #{i.ProductId}"))
                    : p.BundledProducts;

                string statusText = ComputePromoStatus(p, nowUtc);
                bool isTestData = IsJunkTestPromotion(p, hasItems);
                string discountDisplay = $"{p.DiscountPercent:0.##}% off";

                return new
                {
                    p.PromotionId,
                    p.PromoCode,
                    p.PromoName,
                    ProductIds = hasItems ? p.Items!.Select(i => i.ProductId).ToList() : new List<int>(),
                    ProductsDisplay = productsDisplay,
                    IsLegacyText = !hasItems,
                    IsTestData = isTestData,
                    TestDataFlag = isTestData ? "Test data (safe to delete)" : string.Empty,
                    p.DiscountPercent,
                    DiscountDisplay = discountDisplay,
                    p.StartDate,
                    p.EndDate,
                    StartDateText = p.StartDate.ToString("MMM dd, yyyy"),
                    EndDateText = p.EndDate.ToString("MMM dd, yyyy"),
                    Active = p.IsActive,
                    Status = statusText
                };
            }).ToList();

            int activePromosCount = promotions.Count(p => p.Status == "Active");
            string activePromosLabel = activePromosCount == 1 ? "Active Promotion" : "Active Promotions";

            // -- 4. Overview "What to do next" (up to 3 data-based suggestions) -
            var nextSteps = new List<object>();

            if (atRiskCount > 0)
            {
                string noun = atRiskCount == 1 ? "customer has" : "customers have";
                nextSteps.Add(new
                {
                    Title = $"{atRiskCount} {noun} not ordered in {inactiveDays}+ days",
                    Detail = "Send a win-back offer or award bonus loyalty points to bring them back.",
                    ButtonText = "View Inactive Customers",
                    TargetTab = "Customers",
                    FilterInactiveOnly = true,
                    TargetProductId = (int?)null
                });
            }

            if (slowest != null)
            {
                nextSteps.Add(new
                {
                    Title = $"{slowest.ProductName} sold {slowest.UnitsSold} {(slowest.UnitsSold == 1 ? "unit" : "units")}",
                    Detail = $"Only {slowest.PctOfTopSellerText} of top seller in {periodLabel}. Bundle it with top movers.",
                    ButtonText = "Create Slow-Product Promo",
                    TargetTab = "Products & Promotions",
                    FilterInactiveOnly = false,
                    TargetProductId = (int?)slowest.ProductId
                });
            }

            if (activePromosCount == 0 && nextSteps.Count < 3)
            {
                nextSteps.Add(new
                {
                    Title = "No active promotions running right now",
                    Detail = "Launch a bundle promotion to lift average order value and promo revenue.",
                    ButtonText = "Open Promotions",
                    TargetTab = "Products & Promotions",
                    FilterInactiveOnly = false,
                    TargetProductId = slowest != null ? (int?)slowest.ProductId : null
                });
            }
            else if (promotions.Any(p => p.IsTestData) && nextSteps.Count < 3)
            {
                var testRow = promotions.First(p => p.IsTestData);
                nextSteps.Add(new
                {
                    Title = $"Test promotion \"{testRow.PromoName}\" flagged for cleanup",
                    Detail = "Review and delete legacy test data from the Promotions list.",
                    ButtonText = "Review Promotions",
                    TargetTab = "Products & Promotions",
                    FilterInactiveOnly = false,
                    TargetProductId = (int?)null
                });
            }

            // -- 5. Action Log with Automatic Measured Outcomes ----------------
            var logQuery = tenantDb.BusinessActions
                .AsNoTracking()
                .Include(a => a.Promotion)
                .AsQueryable();

            if (logFrom.HasValue)
            {
                DateTime lf = logFrom.Value.Date;
                logQuery = logQuery.Where(a => a.CreatedDate >= lf);
            }
            if (logTo.HasValue)
            {
                DateTime lt = logTo.Value.Date.AddDays(1);
                logQuery = logQuery.Where(a => a.CreatedDate < lt);
            }
            if (!string.IsNullOrWhiteSpace(actionType) && !string.Equals(actionType, "All", StringComparison.OrdinalIgnoreCase))
            {
                string at = actionType.Trim();
                logQuery = logQuery.Where(a => a.ActionType == at);
            }
            if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "All", StringComparison.OrdinalIgnoreCase))
            {
                string st = status.Trim();
                logQuery = logQuery.Where(a => a.Status == st);
            }

            var actionsRaw = await logQuery
                .OrderByDescending(a => a.CreatedDate)
                .ToListAsync();

            var customerNameLookup = allCustomers.ToDictionary(c => c.CustomerId, c => c.CustomerName);

            var userIds = actionsRaw
                .SelectMany(a => a.ApprovedByUserId.HasValue
                    ? new[] { a.CreatedByUserId, a.ApprovedByUserId.Value }
                    : new[] { a.CreatedByUserId })
                .Where(id => id > 0)
                .Distinct()
                .ToList();

            var userNameLookup = userIds.Count > 0
                ? await _masterDb.AppUsers
                    .AsNoTracking()
                    .Where(u => userIds.Contains(u.UserId))
                    .ToDictionaryAsync(u => u.UserId, u => u.FullName)
                : new Dictionary<int, string>();

            var actionLog = new List<object>();
            foreach (var a in actionsRaw)
            {
                string measuredOutcome = await ComputeMeasuredOutcomeAsync(tenantDb, a, nowUtc);
                string targetDisplay = BuildTargetDisplay(a, customerNameLookup, productInfoMap);
                string requestedByName = userNameLookup.TryGetValue(a.CreatedByUserId, out var reqName)
                    ? reqName
                    : (a.CreatedByUserId > 0 ? $"User #{a.CreatedByUserId}" : "System");
                string approvedByName = a.ApprovedByUserId.HasValue
                    ? (userNameLookup.TryGetValue(a.ApprovedByUserId.Value, out var appName)
                        ? $"{appName} ({a.ApprovedDate?.ToString("MMM dd") ?? ""})"
                        : $"User #{a.ApprovedByUserId.Value}")
                    : "Pending Approval";

                actionLog.Add(new
                {
                    a.ActionId,
                    a.ActionType,
                    a.Title,
                    TargetDisplay = targetDisplay,
                    a.Reason,
                    a.InsightSnapshot,
                    MeasuredOutcome = measuredOutcome,
                    a.TargetCustomerId,
                    a.TargetCustomerIds,
                    a.TargetProductId,
                    a.PromotionId,
                    a.CreatedByUserId,
                    RequestedByName = requestedByName,
                    a.ApprovedByUserId,
                    ApprovedByName = approvedByName,
                    a.ApprovedDate,
                    a.CreatedDate,
                    CreatedDateText = a.CreatedDate.ToString("MMM dd, yyyy HH:mm"),
                    a.Status,
                    OutcomeNote = a.OutcomeNote ?? string.Empty
                });
            }

            return Ok(new
            {
                IsBranchLocked = isManager,
                Branches = branchOptions,
                InactiveDays = inactiveDays,
                PeriodLabel = periodLabel,
                BranchLabel = branchLabel,

                // Overview
                RepeatRateText = $"{repeatRate:0.0}%",
                RepeatRateSub = $"{repeatCustomers} of {totalCustomers} customers",
                AtRiskCustomersCount = atRiskCount,
                AtRiskCustomersSub = $"No order in {inactiveDays}+ days",
                ActivePromotionsCount = activePromosCount,
                ActivePromotionsLabel = activePromosLabel,
                PromoSales = promoSales,
                PromoSalesText = $"₱{promoSales:N2}",
                PromoSalesSub = $"{promoOrdersCount} {(promoOrdersCount == 1 ? "promo order" : "promo orders")} in period",
                NextSteps = nextSteps,

                // Customers tab
                Customers = filteredCustomers,

                // Products & Promotions tab
                BestSellers = bestSellers,
                LowestSellers = lowestSellers,
                BundleSuggestion = bundleSuggestion,
                MenuProducts = menuProductsRaw,
                Promotions = promotions,

                // Action Log tab
                ActionLog = actionLog
            });
        }

        private static async Task<string> ComputeMeasuredOutcomeAsync(
            Farsight.infrastructure.data.TenantCRMDbContext tenantDb,
            BusinessAction action,
            DateTime nowUtc)
        {
            if (action.PromotionId.HasValue)
            {
                int promoId = action.PromotionId.Value;
                DateTime windowStart = action.Promotion != null && action.Promotion.StartDate < action.CreatedDate
                    ? action.Promotion.StartDate
                    : action.CreatedDate;
                DateTime windowEnd = action.Promotion != null && action.Promotion.EndDate < nowUtc
                    ? action.Promotion.EndDate
                    : nowUtc;

                int spanDays = Math.Max(1, (int)Math.Ceiling((windowEnd - windowStart).TotalDays));
                DateTime priorStart = windowStart.AddDays(-spanDays);

                var promoStats = await tenantDb.CustomerOrders
                    .AsNoTracking()
                    .Where(o => o.IsActive &&
                                o.PromotionId == promoId &&
                                o.OrderDate >= windowStart &&
                                o.OrderDate <= windowEnd)
                    .GroupBy(o => 1)
                    .Select(g => new { Orders = g.Count(), Revenue = g.Sum(x => x.TotalAmount) })
                    .FirstOrDefaultAsync();

                var priorStats = await tenantDb.CustomerOrders
                    .AsNoTracking()
                    .Where(o => o.IsActive &&
                                o.OrderDate >= priorStart &&
                                o.OrderDate < windowStart)
                    .GroupBy(o => 1)
                    .Select(g => new { Orders = g.Count(), Revenue = g.Sum(x => x.TotalAmount) })
                    .FirstOrDefaultAsync();

                int pOrders = promoStats?.Orders ?? 0;
                decimal pRev = promoStats?.Revenue ?? 0m;
                int bOrders = priorStats?.Orders ?? 0;
                decimal bRev = priorStats?.Revenue ?? 0m;

                return $"Promo: {pOrders} orders (₱{pRev:N2}) vs prior {spanDays}d: {bOrders} orders (₱{bRev:N2})";
            }

            var targetIds = ParseTargetCustomerIds(action);
            if (targetIds.Count > 0)
            {
                DateTime afterStart = action.CreatedDate;
                DateTime afterEnd = action.CreatedDate.AddDays(14);

                int returnedCount = await tenantDb.CustomerOrders
                    .AsNoTracking()
                    .Where(o => o.IsActive &&
                                targetIds.Contains(o.CustomerId) &&
                                o.OrderDate >= afterStart &&
                                o.OrderDate <= afterEnd)
                    .Select(o => o.CustomerId)
                    .Distinct()
                    .CountAsync();

                return $"{returnedCount} of {targetIds.Count} targeted {(targetIds.Count == 1 ? "customer" : "customers")} ordered within 14 days";
            }

            return "No measurable target linked";
        }

        private static List<int> ParseTargetCustomerIds(BusinessAction action)
        {
            var result = new HashSet<int>();
            if (action.TargetCustomerId.HasValue && action.TargetCustomerId.Value > 0)
            {
                result.Add(action.TargetCustomerId.Value);
            }
            if (!string.IsNullOrWhiteSpace(action.TargetCustomerIds))
            {
                foreach (var part in action.TargetCustomerIds.Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    if (int.TryParse(part.Trim(), out int id) && id > 0)
                    {
                        result.Add(id);
                    }
                }
            }
            return result.ToList();
        }

        private static string BuildTargetDisplay<TProduct>(
            BusinessAction action,
            Dictionary<int, string> customerNames,
            Dictionary<int, TProduct> products)
        {
            if (action.Promotion != null)
            {
                return $"Promo: {action.Promotion.PromoName}";
            }
            var cIds = ParseTargetCustomerIds(action);
            if (cIds.Count == 1)
            {
                return customerNames.TryGetValue(cIds[0], out var n) ? n : $"Customer #{cIds[0]}";
            }
            if (cIds.Count > 1)
            {
                return $"{cIds.Count} customers";
            }
            if (action.TargetProductId.HasValue)
            {
                return $"Product #{action.TargetProductId.Value}";
            }
            return "-";
        }

        private static bool IsSideProductName(string productName)
        {
            string combined = (productName ?? string.Empty).ToLowerInvariant();
            return combined.Contains("side") || combined.Contains("fries") || combined.Contains("fry") ||
                   combined.Contains("nugget") || combined.Contains("onion") || combined.Contains("salad") ||
                   combined.Contains("rice") || combined.Contains("hash") || combined.Contains("pie");
        }

        private static bool IsDrinkProductName(string productName)
        {
            string combined = (productName ?? string.Empty).ToLowerInvariant();
            return combined.Contains("drink") || combined.Contains("beverage") || combined.Contains("cola") ||
                   combined.Contains("soda") || combined.Contains("tea") || combined.Contains("coffee") ||
                   combined.Contains("juice") || combined.Contains("water") || combined.Contains("float") ||
                   combined.Contains("shake");
        }

        private static string BuildBundleSuggestionText(string slowestName, int slowestUnits, string? sideName, string? drinkName)
        {
            var parts = new List<string> { slowestName };
            if (!string.IsNullOrWhiteSpace(sideName)) parts.Add(sideName);
            if (!string.IsNullOrWhiteSpace(drinkName)) parts.Add(drinkName);
            return $"Suggested Bundle: {string.Join(" + ", parts)} ({slowestName} sold {slowestUnits} {(slowestUnits == 1 ? "unit" : "units")})";
        }

        internal static string ComputePromoStatus(Promotion p, DateTime nowUtc)
        {
            if (nowUtc.Date > p.EndDate.Date) return "Expired";
            if (!p.IsActive) return "Paused";
            if (nowUtc.Date < p.StartDate.Date) return "Scheduled";
            return "Active";
        }

        private static bool IsJunkTestPromotion(Promotion p, bool hasItems)
        {
            string name = (p.PromoName ?? string.Empty).Trim();
            string code = (p.PromoCode ?? string.Empty).Trim();
            string bundle = (p.BundledProducts ?? string.Empty).Trim();
            if (string.Equals(name, "dsad", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(code, "dsad", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(bundle, "dsad", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
            if (!hasItems && name.Length <= 4 && !name.Contains(' '))
            {
                return true;
            }
            return false;
        }

    }
}
