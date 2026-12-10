using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations.Schema;

namespace Farsight.domain.entities
{
    public class Customer
    {
        public int CustomerId { get; set; }

        public string CustomerCode { get; set; } = string.Empty;

        public string CustomerName { get; set; } = string.Empty;

        public string? ContactNumber { get; set; }

        public string? EmailAddress { get; set; }

        public string? Address { get; set; }

        public bool IsActive { get; set; } = true;

        public int LoyaltyPoints { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [NotMapped]
        public Guid? SyncId { get; set; }
    }
}