using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Farsight.domain.entities
{
    public class CustomerOrder
    {
        public int CustomerOrderId { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public int? BranchId { get; set; }
        public Branch? Branch { get; set; }
        public int? PromotionId { get; set; }
        public Promotion? Promotion { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<CustomerOrderItem> OrderItems { get; set; } = new();

        [NotMapped]
        public Guid? SyncId { get; set; }
    }
}
