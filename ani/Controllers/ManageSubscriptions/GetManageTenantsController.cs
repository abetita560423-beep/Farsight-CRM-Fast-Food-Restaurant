using Farsight.api.Attributes;
using Farsight.domain.entities;
using Farsight.infrastructure.data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Farsight.api.Controllers
{
    [ApiController]
    [Route("api/tenants")]
    [RoleAuthorize("SuperAdmin")]
    public class GetManageTenantsController : ControllerBase
    {
        private readonly MasterCRMDbContext _masterDb;

        public GetManageTenantsController(MasterCRMDbContext masterDb)
        {
            _masterDb = masterDb;
        }

        [HttpGet("manage")]
        public async Task<IActionResult> GetManageTenants()
        {
            var companies = await _masterDb.Companies.AsNoTracking().OrderBy(c => c.CompanyId).ToListAsync();
            var owners = await _masterDb.AppUsers.AsNoTracking().Where(u => u.Role == "Admin").ToListAsync();
            var databases = await _masterDb.CompanyDatabases.AsNoTracking().ToListAsync();

            var list = companies.Select(c =>
            {
                var owner = owners.FirstOrDefault(o => o.CompanyId == c.CompanyId);
                var db = databases.FirstOrDefault(d => d.CompanyId == c.CompanyId);
                return new TenantOverviewDto(
                    CompanyId: c.CompanyId,
                    CompanyName: c.CompanyName,
                    OwnerName: owner?.FullName ?? "Unassigned",
                    OwnerEmail: owner?.Email ?? "-",
                    SubscriptionPlan: !string.IsNullOrWhiteSpace(db?.CredentialKey) ? db.CredentialKey : "Standard",
                    Status: c.IsActive ? "Active" : "Suspended",
                    Database: db?.DatabaseName ?? "Not Configured",
                    Active: c.IsActive
                );
            }).ToList();

            return Ok(list);
        }
    }
}
