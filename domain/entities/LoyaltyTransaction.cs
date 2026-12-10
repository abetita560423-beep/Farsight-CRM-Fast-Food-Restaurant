using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Farsight.domain.entities
{
    public class LoyaltyTransaction
    {
        public int TransactionId { get; set; }
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public int Points { get; set; }
        public string Type { get; set; } = "Bonus"; // Earned, Redeemed, Bonus, Adjusted
        public string Reason { get; set; } = string.Empty;
        public int? RequestId { get; set; }
        public LoyaltyPointRequest? Request { get; set; }
        public int CreatedByUserId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [NotMapped]
        public Guid? SyncId { get; set; }
    }
}
