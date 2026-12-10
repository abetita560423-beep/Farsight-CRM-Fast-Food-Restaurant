using Farsight.api.Attributes;
using Farsight.domain.entities;
using Farsight.infrastructure.data;
using Farsight.infrastructure.services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Farsight.api.Controllers
{
    [ApiController]
    [Route("api/tenants")]
    [RoleAuthorize("SuperAdmin")]
    public class GetTenantDetailsController : ControllerBase
    {
        private readonly MasterCRMDbContext _masterDb;
        private readonly ITenantDatabaseContextFactory _tenantFactory;

        public GetTenantDetailsController(MasterCRMDbContext masterDb, ITenantDatabaseContextFactory tenantFactory)
        {
            _masterDb = masterDb;
            _tenantFactory = tenantFactory;
        }

        [HttpGet("{companyId:int}/details")]
        public async Task<IActionResult> GetTenantDetails(int companyId)
        {
            var company = await _masterDb.Companies.AsNoTracking().FirstOrDefaultAsync(c => c.CompanyId == companyId);
            if (company == null) return NotFound(new { message = $"Company #{companyId} not found." });

            var owner = await _masterDb.AppUsers.AsNoTracking().FirstOrDefaultAsync(u => u.CompanyId == companyId && u.Role == "Admin");
            var db = await _masterDb.CompanyDatabases.AsNoTracking().FirstOrDefaultAsync(d => d.CompanyId == companyId);

            int custCount = 0;
            int prodCount = 0;
            int ordCount = 0;

            try
            {
                await using var tenantDb = await _tenantFactory.CreateAsync(companyId);
                custCount = await tenantDb.Customers.CountAsync();
                prodCount = await tenantDb.Products.CountAsync();
                ordCount = await tenantDb.CustomerOrders.CountAsync();
            }
            catch
            {
                // Tenant DB might be offline or initializing
            }

            var details = new TenantDetailsDto(
                CompanyId: company.CompanyId,
                CompanyName: company.CompanyName,
                CompanyCode: company.CompanyCode,
                CreatedDate: company.CreatedDate,
                IsActive: company.IsActive,
                OwnerName: owner?.FullName ?? "Unassigned",
                OwnerEmail: owner?.Email ?? "-",
                SubscriptionPlan: db?.CredentialKey ?? "Standard",
                DatabaseName: db?.DatabaseName ?? "Not Configured",
                ServerName: db?.ServerName ?? "-",
                CustomerCount: custCount,
                ProductCount: prodCount,
                OrderCount: ordCount
            );

            return Ok(details);
        }
    }
}
