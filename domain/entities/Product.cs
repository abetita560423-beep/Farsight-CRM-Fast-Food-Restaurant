using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Farsight.domain.entities
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int? CategoryId { get; set; }
        public Category? Category { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [NotMapped]
        public Guid? SyncId { get; set; }
    }
}
