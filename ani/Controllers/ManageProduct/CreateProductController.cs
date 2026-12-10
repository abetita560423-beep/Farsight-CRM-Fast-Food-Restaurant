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
    [Route("api/products")]
    public class CreateProductController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;

        public CreateProductController(ITenantDatabaseContextFactory tenantFactory)
        {
            _tenantFactory = tenantFactory;
        }

        [HttpPost]
        [RoleAuthorize("Admin")]
        public async Task<IActionResult> Create([FromBody] CreateProductRequest request)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            string cleanName = (request.ProductName ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(cleanName))
            {
                return BadRequest(new { message = "Product Name is required." });
            }

            if (request.UnitPrice <= 0m)
            {
                return BadRequest(new { message = "Unit Price must be greater than 0." });
            }

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);

            bool nameExists = await tenantDb.Products.AnyAsync(p => p.ProductName.ToLower() == cleanName.ToLower());
            if (nameExists)
            {
                return Conflict(new { message = $"A product named '{cleanName}' already exists." });
            }

            var code = string.IsNullOrWhiteSpace(request.ProductCode)
                ? $"PRD-{DateTime.UtcNow:yyMMddHHmmssfff}"
                : request.ProductCode.Trim();

            if (await tenantDb.Products.AnyAsync(p => p.ProductCode == code))
            {
                code = $"PRD-{DateTime.UtcNow:yyMMddHHmmssfff}-{Guid.NewGuid().ToString("N").Substring(0, 4).ToUpperInvariant()}";
            }

            if (!request.CategoryId.HasValue || request.CategoryId.Value <= 0)
            {
                return BadRequest(new { message = "Category is required." });
            }
            bool catExists = await tenantDb.Categories.AnyAsync(c => c.Id == request.CategoryId.Value);
            if (!catExists) return BadRequest(new { message = "Selected category does not exist." });
            int validCategoryId = request.CategoryId.Value;

            var product = new Product
            {
                ProductCode = code,
                ProductName = cleanName,
                UnitPrice = Math.Round(request.UnitPrice, 2),
                CategoryId = validCategoryId,
                IsActive = request.IsActive,
                CreatedDate = DateTime.UtcNow
            };

            tenantDb.Products.Add(product);
            await tenantDb.SaveChangesAsync();

            return Created($"/api/products/{product.ProductId}", product);
        }
    }
}
