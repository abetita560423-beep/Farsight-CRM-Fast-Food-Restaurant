using Farsight.api.Attributes;
using Farsight.api.Common;
using Farsight.domain.entities;
using Farsight.infrastructure.services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Farsight.api.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class GetProductCategoriesController : ControllerBase
    {
        private static readonly string[] DefaultFastFoodCategories =
        {
            "Burgers & Sandwiches",
            "Meals",
            "Pasta & Noodles",
            "Soups",
            "Sides",
            "Beverages",
            "Desserts"
        };

        private readonly ITenantDatabaseContextFactory _tenantFactory;

        public GetProductCategoriesController(ITenantDatabaseContextFactory tenantFactory)
        {
            _tenantFactory = tenantFactory;
        }

        [HttpGet("categories")]
        [RoleAuthorize("Admin", "Manager", "Staff")]
        public async Task<IActionResult> GetCategories()
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);
            var existingNames = await tenantDb.Categories
                .AsNoTracking()
                .Select(c => c.Name)
                .ToListAsync();

            var existingSet = new HashSet<string>(
                existingNames.Where(n => !string.IsNullOrWhiteSpace(n)),
                StringComparer.OrdinalIgnoreCase);

            bool addedAny = false;
            foreach (string name in DefaultFastFoodCategories)
            {
                if (!existingSet.Contains(name))
                {
                    tenantDb.Categories.Add(new Category { Name = name });
                    addedAny = true;
                }
            }
            if (addedAny)
            {
                await tenantDb.SaveChangesAsync();
            }

            var categories = await tenantDb.Categories
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new { c.Id, c.Name })
                .ToListAsync();

            return Ok(categories);
        }
    }
}
