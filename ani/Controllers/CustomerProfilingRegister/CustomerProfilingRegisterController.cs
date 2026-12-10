using Farsight.api.Attributes;
using Farsight.api.Common;
using Farsight.domain.entities;
using Farsight.infrastructure.services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace Farsight.api.Controllers
{
    [ApiController]
    [Route("api/customers")]
    public class CustomerProfilingRegisterController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;

        public CustomerProfilingRegisterController(ITenantDatabaseContextFactory tenantFactory)
        {
            _tenantFactory = tenantFactory;
        }

        [HttpPost]
        [RoleAuthorize("Admin", "Staff")]
        public async Task<IActionResult> Create([FromBody] CreateCustomerRequest request)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            if (string.IsNullOrWhiteSpace(request.CustomerName))
            {
                return BadRequest(new { message = "Customer Name is required." });
            }

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);

            int registeredCount = await tenantDb.Customers.CountAsync(c => c.CustomerCode != GetCustomersController.WalkInCustomerCode);
            int suffix = registeredCount + 1;
            string customerCode = $"CUST-{suffix:D5}";

            while (await tenantDb.Customers.AnyAsync(c => c.CustomerCode == customerCode))
            {
                suffix++;
                customerCode = $"CUST-{suffix:D5}";
            }

            var customer = new Customer
            {
                CustomerCode = customerCode,
                CustomerName = request.CustomerName.Trim(),
                ContactNumber = request.ContactNumber?.Trim(),
                EmailAddress = request.EmailAddress?.Trim(),
                Address = request.Address?.Trim(),
                IsActive = request.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            tenantDb.Customers.Add(customer);
            await tenantDb.SaveChangesAsync();

            return Created($"/api/customers/{customer.CustomerId}", customer);
        }
    }
}
