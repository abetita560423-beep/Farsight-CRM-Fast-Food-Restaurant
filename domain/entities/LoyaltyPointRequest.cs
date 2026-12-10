using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Farsight.domain.entities
{
    public class LoyaltyPointRequest
    {
        public int RequestId { get; set; }
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public int FeedbackId { get; set; }
        public CustomerFeedback? Feedback { get; set; }
        public int BranchId { get; set; }
        public int RequestedByUserId { get; set; }
        public int Points { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected
        public int? ReviewedByUserId { get; set; }
        public DateTime? ReviewedDate { get; set; }
        public string? ReviewNote { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [NotMapped]
        public Guid? SyncId { get; set; }
    }
}
