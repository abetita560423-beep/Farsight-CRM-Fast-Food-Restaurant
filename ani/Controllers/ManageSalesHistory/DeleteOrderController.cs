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
    [Route("api/orders")]
    public class DeleteOrderController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;

        public DeleteOrderController(ITenantDatabaseContextFactory tenantFactory)
        {
            _tenantFactory = tenantFactory;
        }

        [HttpDelete("{id:int}")]
        [RoleAuthorize("Manager")]
        public async Task<IActionResult> Delete(int id)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);
            var order = await tenantDb.CustomerOrders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.CustomerOrderId == id);

            if (order == null) return NotFound(new { message = $"Order {id} not found." });

            tenantDb.CustomerOrders.Remove(order);
            await tenantDb.SaveChangesAsync();

            return Ok(new { message = $"Order {id} deleted successfully." });
        }
    }
}
