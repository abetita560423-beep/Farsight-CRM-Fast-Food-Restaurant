using Farsight.api.Attributes;
using Microsoft.AspNetCore.Mvc;

namespace Farsight.api.Controllers
{
    [ApiController]
    [Route("api/terms")]
    public class UpdateTermsController : ControllerBase
    {
        [HttpPut]
        [RoleAuthorize("SuperAdmin")]
        public IActionResult UpdateTerms([FromBody] UpdateTermsRequest request)
        {
            string clean = (request?.Content ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(clean))
            {
                return BadRequest(new { message = "Terms and Conditions content is required." });
            }

            GetTermsController.CurrentTerms = clean;
            return Ok(new { message = "Terms and Conditions updated.", Content = GetTermsController.CurrentTerms });
        }
    }

    public class UpdateTermsRequest
    {
        public string Content { get; set; } = string.Empty;
    }
}
