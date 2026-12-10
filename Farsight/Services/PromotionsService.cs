using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Farsight.Services
{
    public class MenuProductOption
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal UnitPrice { get; set; }

        public override string ToString()
        {
            return $"{ProductName} (₱{UnitPrice:N2})";
        }
    }

    public class PromotionSummaryItem
    {
        public int PromotionId { get; set; }
        public string PromoCode { get; set; }
        public string PromoName { get; set; }
        public List<int> ProductIds { get; set; } = new List<int>();
        public string ProductsDisplay { get; set; }
        public bool IsLegacyText { get; set; }
        public bool IsTestData { get; set; }
        public string TestDataFlag { get; set; }
        public decimal DiscountPercent { get; set; }
        public string DiscountDisplay { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string StartDateText { get; set; }
        public string EndDateText { get; set; }
        public bool Active { get; set; }
        public string Status { get; set; }
    }

    public class BundleSuggestionData
    {
        public bool HasSuggestion { get; set; }
        public int SlowestProductId { get; set; }
        public string SlowestProductName { get; set; }
        public int SlowestUnits { get; set; }
        public string BestSideName { get; set; }
        public string BestDrinkName { get; set; }
        public List<int> SuggestedProductIds { get; set; } = new List<int>();
        public string SummaryText { get; set; }
        public string SnapshotText { get; set; }
    }

    public class PromotionsService
    {
        public async Task<OperationResult<List<PromotionItem>>> GetActivePromotionsAsync()
        {
            try
            {
                var promos = await ApiClient.GetAsync<List<PromotionItem>>("api/retention/promotions?activeOnly=true")
                    ?? new List<PromotionItem>();
                return OperationResult<List<PromotionItem>>.OkData(promos);
            }
            catch (Exception ex)
            {
                return OperationResult<List<PromotionItem>>.Fail(ex.Message);
            }
        }

        public async Task<OperationResult> CreatePromotionAsync(
            string promoName,
            List<int> productIds,
            string discountPercentText,
            DateTime startDate,
            DateTime endDate,
            string reason,
            string insightSnapshot)
        {
            var errors = new Dictionary<string, string>();
            string cleanName = (promoName ?? string.Empty).Trim();
            string cleanReason = (reason ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(cleanName))
            {
                errors["name"] = "Promotion name is required.";
            }

            if (productIds == null || productIds.Count == 0)
            {
                errors["products"] = "Select at least one product from the menu.";
            }

            decimal? discountPercent = null;
            if (!decimal.TryParse((discountPercentText ?? string.Empty).Trim(), out decimal val) || val <= 0m || val > 100m)
            {
                errors["discount"] = "Enter a discount percent between 1 and 100.";
            }
            else
            {
                discountPercent = val;
            }

            if (endDate.Date < startDate.Date)
            {
                errors["endDate"] = "End date must be on or after start date.";
            }

            if (string.IsNullOrWhiteSpace(cleanReason) || cleanReason.Length < 15)
            {
                errors["reason"] = "Reason is required and must be at least 15 characters.";
            }

            if (errors.Count > 0)
            {
                return OperationResult.FailFields(errors);
            }

            try
            {
                await ApiClient.PostAsync<object>("api/retention/promotions", new
                {
                    PromoName = cleanName,
                    ProductIds = productIds,
                    DiscountPercent = discountPercent,
                    StartDate = startDate.Date.ToString("yyyy-MM-dd"),
                    EndDate = endDate.Date.ToString("yyyy-MM-dd"),
                    Reason = cleanReason,
                    InsightSnapshot = (insightSnapshot ?? string.Empty).Trim()
                });
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return UsersService.MapApiException(ex);
            }
        }

        public async Task<OperationResult> UpdatePromotionAsync(
            int promotionId,
            string promoName,
            List<int> productIds,
            string discountPercentText,
            DateTime startDate,
            DateTime endDate)
        {
            var errors = new Dictionary<string, string>();
            string cleanName = (promoName ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(cleanName))
            {
                errors["name"] = "Promotion name is required.";
            }

            if (productIds == null || productIds.Count == 0)
            {
                errors["products"] = "Select at least one product from the menu.";
            }

            decimal? discountPercent = null;
            if (!decimal.TryParse((discountPercentText ?? string.Empty).Trim(), out decimal val) || val <= 0m || val > 100m)
            {
                errors["discount"] = "Enter a discount percent between 1 and 100.";
            }
            else
            {
                discountPercent = val;
            }

            if (endDate.Date < startDate.Date)
            {
                errors["endDate"] = "End date must be on or after start date.";
            }

            if (errors.Count > 0)
            {
                return OperationResult.FailFields(errors);
            }

            try
            {
                await ApiClient.PutAsync<object>($"api/retention/promotions/{promotionId}", new
                {
                    PromoName = cleanName,
                    ProductIds = productIds,
                    DiscountPercent = discountPercent,
                    StartDate = startDate.Date.ToString("yyyy-MM-dd"),
                    EndDate = endDate.Date.ToString("yyyy-MM-dd")
                });
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return UsersService.MapApiException(ex);
            }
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
