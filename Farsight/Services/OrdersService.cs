using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Farsight.Services
{
    public class OrderFormLookups
    {
        public List<string> CustomerChoices { get; set; } = new List<string>();
        public List<string> ProductChoices { get; set; } = new List<string>();
    }

    public class OrderCartLine
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal LineTotal => UnitPrice * Quantity;
    }

    public class OrderPromoPreview
    {
        public decimal Subtotal { get; set; }
        public decimal PromoDiscount { get; set; }
        public decimal PointsDiscount { get; set; }
        public decimal DiscountAmount => PromoDiscount + PointsDiscount;
        public decimal FinalTotal { get; set; }
        public int MaxRedeemablePoints { get; set; }
        public int? AppliedPromoId { get; set; }
        public string AppliedPromoName { get; set; }
    }

    public class OrderDialogData
    {
        public List<CustomerItem> Customers { get; set; } = new List<CustomerItem>();
        public List<ProductItem> Products { get; set; } = new List<ProductItem>();
        public List<PromotionItem> ActivePromotions { get; set; } = new List<PromotionItem>();
    }

    public class OrdersService
    {
        public async Task<OperationResult<List<OrderItem>>> GetAllAsync()
        {
            try
            {
                var orders = await ApiClient.GetAsync<List<OrderItem>>("api/orders") ?? new List<OrderItem>();
                return OperationResult<List<OrderItem>>.OkData(orders);
            }
            catch (Exception ex)
            {
                return OperationResult<List<OrderItem>>.Fail(ex.Message);
            }
        }

        public async Task<OrderDialogData> GetOrderDialogDataAsync()
        {
            List<CustomerItem> customers = await SafeGetListAsync<CustomerItem>("api/customers");
            List<ProductItem> products = await SafeGetListAsync<ProductItem>("api/products");
            List<PromotionItem> activePromos = await SafeGetListAsync<PromotionItem>("api/products/active-promotions");

            return new OrderDialogData
            {
                Customers = customers.Where(c => c.IsActive).ToList(),
                Products = products.Where(p => p.IsActive).ToList(),
                ActivePromotions = activePromos
            };
        }

        public const decimal MaxLoyaltyDiscountRatio = 0.50m;

        public OrderPromoPreview CalculatePromoPreview(
            List<OrderCartLine> lines,
            List<PromotionItem> activePromotions,
            int redeemPoints = 0,
            int? selectedPromotionId = null)
        {
            if (lines == null || lines.Count == 0)
            {
                return new OrderPromoPreview { Subtotal = 0m, PromoDiscount = 0m, PointsDiscount = 0m, FinalTotal = 0m, MaxRedeemablePoints = 0, AppliedPromoName = string.Empty };
            }

            decimal subtotal = lines.Sum(l => l.LineTotal);
            var productMap = lines.GroupBy(l => l.ProductId).ToDictionary(g => g.Key, g => g.First().UnitPrice);
            var orderProductSet = new HashSet<int>(productMap.Keys);

            PromotionItem bestPromo = null;
            decimal bestDiscount = 0m;

            if (activePromotions != null)
            {
                foreach (var promo in activePromotions)
                {
                    if (selectedPromotionId.HasValue && selectedPromotionId.Value > 0 && promo.PromotionId != selectedPromotionId.Value)
                    {
                        continue;
                    }

                    var requiredIds = promo.ProductIds != null ? promo.ProductIds.Distinct().ToList() : new List<int>();
                    if (requiredIds.Count == 0 || !requiredIds.All(id => orderProductSet.Contains(id)))
                    {
                        continue;
                    }

                    decimal discount = 0m;
                    if (promo.DiscountPercent > 0m)
                    {
                        decimal bundleBase = requiredIds.Sum(id => productMap[id]);
                        discount = Math.Round(bundleBase * (Math.Min(100m, promo.DiscountPercent) / 100m), 2);
                    }

                    if (bestPromo == null || discount > bestDiscount)
                    {
                        bestPromo = promo;
                        bestDiscount = Math.Min(subtotal, discount);
                    }
                }
            }

            decimal promoDisc = bestPromo != null ? bestDiscount : 0m;
            decimal afterPromo = Math.Max(0m, subtotal - promoDisc);
            int maxUsablePoints = (int)Math.Floor(afterPromo * MaxLoyaltyDiscountRatio);
            int appliedPoints = redeemPoints > 0 ? Math.Min(redeemPoints, maxUsablePoints) : 0;
            decimal pointsDisc = appliedPoints;

            return new OrderPromoPreview
            {
                Subtotal = subtotal,
                PromoDiscount = promoDisc,
                PointsDiscount = pointsDisc,
                FinalTotal = Math.Max(0m, afterPromo - pointsDisc),
                MaxRedeemablePoints = maxUsablePoints,
                AppliedPromoId = bestPromo != null ? (int?)bestPromo.PromotionId : null,
                AppliedPromoName = bestPromo != null ? bestPromo.PromoName : string.Empty
            };
        }

        public async Task<OperationResult> CreateMultiItemAsync(int? customerId, List<OrderCartLine> lines, int redeemPoints = 0, int? selectedPromotionId = null)
        {
            var errors = new Dictionary<string, string>();
            if (lines == null || lines.Count == 0) errors["items"] = "Add at least one menu item to the order.";
            if (redeemPoints < 0) errors["points"] = "Redeemed points cannot be negative.";
            if (!customerId.HasValue && redeemPoints > 0) errors["points"] = "Walk-in customers cannot redeem loyalty points.";
            if (errors.Count > 0) return OperationResult.FailFields(errors);

            var mergedItems = lines
                .GroupBy(l => l.ProductId)
                .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) })
                .ToList();

            try
            {
                await ApiClient.PostAsync<object>("api/orders", new
                {
                    OrderCode = (string)null,
                    CustomerId = customerId,
                    PromotionId = selectedPromotionId,
                    Items = mergedItems,
                    RedeemPoints = customerId.HasValue ? redeemPoints : 0
                });
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return UsersService.MapApiException(ex);
            }
        }

        public async Task<OrderFormLookups> GetOrderFormLookupsAsync()
        {
            List<CustomerItem> customers = await SafeGetListAsync<CustomerItem>("api/customers");
            List<ProductItem> products = await SafeGetListAsync<ProductItem>("api/products");

            return new OrderFormLookups
            {
                CustomerChoices = customers.Select(c => $"{c.CustomerId} - {c.CustomerName} ({c.CustomerCode})").ToList(),
                ProductChoices = products.Select(p => $"{p.ProductId} - {p.ProductName} (₱{p.UnitPrice:N2})").ToList()
            };
        }

        public async Task<OperationResult> CreateAsync(string orderCode, string customerSelection, string productSelection, decimal quantity)
        {
            var errors = new Dictionary<string, string>();
            int custId = UsersService.ParseLeadingInt(customerSelection, 0);
            int prodId = UsersService.ParseLeadingInt(productSelection, 0);

            if (string.IsNullOrWhiteSpace(orderCode)) errors["orderCode"] = "Order Code is required.";
            if (custId <= 0) errors["customer"] = "Select or enter a valid Customer ID.";
            if (prodId <= 0) errors["product"] = "Select or enter a valid Product ID.";
            if (errors.Count > 0) return OperationResult.FailFields(errors);

            try
            {
                await ApiClient.PostAsync<object>("api/orders", new
                {
                    OrderCode = orderCode.Trim(),
                    CustomerId = custId,
                    Items = new[]
                    {
                        new { ProductId = prodId, Quantity = (int)quantity }
                    }
                });
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return UsersService.MapApiException(ex);
            }
        }

        public async Task<OperationResult> ToggleStatusAsync(int orderId, bool currentIsActive)
        {
            try
            {
                await ApiClient.PutAsync<object>($"api/orders/{orderId}/status", new { IsActive = !currentIsActive });
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail(ex.Message);
            }
        }

        public async Task<OperationResult> DeleteAsync(int orderId)
        {
            try
            {
                await ApiClient.DeleteAsync($"api/orders/{orderId}");
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail(ex.Message);
            }
        }

        private static async Task<List<T>> SafeGetListAsync<T>(string endpoint)
        {
            try { return await ApiClient.GetAsync<List<T>>(endpoint) ?? new List<T>(); }
            catch { return new List<T>(); }
        }
    }
}
