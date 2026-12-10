using System;
using System.Collections.Generic;
using System.Text;

namespace Farsight.domain.entities
{
    public class AppUser
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "Staff"; // SuperAdmin, Admin, Manager, Staff
        public int? CompanyId { get; set; } // null for SuperAdmin
        public Company? Company { get; set; }
        public int? BranchId { get; set; }
        public string? BranchName { get; set; }
        public bool MustChangePassword { get; set; } = false;
        public bool IsActive { get; set; } = true;
    }
}
