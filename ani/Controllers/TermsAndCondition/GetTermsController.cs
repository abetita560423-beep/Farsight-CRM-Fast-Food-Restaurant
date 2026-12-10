using Farsight.api.Attributes;
using Microsoft.AspNetCore.Mvc;
using System;

namespace Farsight.api.Controllers
{
    [ApiController]
    [Route("api/terms")]
    public class GetTermsController : ControllerBase
    {
        internal static string CurrentTerms =
            "Farsight CRM Franchise Platform Terms and Conditions: " +
            "All tenant companies must maintain accurate customer, sales, and branch records " +
            "and comply with company data privacy and loyalty program policies.";

        [HttpGet]
        [RoleAuthorize("SuperAdmin", "Admin", "Manager", "Staff")]
        public IActionResult GetTerms()
        {
            return Ok(new
            {
                Version = "1.0",
                UpdatedAt = DateTime.UtcNow.ToString("MMM dd, yyyy"),
                Content = CurrentTerms
            });
        }
    }
}
