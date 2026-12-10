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
    public class UpdateProductController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;

        public UpdateProductController(ITenantDatabaseContextFactory tenantFactory)
        {
            _tenantFactory = tenantFactory;
        }

        [HttpPut("{id:int}")]
        [RoleAuthorize("Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateProductRequest request)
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
            var product = await tenantDb.Products.FindAsync(id);
            if (product == null) return NotFound(new { message = $"Product {id} not found." });

            bool nameExists = await tenantDb.Products.AnyAsync(p => p.ProductId != id && p.ProductName.ToLower() == cleanName.ToLower());
            if (nameExists)
            {
                return Conflict(new { message = $"A product named '{cleanName}' already exists." });
            }

            if (!request.CategoryId.HasValue || request.CategoryId.Value <= 0)
            {
                return BadRequest(new { message = "Category is required." });
            }
            bool catExists = await tenantDb.Categories.AnyAsync(c => c.Id == request.CategoryId.Value);
            if (!catExists) return BadRequest(new { message = "Selected category does not exist." });
            int validCategoryId = request.CategoryId.Value;

            product.ProductName = cleanName;
            product.UnitPrice = Math.Round(request.UnitPrice, 2);
            product.CategoryId = validCategoryId;
            product.IsActive = request.IsActive;

            await tenantDb.SaveChangesAsync();
            return Ok(product);
        }
    }
}
