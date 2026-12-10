using System;
using System.Collections.Generic;
using System.Text;

namespace Farsight.domain.entities
{
    public class Order

    {
        public int OrderId { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public string OrderName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }

        public int CompanyId { get; set; }
        public Company? Company { get; set; }
    }
}
