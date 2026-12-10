using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations.Schema;

namespace Farsight.domain.entities
{
    public class CustomerOrderItem
    {
        public int CustomerOrderItemId { get; set; }
        public int CustomerOrderId { get; set; }
        public CustomerOrder? CustomerOrder { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }

        [NotMapped]
        public Guid? SyncId { get; set; }
    }
}