using Farsight.api.Attributes;
using Farsight.api.Common;
using Farsight.domain.entities;
using Farsight.infrastructure.services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Farsight.api.Controllers
{
    [ApiController]
    [Route("api/customers")]
    public class UpdateCustomerController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;

        public UpdateCustomerController(ITenantDatabaseContextFactory tenantFactory)
        {
            _tenantFactory = tenantFactory;
        }

        [HttpPut("{id:int}")]
        [RoleAuthorize("Admin", "Manager")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCustomerRequest request)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            if (string.IsNullOrWhiteSpace(request.CustomerName))
            {
                return BadRequest(new { message = "Customer Name is required." });
            }

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);
            var customer = await tenantDb.Customers.FindAsync(id);
            if (customer == null) return NotFound(new { message = $"Customer {id} not found." });

            customer.CustomerName = request.CustomerName.Trim();
            customer.ContactNumber = request.ContactNumber?.Trim();
            customer.EmailAddress = request.EmailAddress?.Trim();
            customer.Address = request.Address?.Trim();
            customer.IsActive = request.IsActive;

            await tenantDb.SaveChangesAsync();
            return Ok(customer);
        }
    }
}
