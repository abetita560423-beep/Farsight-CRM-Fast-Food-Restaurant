using Farsight.api.Attributes;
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
    public class ToggleTenantStatusController : ControllerBase
    {
        private readonly MasterCRMDbContext _masterDb;

        public ToggleTenantStatusController(MasterCRMDbContext masterDb)
        {
            _masterDb = masterDb;
        }

        [HttpPost("{companyId:int}/toggle-status")]
        public async Task<IActionResult> ToggleTenantStatus(int companyId)
        {
            var company = await _masterDb.Companies.FirstOrDefaultAsync(c => c.CompanyId == companyId);
            if (company == null) return NotFound(new { message = $"Company #{companyId} not found." });

            company.IsActive = !company.IsActive;

            var dbs = await _masterDb.CompanyDatabases.Where(d => d.CompanyId == companyId).ToListAsync();
            foreach (var d in dbs)
            {
                d.IsActive = company.IsActive;
            }

            await _masterDb.SaveChangesAsync();
            return Ok(new { message = $"Tenant status changed to {(company.IsActive ? "Active" : "Deactivated")}.", company.IsActive });
        }
    }
}
