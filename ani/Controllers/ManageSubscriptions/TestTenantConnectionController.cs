using Farsight.api.Attributes;
using Farsight.infrastructure.services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace Farsight.api.Controllers
{
    [ApiController]
    [Route("api/tenants")]
    [RoleAuthorize("SuperAdmin")]
    public class TestTenantConnectionController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;

        public TestTenantConnectionController(ITenantDatabaseContextFactory tenantFactory)
        {
            _tenantFactory = tenantFactory;
        }

        [HttpPost("{companyId:int}/test-connection")]
        public async Task<IActionResult> TestConnection(int companyId)
        {
            try
            {
                await using var tenantDb = await _tenantFactory.CreateAsync(companyId);
                var canConnect = await tenantDb.Database.CanConnectAsync();
                if (!canConnect)
                {
                    return Ok(new { success = false, message = "Database server responded, but cannot connect to the tenant database." });
                }

                var productCount = await tenantDb.Products.CountAsync();
                return Ok(new { success = true, message = $"Connection successful. Tenant database is accessible ({productCount} products)." });
            }
            catch (Exception ex)
            {
                return Ok(new { success = false, message = ex.Message });
            }
        }
    }
}
