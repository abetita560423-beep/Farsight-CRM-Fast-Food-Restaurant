using Farsight.api.Attributes;
using Farsight.api.Common;
using Farsight.infrastructure.data;
using Farsight.infrastructure.services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Farsight.api.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class GetOrdersController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;
        private readonly MasterCRMDbContext _masterDb;

        public GetOrdersController(ITenantDatabaseContextFactory tenantFactory, MasterCRMDbContext masterDb)
        {
            _tenantFactory = tenantFactory;
            _masterDb = masterDb;
        }

        [HttpGet]
        [RoleAuthorize("Manager", "Staff", "Admin")]
        public async Task<IActionResult> GetAll([FromQuery] DateTime? from, [FromQuery] DateTime? to, [FromQuery] string? status, [FromQuery] int? staffUserId)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            if (staffUserId.HasValue && staffUserId.Value > 0)
            {
                var staffOk = await _masterDb.AppUsers.AsNoTracking().AnyAsync(u =>
                    u.UserId == staffUserId.Value &&
                    u.CompanyId == companyId &&
                    u.Role == "Staff" &&
                    u.IsActive);
                if (!staffOk)
                {
                    return BadRequest(new { message = "That staff member is not in your company." });
                }
            }

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);
            var query = tenantDb.CustomerOrders.AsNoTracking().AsQueryable();

            if (from.HasValue)
            {
                var start = from.Value.Date;
                query = query.Where(o => o.OrderDate >= start);
            }

            if (to.HasValue)
            {
                var end = to.Value.Date.AddDays(1);
                query = query.Where(o => o.OrderDate < end);
            }

            if (string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(o => o.IsActive);
            }
            else if (string.Equals(status, "Inactive", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(o => !o.IsActive);
            }

            var orders = await query
                .Include(o => o.Customer)
                .Include(o => o.Promotion)
                .Include(o => o.OrderItems)
                    .ThenInclude(i => i.Product)
                .OrderByDescending(o => o.OrderDate)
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
                .ToListAsync();

            return Ok(orders);
        }
    }
}
