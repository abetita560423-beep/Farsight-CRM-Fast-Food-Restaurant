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
    [Route("api/orders")]
    public class GetOrderByIdController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;

        public GetOrderByIdController(ITenantDatabaseContextFactory tenantFactory)
        {
            _tenantFactory = tenantFactory;
        }

        [HttpGet("{id:int}")]
        [RoleAuthorize("Manager", "Staff", "Admin")]
        public async Task<IActionResult> GetById(int id)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);
            var order = await tenantDb.CustomerOrders
                .AsNoTracking()
                .Include(o => o.Customer)
                .Include(o => o.Promotion)
                .Include(o => o.OrderItems)
                    .ThenInclude(i => i.Product)
                .Where(o => o.CustomerOrderId == id)
                .Select(o => new
                {
                    o.CustomerOrderId,
                    o.OrderCode,
                    o.CustomerId,
                    CustomerName = o.Customer != null ? o.Customer.CustomerName : null,
                    o.PromotionId,
                    PromotionName = o.Promotion != null ? o.Promotion.PromoName : "-",
                    o.DiscountAmount,
                    o.TotalAmount,
                    o.OrderDate,
                    o.IsActive,
                    Items = o.OrderItems.Select(i => new
                    {
                        i.CustomerOrderItemId,
                        i.ProductId,
                        ProductName = i.Product != null ? i.Product.ProductName : null,
                        i.Quantity,
                        i.UnitPrice,
                        i.LineTotal
                    })
                })
                .FirstOrDefaultAsync();

            if (order == null) return NotFound(new { message = $"Order {id} not found." });

            return Ok(order);
        }
    }
}
