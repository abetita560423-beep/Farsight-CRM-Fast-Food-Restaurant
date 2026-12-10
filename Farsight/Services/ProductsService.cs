using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace Farsight.Services
{
    public class ProductEditorInput
    {
        public string ProductName { get; set; }
        public int? CategoryId { get; set; }
        public string PriceText { get; set; }
        public bool IsActive { get; set; }
    }

    public class ProductsService
    {
        public async Task<OperationResult<List<ProductItem>>> GetAllAsync()
        {
            try
            {
                var products = await ApiClient.GetAsync<List<ProductItem>>("api/products") ?? new List<ProductItem>();
                return OperationResult<List<ProductItem>>.OkData(products);
            }
            catch (Exception ex)
            {
                return OperationResult<List<ProductItem>>.Fail(ex.Message);
            }
        }

        public async Task<OperationResult<List<PromotionItem>>> GetActiveMenuPromotionsAsync()
        {
            try
            {
                var promos = await ApiClient.GetAsync<List<PromotionItem>>("api/products/active-promotions") ?? new List<PromotionItem>();
                return OperationResult<List<PromotionItem>>.OkData(promos);
            }
            catch (Exception ex)
            {
                return OperationResult<List<PromotionItem>>.Fail(ex.Message);
            }
        }

        public async Task<List<CategoryOption>> GetCategoriesAsync()
        {
            try
            {
                return await ApiClient.GetAsync<List<CategoryOption>>("api/products/categories")
                    ?? new List<CategoryOption>();
            }
            catch
            {
                return new List<CategoryOption>();
            }
        }

        public Dictionary<string, string> ValidateProductInput(
            ProductEditorInput input,
            List<ProductItem> existingProducts,
            int? editingProductId)
        {
            var errors = new Dictionary<string, string>();
            if (input == null)
            {
                errors["name"] = "Product name is required.";
                errors["price"] = "Unit price must be greater than 0.";
                return errors;
            }

            string cleanName = (input.ProductName ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(cleanName))
            {
                errors["name"] = "Product name is required.";
            }
            else if (existingProducts != null)
            {
                bool duplicate = existingProducts.Any(p =>
                    (!editingProductId.HasValue || p.ProductId != editingProductId.Value) &&
                    string.Equals((p.ProductName ?? string.Empty).Trim(), cleanName, StringComparison.OrdinalIgnoreCase));
                if (duplicate)
                {
                    errors["name"] = $"A product named '{cleanName}' already exists.";
                }
            }

            string rawPrice = (input.PriceText ?? string.Empty).Trim();
            if (!TryParseTwoDecimalPrice(rawPrice, out decimal price) || price <= 0m)
            {
                errors["price"] = "Enter a valid price greater than 0 (up to 2 decimals).";
            }

            if (!input.CategoryId.HasValue || input.CategoryId.Value <= 0)
            {
                errors["category"] = "Please select a category.";
            }

            return errors;
        }

        public bool HasChanges(ProductEditorInput initial, ProductEditorInput current)
        {
            if (initial == null || current == null) return true;
            if (!string.Equals((initial.ProductName ?? string.Empty).Trim(), (current.ProductName ?? string.Empty).Trim(), StringComparison.Ordinal))
                return true;
            if ((initial.CategoryId ?? 0) != (current.CategoryId ?? 0))
                return true;
            if (initial.IsActive != current.IsActive)
                return true;

            bool parsedInit = TryParseTwoDecimalPrice(initial.PriceText, out decimal p1);
            bool parsedCur = TryParseTwoDecimalPrice(current.PriceText, out decimal p2);
            if (parsedInit && parsedCur)
            {
                return p1 != p2;
            }
            return !string.Equals((initial.PriceText ?? string.Empty).Trim(), (current.PriceText ?? string.Empty).Trim(), StringComparison.Ordinal);
        }

        public static bool TryParseTwoDecimalPrice(string text, out decimal price)
        {
            price = 0m;
            string clean = (text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(clean)) return false;
            if (!decimal.TryParse(clean, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal parsed))
            {
                return false;
            }
            int dotIdx = clean.IndexOf('.');
            if (dotIdx >= 0 && clean.Length - dotIdx - 1 > 2)
            {
                return false;
            }
            price = Math.Round(parsed, 2);
            return true;
        }

        public List<ProductItem> FilterAndSortProducts(
            List<ProductItem> allProducts,
            string searchText,
            string statusFilter,
            int? categoryIdFilter,
            string sortColumn,
            bool sortAscending)
        {
            IEnumerable<ProductItem> query = allProducts ?? new List<ProductItem>();

            string status = (statusFilter ?? "Active").Trim();
            if (string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(p => p.IsActive);
            }
            else if (string.Equals(status, "Archived", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(p => !p.IsActive);
            }

            if (categoryIdFilter.HasValue && categoryIdFilter.Value > 0)
            {
                int targetCat = categoryIdFilter.Value;
                query = query.Where(p => p.CategoryId.HasValue && p.CategoryId.Value == targetCat);
            }

            string search = (searchText ?? string.Empty).Trim();
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p =>
                    (p.ProductName ?? string.Empty).IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (p.CategoryName ?? string.Empty).IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (p.ActivePromo ?? string.Empty).IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            string col = (sortColumn ?? "ProductName").Trim();
            if (string.Equals(col, "CategoryName", StringComparison.OrdinalIgnoreCase))
            {
                query = sortAscending
                    ? query.OrderBy(p => p.CategoryName).ThenBy(p => p.ProductName)
                    : query.OrderByDescending(p => p.CategoryName).ThenBy(p => p.ProductName);
            }
            else if (string.Equals(col, "UnitPrice", StringComparison.OrdinalIgnoreCase))
            {
                query = sortAscending
                    ? query.OrderBy(p => p.UnitPrice).ThenBy(p => p.ProductName)
                    : query.OrderByDescending(p => p.UnitPrice).ThenBy(p => p.ProductName);
            }
            else if (string.Equals(col, "Status", StringComparison.OrdinalIgnoreCase))
            {
                query = sortAscending
                    ? query.OrderBy(p => p.Status).ThenBy(p => p.ProductName)
                    : query.OrderByDescending(p => p.Status).ThenBy(p => p.ProductName);
            }
            else
            {
                query = sortAscending
                    ? query.OrderBy(p => p.ProductName)
                    : query.OrderByDescending(p => p.ProductName);
            }

            return query.ToList();
        }

        public List<ProductItem> GetPage(
            List<ProductItem> items,
            int requestedPage,
            int pageSize,
            out int totalPages,
            out int clampedPage,
            out int startIndex,
            out int endIndex)
        {
            var source = items ?? new List<ProductItem>();
            int total = source.Count;
            int size = pageSize > 0 ? pageSize : 8;
            totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)size));
            clampedPage = Math.Max(1, Math.Min(requestedPage, totalPages));
            if (total == 0)
            {
                startIndex = 0;
                endIndex = 0;
                return new List<ProductItem>();
            }
            int skip = (clampedPage - 1) * size;
            var pageItems = source.Skip(skip).Take(size).ToList();
            startIndex = skip + 1;
            endIndex = skip + pageItems.Count;
            return pageItems;
        }

        public async Task<OperationResult> SaveProductAsync(
            int? editingProductId,
            ProductEditorInput input,
            List<ProductItem> existingProducts)
        {
            var errors = ValidateProductInput(input, existingProducts, editingProductId);
            if (errors.Count > 0) return OperationResult.FailFields(errors);

            TryParseTwoDecimalPrice(input.PriceText, out decimal price);
            string cleanName = (input.ProductName ?? string.Empty).Trim();

            int? catId = input.CategoryId.HasValue && input.CategoryId.Value > 0 ? input.CategoryId : (int?)null;

            try
            {
                if (!editingProductId.HasValue)
                {
                    await ApiClient.PostAsync<object>("api/products", new
                    {
                        ProductCode = $"PRD-{DateTime.UtcNow:yyMMddHHmmssfff}",
                        ProductName = cleanName,
                        CategoryId = catId,
                        UnitPrice = price,
                        IsActive = true
                    });
                }
                else
                {
                    await ApiClient.PutAsync<object>($"api/products/{editingProductId.Value}", new
                    {
                        ProductName = cleanName,
                        CategoryId = catId,
                        UnitPrice = price,
                        IsActive = input.IsActive
                    });
                }
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                var mapped = UsersService.MapApiException(ex);
                string msg = mapped.FormError ?? ex.Message ?? string.Empty;
                if (msg.IndexOf("already exists", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    msg.IndexOf("duplicate", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    msg.IndexOf("409", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return OperationResult.FailFields(new Dictionary<string, string>
                    {
                        ["name"] = string.IsNullOrWhiteSpace(msg) ? $"A product named '{cleanName}' already exists." : msg
                    });
                }
                return mapped;
            }
        }

        public async Task<OperationResult> ArchiveAsync(int productId)
        {
            try
            {
                await ApiClient.PostAsync<object>($"api/products/{productId}/archive", new { });
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail(ex.Message);
            }
        }
    }
}
