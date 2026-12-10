using Farsight.api.Attributes;
using Farsight.api.Common;
using Farsight.infrastructure.services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Farsight.api.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class DeleteProductController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;

        public DeleteProductController(ITenantDatabaseContextFactory tenantFactory)
        {
            _tenantFactory = tenantFactory;
        }

        [HttpDelete("{id:int}")]
        [RoleAuthorize("Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);
            var product = await tenantDb.Products.FindAsync(id);
            if (product == null) return NotFound(new { message = $"Product {id} not found." });

            try
            {
                tenantDb.Products.Remove(product);
                await tenantDb.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict(new { message = "Cannot delete this product because it is referenced by existing orders or promotions. Deactivate it instead." });
            }

            return Ok(new { message = $"Product {id} deleted successfully." });
        }
    }
}
