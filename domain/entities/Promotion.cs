using System;
using System.Collections.Generic;

namespace Farsight.domain.entities
{
    public class Promotion
    {
        public int PromotionId { get; set; }
        public string PromoCode { get; set; } = string.Empty;
        public string PromoName { get; set; } = string.Empty;
        public string BundledProducts { get; set; } = string.Empty;
        public decimal DiscountPercent { get; set; }
        public decimal? FixedPrice { get; set; }
        public string? TargetSegment { get; set; }
        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        public DateTime EndDate { get; set; } = DateTime.UtcNow.AddDays(30);
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<PromotionItem> Items { get; set; } = new();
    }
}
