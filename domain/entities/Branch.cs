using System;

namespace Farsight.domain.entities
{
    public class Branch
    {
        public int BranchId { get; set; }
        public string BranchCode { get; set; } = string.Empty;
        public string BranchName { get; set; } = string.Empty;
        public string? ManagerName { get; set; }
        public string? Location { get; set; }
        public string? City { get; set; }
        public string? ContactNumber { get; set; }
        public string? Email { get; set; }
        public string? OpeningTime { get; set; }
        public string? ClosingTime { get; set; }
        public bool? OffersDineIn { get; set; }
        public bool? OffersTakeOut { get; set; }
        public bool? OffersDelivery { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
