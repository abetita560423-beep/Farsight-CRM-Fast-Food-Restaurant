using Farsight.api.Attributes;
using Farsight.api.Common;
using Farsight.infrastructure.services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Farsight.api.Controllers
{
    [ApiController]
    [Route("api/customers")]
    public class DeleteCustomerController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;

        public DeleteCustomerController(ITenantDatabaseContextFactory tenantFactory)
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
            var customer = await tenantDb.Customers.FindAsync(id);
            if (customer == null) return NotFound(new { message = $"Customer {id} not found." });

            tenantDb.Customers.Remove(customer);
            await tenantDb.SaveChangesAsync();

            return Ok(new { message = $"Customer {id} deleted successfully." });
        }
    }
}
