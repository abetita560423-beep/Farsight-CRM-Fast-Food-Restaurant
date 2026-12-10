using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Web.Script.Serialization;

namespace Farsight
{
    public class CurrentUser
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public int? CompanyId { get; set; }
        public string CompanyName { get; set; }
        public int? BranchId { get; set; }
        public bool MustChangePassword { get; set; }
        public string Token { get; set; }
    }

    public class EmployeeItem
    {
        [Browsable(false)]
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        [Browsable(false)]
        public int? BranchId { get; set; }
        public string Branch { get; set; }
        [Browsable(false)]
        public bool IsActive { get; set; }
        public string Status => IsActive ? "Active" : "Archived";
        [Browsable(false)]
        public bool MustChangePassword { get; set; }
    }

    public class UserItem
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public int? CompanyId { get; set; }
        [Browsable(false)]
        public bool IsActive { get; set; }
        public string Status => IsActive ? "Active" : "Archived";
    }

    public class TenantOverviewItem
    {
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string OwnerName { get; set; }
        public string OwnerEmail { get; set; }
        public string SubscriptionPlan { get; set; }
        public string Status { get; set; }
        public string Database { get; set; }
        [Browsable(false)]
        public bool Active { get; set; }
    }

    public class TenantDetailsItem
    {
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string CompanyCode { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }
        public string OwnerName { get; set; }
        public string OwnerEmail { get; set; }
        public string SubscriptionPlan { get; set; }
        public string DatabaseName { get; set; }
        public string ServerName { get; set; }
        public int CustomerCount { get; set; }
        public int ProductCount { get; set; }
        public int OrderCount { get; set; }
    }

    public class CompanyItem
    {
        public int CompanyId { get; set; }
        public string CompanyCode { get; set; }
        public string CompanyName { get; set; }
        [Browsable(false)]
        public bool IsActive { get; set; }
        public string Status => IsActive ? "Active" : "Archived";
        public DateTime CreatedDate { get; set; }
    }

    public class DatabaseItem
    {
        public int CompanyDatabaseId { get; set; }
        public int CompanyId { get; set; }
        public string ServerName { get; set; }
        public string DatabaseName { get; set; }
        public string UserId { get; set; }
        public string Password { get; set; }
        [Browsable(false)]
        public bool IsActive { get; set; }
        public string Status => IsActive ? "Active" : "Archived";
    }

    public class CustomerItem
    {
        [Browsable(false)]
        public int CustomerId { get; set; }
        [Browsable(false)]
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public string ContactNumber { get; set; }
        public string EmailAddress { get; set; }
        public string Address { get; set; }
        public int LoyaltyPoints { get; set; }
        [Browsable(false)]
        public bool IsActive { get; set; }
        public string Status => IsActive ? "Active" : "Archived";
        [Browsable(false)]
        public DateTime CreatedAt { get; set; }
    }

    public class CategoryOption
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public override string ToString()
        {
            return Name ?? string.Empty;
        }
    }

    public class ProductItem
    {
        [Browsable(false)]
        public int ProductId { get; set; }
        [Browsable(false)]
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        [Browsable(false)]
        public int? CategoryId { get; set; }
        public string CategoryName { get; set; }
        public decimal UnitPrice { get; set; }
        [Browsable(false)]
        public string ActivePromo { get; set; }
        [Browsable(false)]
        public string PromoDetails { get; set; }
        [Browsable(false)]
        public bool HasActivePromo => !string.IsNullOrWhiteSpace(ActivePromo) && ActivePromo != "-";
        [Browsable(false)]
        public bool IsActive { get; set; }
        public string Status => IsActive ? "Active" : "Archived";
        [Browsable(false)]
        public DateTime CreatedDate { get; set; }
    }

    public class OrderItem
    {
        [Browsable(false)]
        public int CustomerOrderId { get; set; }
        public string OrderCode { get; set; }
        [Browsable(false)]
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        [Browsable(false)]
        public int? PromotionId { get; set; }
        public string PromotionName { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime OrderDate { get; set; }
        [Browsable(false)]
        public bool IsActive { get; set; }
        public string Status => IsActive ? "Active" : "Archived";
        public List<OrderItemDetail> Items { get; set; } = new List<OrderItemDetail>();
    }

    public class OrderItemDetail
    {
        public int CustomerOrderItemId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
    }

    public class FeedbackItem
    {
        [Browsable(false)]
        public int FeedbackId { get; set; }
        [Browsable(false)]
        public string FeedbackCode { get; set; }
        [Browsable(false)]
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        [Browsable(false)]
        public int? BranchId { get; set; }
        public string BranchName { get; set; }
        public string FeedbackType { get; set; }
        public string Subject { get; set; }
        public string Comments { get; set; }
        public int? Rating { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        [Browsable(false)]
        public bool HasOpenLoyaltyRequest { get; set; }
    }

    public class LoyaltyPointRequestItem
    {
        [Browsable(false)]
        public int RequestId { get; set; }
        [Browsable(false)]
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        [Browsable(false)]
        public int FeedbackId { get; set; }
        [Browsable(false)]
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        [Browsable(false)]
        public int RequestedByUserId { get; set; }
        public string RequestedByName { get; set; }
        public string FeedbackType { get; set; }
        [Browsable(false)]
        public string FeedbackSubject { get; set; }
        [Browsable(false)]
        public string FeedbackMessage { get; set; }
        public int Points { get; set; }
        public string Reason { get; set; }
        [Browsable(false)]
        public DateTime CreatedDate { get; set; }
        public string CreatedDateText { get; set; }
        public string Status { get; set; }
        public string ReviewNote { get; set; }
        [Browsable(false)]
        public DateTime? ReviewedDate { get; set; }
    }

    public class BranchItem
    {
        public int BranchId { get; set; }
        public string BranchCode { get; set; }
        public string BranchName { get; set; }
        public string ManagerName { get; set; }
        public string Location { get; set; }
        public string City { get; set; }
        public string ContactNumber { get; set; }
        public string Email { get; set; }
        public string OpeningTime { get; set; } = "08:00";
        public string ClosingTime { get; set; } = "22:00";
        public bool OffersDineIn { get; set; } = true;
        public bool OffersTakeOut { get; set; } = true;
        public bool OffersDelivery { get; set; } = false;
        [Browsable(false)]
        public bool Active { get; set; } = true;
        public string Status => Active ? "Active" : "Archived";
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public decimal TodaySales { get; set; }
        public int TodayOrders { get; set; }
        public int StaffCount { get; set; }
    }

    public class PromotionItem
    {
        [Browsable(false)]
        public int PromotionId { get; set; }
        public string PromoCode { get; set; }
        public string PromoName { get; set; }
        [Browsable(false)]
        public List<int> ProductIds { get; set; } = new List<int>();
        public string BundledProducts { get; set; }
        public decimal DiscountPercent { get; set; }
        public DateTime StartDate { get; set; } = DateTime.Today;
        public DateTime EndDate { get; set; } = DateTime.Today.AddDays(30);
        [Browsable(false)]
        public bool Active { get; set; } = true;
        public string Status => Active ? "Active" : "Archived";
    }

    public class RecentOrderDisplayRow
    {
        public string Order { get; set; }
        public string Customer { get; set; }
        public string Branch { get; set; }
        public decimal Total { get; set; }
        public DateTime Date { get; set; }
    }

    public class ProductPerformanceRow
    {
        [Browsable(false)]
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public int UnitsSold { get; set; }
        public decimal Revenue { get; set; }
        public string Share { get; set; }
        [Browsable(false)]
        public bool Active { get; set; }
        public string Status => Active ? "Active" : "Archived";
    }

    public class BranchPerformanceRow
    {
        [Browsable(false)]
        public string BranchCode { get; set; }
        public string BranchName { get; set; }
        public string Manager { get; set; }
        public int OrdersCount { get; set; }
        public decimal TotalSales { get; set; }
        public decimal AvgOrderValue { get; set; }
        public bool Active { get; set; }
    }

    public static class LocalFranchiseStore
    {
        private static readonly JavaScriptSerializer _serializer = new JavaScriptSerializer();

        private static string GetStorePath(int companyId, string kind)
        {
            string dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Farsight");
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            return Path.Combine(dir, $"company_{companyId}_{kind}.json");
        }

        public static List<BranchItem> GetExistingBranches(int companyId)
        {
            var path = GetStorePath(companyId, "branches");
            if (File.Exists(path))
            {
                try
                {
                    var json = File.ReadAllText(path);
                    var items = _serializer.Deserialize<List<BranchItem>>(json);
                    if (items != null) return items;
                }
                catch { }
            }
            return new List<BranchItem>();
        }

        public static List<BranchItem> LoadBranches(int companyId, string defaultBranchName, string defaultManager)
        {
            var path = GetStorePath(companyId, "branches");
            if (File.Exists(path))
            {
                try
                {
                    var json = File.ReadAllText(path);
                    var items = _serializer.Deserialize<List<BranchItem>>(json);
                    if (items != null && items.Count > 0) return items;
                }
                catch { }
            }

            var initial = new List<BranchItem>
            {
                new BranchItem
                {
                    BranchCode = "BR-001",
                    BranchName = string.IsNullOrWhiteSpace(defaultBranchName) ? "Main Branch" : defaultBranchName,
                    ManagerName = string.IsNullOrWhiteSpace(defaultManager) ? "Branch Manager" : defaultManager,
                    Location = "Flagship Store",
                    ContactNumber = "—",
                    Active = true,
                    CreatedDate = DateTime.UtcNow
                }
            };
            SaveBranches(companyId, initial);
            return initial;
        }

        public static void SaveBranches(int companyId, List<BranchItem> items)
        {
            try
            {
                var path = GetStorePath(companyId, "branches");
                File.WriteAllText(path, _serializer.Serialize(items ?? new List<BranchItem>()));
            }
            catch { }
        }

        public static List<PromotionItem> LoadPromotions(int companyId)
        {
            var path = GetStorePath(companyId, "promotions");
            if (File.Exists(path))
            {
                try
                {
                    var json = File.ReadAllText(path);
                    var items = _serializer.Deserialize<List<PromotionItem>>(json);
                    if (items != null) return items;
                }
                catch { }
            }
            return new List<PromotionItem>();
        }

        public static void SavePromotions(int companyId, List<PromotionItem> items)
        {
            try
            {
                var path = GetStorePath(companyId, "promotions");
                File.WriteAllText(path, _serializer.Serialize(items ?? new List<PromotionItem>()));
            }
            catch { }
        }
    }
}
