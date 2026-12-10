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
    public class GetCustomerByIdController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;

        public GetCustomerByIdController(ITenantDatabaseContextFactory tenantFactory)
        {
            _tenantFactory = tenantFactory;
        }

        [HttpGet("{id:int}")]
        [RoleAuthorize("Admin", "Manager", "Staff")]
        public async Task<IActionResult> GetById(int id)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);
            var customer = await tenantDb.Customers.FindAsync(id);
            if (customer == null) return NotFound(new { message = $"Customer {id} not found." });

            return Ok(customer);
        }
    }
}
