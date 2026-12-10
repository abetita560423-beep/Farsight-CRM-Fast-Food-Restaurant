using Farsight.api.Attributes;
using Farsight.api.Common;
using Farsight.infrastructure.services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Farsight.api.Controllers
{
    [ApiController]
    [Route("api/customers")]
    public class GetCustomersController : ControllerBase
    {
        public const string WalkInCustomerCode = "WALKIN-000";

        private readonly ITenantDatabaseContextFactory _tenantFactory;

        public GetCustomersController(ITenantDatabaseContextFactory tenantFactory)
        {
            _tenantFactory = tenantFactory;
        }

        [HttpGet]
        [RoleAuthorize("Admin", "Manager", "Staff")]
        public async Task<IActionResult> GetAll()
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);
            var customers = await tenantDb.Customers
                .AsNoTracking()
                .Where(c => c.CustomerCode != WalkInCustomerCode)
                .OrderBy(c => c.CustomerId)
                .ToListAsync();

            return Ok(customers);
        }
    }
}
