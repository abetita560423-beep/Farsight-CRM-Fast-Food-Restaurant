using System;
using System.Collections.Generic;
using System.Text;

namespace Farsight.domain.entities
{
    public class Company
    {
        public int CompanyId { get; set; }
        public string CompanyCode { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
