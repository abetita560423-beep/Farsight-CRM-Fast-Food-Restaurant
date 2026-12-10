using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Farsight.Services
{
    public class PromoSuggestionData
    {
        public string BannerText { get; set; }
        public string PreselectName { get; set; }
        public string PreselectBundle { get; set; }
        public string DefaultDiscount { get; set; }
        public bool HasPreselect { get; set; }
    }

    public class RetentionOverviewData
    {
        public int TotalCustomers { get; set; }
        public int RepeatCustomers { get; set; }
        public int AtRiskCustomers { get; set; }
        public string RepeatRateText { get; set; }
        public int ActivePromotionsCount { get; set; }
        public List<PromotionItem> Promotions { get; set; } = new List<PromotionItem>();
    }

    public class NextStepSuggestionItem
    {
        public string Title { get; set; }
        public string Detail { get; set; }
        public string ButtonText { get; set; }
        public string TargetTab { get; set; }
        public bool FilterInactiveOnly { get; set; }
        public int? TargetProductId { get; set; }
    }

    public class CustomerActivityRow
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public DateTime? LastOrderDate { get; set; }
        public string LastOrderDateText { get; set; }
        public int? DaysSinceLastOrder { get; set; }
        public string DaysSinceText { get; set; }
        public int OrdersCount { get; set; }
        public decimal TotalSpent { get; set; }
        public string TotalSpentText { get; set; }
        public int LoyaltyPoints { get; set; }
        public bool IsInactive { get; set; }
    }

    public class RankedProductRow
    {
        public int Rank { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int UnitsSold { get; set; }
        public decimal Revenue { get; set; }
        public string RevenueText { get; set; }
        public decimal PctOfTopSeller { get; set; }
        public string PctOfTopSellerText { get; set; }
        public string PeriodLabel { get; set; }
        public string BranchLabel { get; set; }
    }

    public class BusinessActionItem
    {
        public int ActionId { get; set; }
        public string ActionType { get; set; }
        public string Title { get; set; }
        public string TargetDisplay { get; set; }
        public string Reason { get; set; }
        public string InsightSnapshot { get; set; }
        public string MeasuredOutcome { get; set; }
        public int? TargetCustomerId { get; set; }
        public string TargetCustomerIds { get; set; }
        public int? TargetProductId { get; set; }
        public int? PromotionId { get; set; }
        public int CreatedByUserId { get; set; }
        public string RequestedByName { get; set; }
        public int? ApprovedByUserId { get; set; }
        public string ApprovedByName { get; set; }
        public DateTime CreatedDate { get; set; }
        public string CreatedDateText { get; set; }
        public string Status { get; set; }
        public string OutcomeNote { get; set; }
        public string ActionSummary { get; set; }
    }

    public class RetentionFilter
    {
        public int InactiveDays { get; set; } = 30;
        public bool InactiveOnly { get; set; } = false;
        public string Period { get; set; } = "Month";
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int? BranchId { get; set; }
        public DateTime LogFromDate { get; set; }
        public DateTime LogToDate { get; set; }
        public string LogActionType { get; set; } = "All";
        public string LogStatus { get; set; } = "All";
    }

    public class RetentionWorkspaceData
    {
        public bool IsBranchLocked { get; set; }
        public List<BranchFilterOption> Branches { get; set; } = new List<BranchFilterOption>();
        public int InactiveDays { get; set; }
        public string PeriodLabel { get; set; }
        public string BranchLabel { get; set; }

        public string RepeatRateText { get; set; }
        public string RepeatRateSub { get; set; }
        public int AtRiskCustomersCount { get; set; }
        public string AtRiskCustomersSub { get; set; }
        public int ActivePromotionsCount { get; set; }
        public string ActivePromotionsLabel { get; set; }
        public decimal PromoSales { get; set; }
        public string PromoSalesText { get; set; }
        public string PromoSalesSub { get; set; }
        public List<NextStepSuggestionItem> NextSteps { get; set; } = new List<NextStepSuggestionItem>();

        public List<CustomerActivityRow> Customers { get; set; } = new List<CustomerActivityRow>();
        public List<RankedProductRow> BestSellers { get; set; } = new List<RankedProductRow>();
        public List<RankedProductRow> LowestSellers { get; set; } = new List<RankedProductRow>();
        public BundleSuggestionData BundleSuggestion { get; set; } = new BundleSuggestionData();
        public List<MenuProductOption> MenuProducts { get; set; } = new List<MenuProductOption>();
        public List<PromotionSummaryItem> Promotions { get; set; } = new List<PromotionSummaryItem>();
        public List<BusinessActionItem> ActionLog { get; set; } = new List<BusinessActionItem>();
    }

    public class RetentionService
    {
        public const int MinReasonLength = 15;

        public RetentionFilter CreateDefaultFilter()
        {
            DateTime today = DateTime.Today;
            return new RetentionFilter
            {
                InactiveDays = 30,
                InactiveOnly = false,
                Period = "Month",
                FromDate = new DateTime(today.Year, today.Month, 1),
                ToDate = today,
                BranchId = null,
                LogFromDate = today.AddDays(-29),
                LogToDate = today,
                LogActionType = "All",
                LogStatus = "All"
            };
        }

        public RetentionFilter CreatePresetFilter(string period, RetentionFilter current)
        {
            DateTime today = DateTime.Today;
            DateTime from;
            DateTime to = today;

            if (string.Equals(period, "Day", StringComparison.OrdinalIgnoreCase))
            {
                from = today;
            }
            else if (string.Equals(period, "Week", StringComparison.OrdinalIgnoreCase))
            {
                from = today.AddDays(-6);
            }
            else if (string.Equals(period, "Year", StringComparison.OrdinalIgnoreCase))
            {
                from = new DateTime(today.Year, 1, 1);
            }
            else if (string.Equals(period, "Custom", StringComparison.OrdinalIgnoreCase))
            {
                from = today.AddDays(-29);
                to = today;
            }
            else
            {
                period = "Month";
                from = new DateTime(today.Year, today.Month, 1);
            }

            var baseFilter = current ?? CreateDefaultFilter();
            return new RetentionFilter
            {
                InactiveDays = baseFilter.InactiveDays,
                InactiveOnly = baseFilter.InactiveOnly,
                Period = period,
                FromDate = from,
                ToDate = to,
                BranchId = baseFilter.BranchId,
                LogFromDate = baseFilter.LogFromDate,
                LogToDate = baseFilter.LogToDate,
                LogActionType = baseFilter.LogActionType,
                LogStatus = baseFilter.LogStatus
            };
        }

        public string[] GetActionTypeFilters()
        {
            return new[] { "All", "WinBackOffer", "BonusPoints", "AdjustPoints", "ProductReward", "SlowProductPromo", "FollowUpFeedback" };
        }

        public string[] GetStatusFilters()
        {
            return new[] { "All", "Planned", "Done", "Cancelled" };
        }

        public string[] GetEditableStatuses()
        {
            return new[] { "Planned", "Done", "Cancelled" };
        }

        public List<CustomerActivityRow> FilterCustomers(List<CustomerActivityRow> all, string searchText, bool inactiveOnly)
        {
            IEnumerable<CustomerActivityRow> query = all ?? new List<CustomerActivityRow>();
            if (inactiveOnly)
            {
                query = query.Where(c => c.IsInactive);
            }

            string search = (searchText ?? string.Empty).Trim();
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c =>
                    (c.CustomerName ?? string.Empty).IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            return query.ToList();
        }

        public string[] GetReasonSuggestions(string actionType, int inactiveDays)
        {
            int days = inactiveDays > 0 ? inactiveDays : 30;
            if (string.Equals(actionType, "WinBackOffer", StringComparison.OrdinalIgnoreCase))
            {
                return new[]
                {
                    $"Has not ordered in {days}+ days; offering a discount to bring them back.",
                    "Re-engaging past regular customer with a limited-time comeback offer.",
                    "Encouraging a repeat visit with a targeted menu discount."
                };
            }
            if (string.Equals(actionType, "BonusPoints", StringComparison.OrdinalIgnoreCase))
            {
                return new[]
                {
                    "Rewarding loyal customer activity with bonus points toward their next meal.",
                    "Goodwill loyalty points to appreciate continued patronage and feedback.",
                    $"Encouraging return visit after {days}+ days away using bonus points."
                };
            }
            if (string.Equals(actionType, "AdjustPoints", StringComparison.OrdinalIgnoreCase))
            {
                return new[]
                {
                    "Correcting an accidental loyalty points entry for this customer account.",
                    "Manual loyalty balance adjustment verified by branch/admin records.",
                    "Reconciling customer points balance after reviewing recent order history."
                };
            }
            if (string.Equals(actionType, "ProductReward", StringComparison.OrdinalIgnoreCase))
            {
                return new[]
                {
                    "Offering a complimentary meal/item reward to appreciate a loyal guest.",
                    $"Sending a free/discounted menu item to bring back customer after {days}+ days.",
                    "Special product reward voucher to encourage a return visit to our store."
                };
            }
            return new[]
            {
                $"Checking in after {days}+ days without an order to gather dining feedback.",
                "Following up on recent visit experience to improve service quality.",
                "Reaching out personally to understand menu preferences and concerns."
            };
        }

        public string BuildCustomersSnapshot(List<CustomerActivityRow> selected, int inactiveDays, string branchLabel)
        {
            string branch = string.IsNullOrWhiteSpace(branchLabel) ? "all branches" : branchLabel;
            if (selected == null || selected.Count == 0)
            {
                return $"Customer retention (threshold {inactiveDays} days), {branch}";
            }

            if (selected.Count == 1)
            {
                var c = selected[0];
                return $"{c.CustomerName}: last order {c.LastOrderDateText}, {c.OrdersCount} orders, {c.TotalSpentText} spent, {c.LoyaltyPoints} pts, {branch}";
            }

            decimal combinedSpent = selected.Sum(c => c.TotalSpent);
            return $"{selected.Count} selected customers (combined spend ₱{combinedSpent:N2}, threshold {inactiveDays}d), {branch}";
        }

        public string BuildDefaultActionTitle(string actionType, List<CustomerActivityRow> selected)
        {
            string suffix = string.Empty;
            if (selected != null && selected.Count == 1)
            {
                suffix = " - " + selected[0].CustomerName;
            }
            else if (selected != null && selected.Count > 1)
            {
                suffix = $" - {selected.Count} Customers";
            }

            if (string.Equals(actionType, "WinBackOffer", StringComparison.OrdinalIgnoreCase)) return "Win-back Offer" + suffix;
            if (string.Equals(actionType, "BonusPoints", StringComparison.OrdinalIgnoreCase)) return "Bonus Loyalty Points" + suffix;
            if (string.Equals(actionType, "AdjustPoints", StringComparison.OrdinalIgnoreCase)) return "Adjust Loyalty Points" + suffix;
            if (string.Equals(actionType, "ProductReward", StringComparison.OrdinalIgnoreCase)) return "Free Meal / Item Reward" + suffix;
            if (string.Equals(actionType, "SlowProductPromo", StringComparison.OrdinalIgnoreCase)) return "Slow Product Promo" + suffix;
            return "Follow Up Feedback" + suffix;
        }

        public Dictionary<string, string> ValidateCustomerActionInput(
            string actionType,
            string title,
            string reason,
            string bonusPointsText,
            string winBackDiscountText,
            string winBackValidDaysText,
            int? rewardProductId = null)
        {
            var errors = new Dictionary<string, string>();
            string cleanTitle = (title ?? string.Empty).Trim();
            string cleanReason = (reason ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(cleanTitle))
            {
                errors["title"] = "Action title is required.";
            }

            if (cleanReason.Length < MinReasonLength)
            {
                errors["reason"] = $"Reason must be at least {MinReasonLength} characters.";
            }

            if (string.Equals(actionType, "BonusPoints", StringComparison.OrdinalIgnoreCase))
            {
                if (!int.TryParse((bonusPointsText ?? string.Empty).Trim(), out int pts) || pts <= 0)
                {
                    errors["points"] = "Enter a valid number of points greater than 0.";
                }
            }
            else if (string.Equals(actionType, "AdjustPoints", StringComparison.OrdinalIgnoreCase))
            {
                if (!int.TryParse((bonusPointsText ?? string.Empty).Trim(), out int delta) || delta == 0)
                {
                    errors["points"] = "Enter a non-zero adjustment (e.g. -50 or +25).";
                }
            }
            else if (string.Equals(actionType, "ProductReward", StringComparison.OrdinalIgnoreCase))
            {
                if (!rewardProductId.HasValue || rewardProductId.Value <= 0)
                {
                    errors["product"] = "Select a menu product to reward.";
                }
                if (!decimal.TryParse((winBackDiscountText ?? string.Empty).Trim(), out decimal disc) || disc <= 0m || disc > 100m)
                {
                    errors["discount"] = "Enter a discount percent between 1 and 100 (100 = Free).";
                }
                if (!int.TryParse((winBackValidDaysText ?? string.Empty).Trim(), out int days) || days <= 0 || days > 365)
                {
                    errors["validDays"] = "Enter valid days between 1 and 365.";
                }
            }
            else if (string.Equals(actionType, "WinBackOffer", StringComparison.OrdinalIgnoreCase))
            {
                if (!decimal.TryParse((winBackDiscountText ?? string.Empty).Trim(), out decimal disc) || disc <= 0m || disc > 100m)
                {
                    errors["discount"] = "Enter a discount percent between 1 and 100.";
                }
                if (!int.TryParse((winBackValidDaysText ?? string.Empty).Trim(), out int days) || days <= 0 || days > 365)
                {
                    errors["validDays"] = "Enter valid days between 1 and 365.";
                }
            }

            return errors;
        }

        public async Task<OperationResult<RetentionWorkspaceData>> GetWorkspaceAsync(RetentionFilter filter)
        {
            var f = filter ?? CreateDefaultFilter();
            try
            {
                string endpoint =
                    $"api/retention/workspace?inactiveDays={f.InactiveDays}" +
                    $"&period={Uri.EscapeDataString(f.Period ?? "Month")}" +
                    $"&from={f.FromDate:yyyy-MM-dd}&to={f.ToDate:yyyy-MM-dd}" +
                    $"&inactiveOnly={(f.InactiveOnly ? "true" : "false")}" +
                    $"&logFrom={f.LogFromDate:yyyy-MM-dd}&logTo={f.LogToDate:yyyy-MM-dd}" +
                    $"&actionType={Uri.EscapeDataString(f.LogActionType ?? "All")}" +
                    $"&status={Uri.EscapeDataString(f.LogStatus ?? "All")}";

                if (f.BranchId.HasValue && f.BranchId.Value > 0)
                {
                    endpoint += $"&branchId={f.BranchId.Value}";
                }

                var data = await ApiClient.GetAsync<RetentionWorkspaceData>(endpoint) ?? new RetentionWorkspaceData();
                return OperationResult<RetentionWorkspaceData>.OkData(data);
            }
            catch (Exception ex)
            {
                return OperationResult<RetentionWorkspaceData>.Fail(ex.Message);
            }
        }

        public async Task<OperationResult> CreateCustomerActionAsync(
            string actionType,
            string title,
            string reason,
            string insightSnapshot,
            List<int> targetCustomerIds,
            string bonusPointsText = null,
            string winBackDiscountText = null,
            string winBackValidDaysText = null,
            int? rewardProductId = null)
        {
            var errors = ValidateCustomerActionInput(
                actionType,
                title,
                reason,
                bonusPointsText,
                winBackDiscountText,
                winBackValidDaysText,
                rewardProductId);
            if (errors.Count > 0)
            {
                return OperationResult.FailFields(errors);
            }

            int? bonusPoints = null;
            int? adjustDelta = null;
            if (string.Equals(actionType, "BonusPoints", StringComparison.OrdinalIgnoreCase) &&
                int.TryParse((bonusPointsText ?? "50").Trim(), out int pts))
            {
                bonusPoints = pts;
            }
            else if (string.Equals(actionType, "AdjustPoints", StringComparison.OrdinalIgnoreCase) &&
                int.TryParse((bonusPointsText ?? "0").Trim(), out int delta))
            {
                adjustDelta = delta;
            }

            decimal? winBackDiscount = null;
            int? winBackValidDays = null;
            if (string.Equals(actionType, "WinBackOffer", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(actionType, "ProductReward", StringComparison.OrdinalIgnoreCase))
            {
                if (decimal.TryParse((winBackDiscountText ?? "15").Trim(), out decimal disc))
                    winBackDiscount = disc;
                if (int.TryParse((winBackValidDaysText ?? "14").Trim(), out int days))
                    winBackValidDays = days;
            }

            try
            {
                var created = await ApiClient.PostAsync<BusinessActionItem>("api/retention/actions", new
                {
                    ActionType = actionType,
                    Title = (title ?? string.Empty).Trim(),
                    Reason = (reason ?? string.Empty).Trim(),
                    InsightSnapshot = (insightSnapshot ?? string.Empty).Trim(),
                    TargetCustomerIds = targetCustomerIds ?? new List<int>(),
                    BonusPointsAmount = bonusPoints,
                    AdjustPointsDelta = adjustDelta,
                    WinBackDiscountPercent = winBackDiscount,
                    WinBackValidDays = winBackValidDays,
                    RewardProductId = rewardProductId
                });
                return OperationResult.Ok(created?.ActionSummary ?? "Retention action saved.");
            }
            catch (Exception ex)
            {
                return UsersService.MapApiException(ex);
            }
        }

        public async Task<OperationResult> ApproveActionAsync(int actionId)
        {
            try
            {
                var resp = await ApiClient.PostAsync<Dictionary<string, object>>($"api/retention/actions/{actionId}/approve", new { });
                string msg = resp != null && resp.ContainsKey("Message") && resp["Message"] != null
                    ? resp["Message"].ToString()
                    : "Action approved.";
                return OperationResult.Ok(msg);
            }
            catch (Exception ex)
            {
                return OperationResult.Fail(ex.Message);
            }
        }

        public async Task<OperationResult> UpdateActionStatusAsync(int actionId, string status, string outcomeNote)
        {
            var errors = new Dictionary<string, string>();
            if (string.IsNullOrWhiteSpace(status))
            {
                errors["status"] = "Status is required.";
            }
            if (errors.Count > 0) return OperationResult.FailFields(errors);

            try
            {
                await ApiClient.PutAsync<object>($"api/retention/actions/{actionId}/status", new
                {
                    Status = status.Trim(),
                    OutcomeNote = (outcomeNote ?? string.Empty).Trim()
                });
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return UsersService.MapApiException(ex);
            }
        }

        public async Task<OperationResult<List<PromotionItem>>> GetPromotionsAsync(bool activeOnly = false)
        {
            try
            {
                string endpoint = activeOnly ? "api/retention/promotions?activeOnly=true" : "api/retention/promotions";
                var promos = await ApiClient.GetAsync<List<PromotionItem>>(endpoint) ?? new List<PromotionItem>();
                return OperationResult<List<PromotionItem>>.OkData(promos);
            }
            catch (Exception ex)
            {
                return OperationResult<List<PromotionItem>>.Fail(ex.Message);
            }
        }

        public PromoSuggestionData BuildSuggestion(string lowest, string side, string drink)
        {
            bool hasPreselect = !string.IsNullOrWhiteSpace(lowest);
            return new PromoSuggestionData
            {
                HasPreselect = hasPreselect,
                BannerText = hasPreselect ? $"Suggested Bundle Ready: {lowest} + {side} + {drink}" : string.Empty,
                PreselectBundle = hasPreselect ? $"{lowest} + {side} + {drink}" : string.Empty,
                PreselectName = hasPreselect ? $"{lowest} Value Bundle" : string.Empty,
                DefaultDiscount = hasPreselect ? "15" : string.Empty
            };
        }

        public async Task<OperationResult> TogglePromotionAsync(int promotionId)
        {
            try
            {
                await ApiClient.PostAsync<object>($"api/retention/promotions/{promotionId}/toggle", new { });
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail(ex.Message);
            }
        }

        public async Task<OperationResult> DeletePromotionAsync(int promotionId)
        {
            try
            {
                await ApiClient.DeleteAsync($"api/retention/promotions/{promotionId}");
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail(ex.Message);
            }
        }
    }
}
