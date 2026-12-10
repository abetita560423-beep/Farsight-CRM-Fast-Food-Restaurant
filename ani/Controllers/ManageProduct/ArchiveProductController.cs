using Farsight.api.Attributes;
using Farsight.api.Common;
using Farsight.infrastructure.services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Farsight.api.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ArchiveProductController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;

        public ArchiveProductController(ITenantDatabaseContextFactory tenantFactory)
        {
            _tenantFactory = tenantFactory;
        }

        [HttpPost("{id:int}/archive")]
        [RoleAuthorize("Admin")]
        public async Task<IActionResult> Archive(int id)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);
            var product = await tenantDb.Products.FindAsync(id);
            if (product == null) return NotFound(new { message = $"Product {id} not found." });

            product.IsActive = false;
            await tenantDb.SaveChangesAsync();
            return Ok(new { message = $"Product '{product.ProductName}' archived." });
        }
    }
}
