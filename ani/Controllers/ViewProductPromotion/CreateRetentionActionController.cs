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
    public class CreateBusinessActionRequest
    {
        public string ActionType { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public string InsightSnapshot { get; set; } = string.Empty;
        public int? TargetCustomerId { get; set; }
        public List<int>? TargetCustomerIds { get; set; }
        public int? TargetProductId { get; set; }
        public int? PromotionId { get; set; }
        public int? BonusPointsAmount { get; set; }
        public int? AdjustPointsDelta { get; set; }
        public decimal? WinBackDiscountPercent { get; set; }
        public int? WinBackValidDays { get; set; }
        public int? RewardProductId { get; set; }
    }

    [ApiController]
    [Route("api/retention")]
    [RoleAuthorize("Admin", "Manager")]
    public class CreateRetentionActionController : ControllerBase
    {
        private static readonly HashSet<string> AllowedActionTypes = new(StringComparer.OrdinalIgnoreCase)
        {
            "WinBackOffer",
            "BonusPoints",
            "AdjustPoints",
            "ProductReward",
            "SlowProductPromo",
            "FollowUpFeedback"
        };

        private readonly ITenantDatabaseContextFactory _tenantFactory;
        private readonly ITenantClaimContext _claimContext;
        public CreateRetentionActionController(ITenantDatabaseContextFactory tenantFactory, ITenantClaimContext claimContext)
        {
            _tenantFactory = tenantFactory;
            _claimContext = claimContext;
        }

        [HttpPost("actions")]
        public async Task<IActionResult> CreateAction([FromBody] CreateBusinessActionRequest request)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            string actionType = (request.ActionType ?? string.Empty).Trim();
            string title = (request.Title ?? string.Empty).Trim();
            string reason = (request.Reason ?? string.Empty).Trim();
            string snapshot = (request.InsightSnapshot ?? string.Empty).Trim();

            if (!AllowedActionTypes.Contains(actionType))
            {
                return BadRequest(new { message = "Invalid action type. Allowed: WinBackOffer, BonusPoints, AdjustPoints, ProductReward, SlowProductPromo, FollowUpFeedback." });
            }

            if (string.IsNullOrWhiteSpace(title))
            {
                return BadRequest(new { message = "Action title is required." });
            }

            if (string.IsNullOrWhiteSpace(reason) || reason.Length < 15)
            {
                return BadRequest(new { message = "Reason is required and must be at least 15 characters." });
            }

            if (string.IsNullOrWhiteSpace(snapshot))
            {
                return BadRequest(new { message = "Insight snapshot is required." });
            }

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);

            var customerIdList = new List<int>();
            if (request.TargetCustomerIds != null)
            {
                customerIdList.AddRange(request.TargetCustomerIds.Where(id => id > 0).Distinct());
            }
            if (request.TargetCustomerId.HasValue && request.TargetCustomerId.Value > 0 && !customerIdList.Contains(request.TargetCustomerId.Value))
            {
                customerIdList.Add(request.TargetCustomerId.Value);
            }

            int? linkedPromoId = request.PromotionId;
            string actionSummary = $"Action '{title}' saved.";

            if (string.Equals(actionType, "BonusPoints", StringComparison.OrdinalIgnoreCase) && customerIdList.Count > 0)
            {
                int pts = request.BonusPointsAmount.HasValue && request.BonusPointsAmount.Value > 0
                    ? request.BonusPointsAmount.Value
                    : 50;

                var customers = await tenantDb.Customers
                    .Where(c => customerIdList.Contains(c.CustomerId))
                    .ToListAsync();

                int actorUserId = _claimContext.UserId ?? 0;
                foreach (var cust in customers)
                {
                    cust.LoyaltyPoints += pts;
                    tenantDb.LoyaltyTransactions.Add(new LoyaltyTransaction
                    {
                        CustomerId = cust.CustomerId,
                        Points = pts,
                        Type = "Bonus",
                        Reason = reason,
                        CreatedByUserId = actorUserId,
                        CreatedDate = DateTime.UtcNow
                    });
                }
                actionSummary = $"+{pts} bonus loyalty points instantly credited to {customers.Count} {(customers.Count == 1 ? "customer" : "customers")}.";
            }
            else if (string.Equals(actionType, "AdjustPoints", StringComparison.OrdinalIgnoreCase) && customerIdList.Count > 0)
            {
                int delta = request.AdjustPointsDelta ?? 0;
                if (delta == 0)
                {
                    return BadRequest(new { message = "Points adjustment cannot be 0." });
                }

                var customers = await tenantDb.Customers
                    .Where(c => customerIdList.Contains(c.CustomerId))
                    .ToListAsync();

                int actorUserId = _claimContext.UserId ?? 0;
                foreach (var cust in customers)
                {
                    int before = cust.LoyaltyPoints;
                    int after = Math.Max(0, before + delta);
                    int actualDelta = after - before;
                    cust.LoyaltyPoints = after;
                    tenantDb.LoyaltyTransactions.Add(new LoyaltyTransaction
                    {
                        CustomerId = cust.CustomerId,
                        Points = actualDelta,
                        Type = "Adjusted",
                        Reason = reason,
                        CreatedByUserId = actorUserId,
                        CreatedDate = DateTime.UtcNow
                    });
                }
                string sign = delta > 0 ? "+" : "";
                actionSummary = $"Adjusted loyalty points ({sign}{delta} pts) for {customers.Count} {(customers.Count == 1 ? "customer" : "customers")}.";
            }
            else if (string.Equals(actionType, "ProductReward", StringComparison.OrdinalIgnoreCase))
            {
                if (!request.RewardProductId.HasValue || request.RewardProductId.Value <= 0)
                {
                    return BadRequest(new { message = "Select a menu product to offer as a reward." });
                }

                var rewardProduct = await tenantDb.Products
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p => p.ProductId == request.RewardProductId.Value && p.IsActive);
                if (rewardProduct == null)
                {
                    return BadRequest(new { message = "Selected reward product was not found." });
                }

                decimal discPct = request.WinBackDiscountPercent.HasValue && request.WinBackDiscountPercent.Value > 0m && request.WinBackDiscountPercent.Value <= 100m
                    ? request.WinBackDiscountPercent.Value
                    : 100m;
                int validDays = request.WinBackValidDays.HasValue && request.WinBackValidDays.Value > 0 && request.WinBackValidDays.Value <= 365
                    ? request.WinBackValidDays.Value
                    : 14;

                string rwCode = $"RW-{DateTime.UtcNow:yyMMddHHmmss}";
                var rwPromo = new Promotion
                {
                    PromoCode = rwCode,
                    PromoName = title,
                    BundledProducts = rewardProduct.ProductName,
                    DiscountPercent = discPct,
                    FixedPrice = null,
                    TargetSegment = null,
                    StartDate = DateTime.UtcNow.Date,
                    EndDate = DateTime.UtcNow.Date.AddDays(validDays),
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                rwPromo.Items.Add(new PromotionItem { ProductId = rewardProduct.ProductId });

                tenantDb.Promotions.Add(rwPromo);
                await tenantDb.SaveChangesAsync();
                linkedPromoId = rwPromo.PromotionId;
                string rewardDesc = discPct >= 100m ? $"Free {rewardProduct.ProductName}" : $"{discPct:0.##}% off {rewardProduct.ProductName}";
                actionSummary = $"Product reward '{rwCode}' ({rewardDesc}, valid {validDays} days) created for {Math.Max(1, customerIdList.Count)} {(customerIdList.Count == 1 ? "customer" : "customers")}.";
            }
            else if (string.Equals(actionType, "WinBackOffer", StringComparison.OrdinalIgnoreCase))
            {
                decimal discPct = request.WinBackDiscountPercent.HasValue && request.WinBackDiscountPercent.Value > 0m && request.WinBackDiscountPercent.Value <= 100m
                    ? request.WinBackDiscountPercent.Value
                    : 15m;
                int validDays = request.WinBackValidDays.HasValue && request.WinBackValidDays.Value > 0 && request.WinBackValidDays.Value <= 365
                    ? request.WinBackValidDays.Value
                    : 14;

                Product? targetProduct = null;
                if (request.RewardProductId.HasValue && request.RewardProductId.Value > 0)
                {
                    targetProduct = await tenantDb.Products
                        .AsNoTracking()
                        .FirstOrDefaultAsync(p => p.ProductId == request.RewardProductId.Value && p.IsActive);
                }
                if (targetProduct == null)
                {
                    targetProduct = await tenantDb.Products
                        .AsNoTracking()
                        .Where(p => p.IsActive)
                        .OrderBy(p => p.ProductId)
                        .FirstOrDefaultAsync();
                }

                string wbCode = $"WB-{DateTime.UtcNow:yyMMddHHmmss}";
                var wbPromo = new Promotion
                {
                    PromoCode = wbCode,
                    PromoName = title,
                    BundledProducts = targetProduct != null ? targetProduct.ProductName : "Win-Back Voucher",
                    DiscountPercent = discPct,
                    FixedPrice = null,
                    TargetSegment = null,
                    StartDate = DateTime.UtcNow.Date,
                    EndDate = DateTime.UtcNow.Date.AddDays(validDays),
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                if (targetProduct != null)
                {
                    wbPromo.Items.Add(new PromotionItem { ProductId = targetProduct.ProductId });
                }

                tenantDb.Promotions.Add(wbPromo);
                await tenantDb.SaveChangesAsync();
                linkedPromoId = wbPromo.PromotionId;
                actionSummary = $"Win-back offer '{wbCode}' ({discPct:0.##}% off, valid {validDays} days) created and linked for {Math.Max(1, customerIdList.Count)} {(customerIdList.Count == 1 ? "customer" : "customers")}.";
            }
            else if (string.Equals(actionType, "FollowUpFeedback", StringComparison.OrdinalIgnoreCase) && customerIdList.Count > 0)
            {
                int fbCount = await tenantDb.CustomerFeedbacks.CountAsync();
                int suffix = fbCount + 1;
                foreach (int cid in customerIdList)
                {
                    string fbCode = $"FB-{suffix:D5}";
                    while (await tenantDb.CustomerFeedbacks.AnyAsync(f => f.FeedbackCode == fbCode))
                    {
                        suffix++;
                        fbCode = $"FB-{suffix:D5}";
                    }
                    tenantDb.CustomerFeedbacks.Add(new CustomerFeedback
                    {
                        FeedbackCode = fbCode,
                        CustomerId = cid,
                        FeedbackType = "Follow-Up",
                        Subject = title,
                        Comments = reason,
                        Rating = null,
                        Status = "In Progress",
                        CreatedAt = DateTime.UtcNow
                    });
                    suffix++;
                }
                actionSummary = $"Created {customerIdList.Count} follow-up {(customerIdList.Count == 1 ? "ticket" : "tickets")} in Feedback & Inquiries.";
            }

            bool isInstantGrant = string.Equals(actionType, "BonusPoints", StringComparison.OrdinalIgnoreCase)
                || string.Equals(actionType, "AdjustPoints", StringComparison.OrdinalIgnoreCase)
                || string.Equals(actionType, "ProductReward", StringComparison.OrdinalIgnoreCase)
                || string.Equals(actionType, "WinBackOffer", StringComparison.OrdinalIgnoreCase);

            var entity = new BusinessAction
            {
                ActionType = actionType,
                Title = title,
                Reason = reason,
                InsightSnapshot = snapshot,
                TargetCustomerId = customerIdList.Count > 0 ? customerIdList[0] : (int?)null,
                TargetCustomerIds = customerIdList.Count > 0 ? string.Join(",", customerIdList) : null,
                TargetProductId = request.RewardProductId ?? request.TargetProductId,
                PromotionId = linkedPromoId,
                CreatedByUserId = _claimContext.UserId ?? 0,
                CreatedDate = DateTime.UtcNow,
                ApprovedByUserId = isInstantGrant ? _claimContext.UserId : null,
                ApprovedDate = isInstantGrant ? DateTime.UtcNow : (DateTime?)null,
                Status = isInstantGrant ? "Done" : "Planned",
                OutcomeNote = null
            };

            tenantDb.BusinessActions.Add(entity);
            await tenantDb.SaveChangesAsync();

            return Created($"/api/retention/actions/{entity.ActionId}", new
            {
                entity.ActionId,
                entity.ActionType,
                entity.Title,
                entity.Reason,
                entity.InsightSnapshot,
                entity.TargetCustomerId,
                entity.TargetCustomerIds,
                entity.TargetProductId,
                entity.PromotionId,
                entity.CreatedByUserId,
                entity.CreatedDate,
                CreatedDateText = entity.CreatedDate.ToString("MMM dd, yyyy HH:mm"),
                entity.Status,
                OutcomeNote = entity.OutcomeNote ?? string.Empty,
                ActionSummary = actionSummary
            });
        }

    }
}
