using System;

namespace Farsight.domain.entities
{
    public class BusinessAction
    {
        public int ActionId { get; set; }
        public string ActionType { get; set; } = string.Empty; // WinBackOffer, BonusPoints, SlowProductPromo, FollowUpFeedback
        public string Title { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public string InsightSnapshot { get; set; } = string.Empty;
        public int? TargetCustomerId { get; set; }
        public string? TargetCustomerIds { get; set; }
        public int? TargetProductId { get; set; }
        public int? PromotionId { get; set; }
        public Promotion? Promotion { get; set; }
        public int CreatedByUserId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public int? ApprovedByUserId { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string Status { get; set; } = "Planned"; // Planned, Done, Cancelled
        public string? OutcomeNote { get; set; }
    }
}
