using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations.Schema;

namespace Farsight.domain.entities
{
    public class CustomerFeedback
    {
        public int FeedbackId { get; set; }
        public string FeedbackCode { get; set; } = string.Empty;
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public int? BranchId { get; set; }
        public string FeedbackType { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Comments { get; set; } = string.Empty;
        public int? Rating { get; set; }
        public string Status { get; set; } = "Open";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [NotMapped]
        public Guid? SyncId { get; set; }
    }
}
