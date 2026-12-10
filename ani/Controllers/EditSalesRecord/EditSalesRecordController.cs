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
    [Route("api/orders")]
    public class EditSalesRecordController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;

        public EditSalesRecordController(ITenantDatabaseContextFactory tenantFactory)
        {
            _tenantFactory = tenantFactory;
        }

        [HttpPut("{id:int}/status")]
        [RoleAuthorize("Manager", "Staff")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateOrderStatusDto request)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);
            var order = await tenantDb.CustomerOrders.FindAsync(id);
            if (order == null) return NotFound(new { message = $"Order {id} not found." });

            order.IsActive = request.IsActive;
            await tenantDb.SaveChangesAsync();

            return Ok(new { message = "Order status updated successfully.", order.CustomerOrderId, order.IsActive });
        }
    }
}
