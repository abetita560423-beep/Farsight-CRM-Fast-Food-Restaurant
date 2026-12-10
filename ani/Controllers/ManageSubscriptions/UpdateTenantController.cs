using Farsight.api.Attributes;
using Farsight.domain.entities;
using Farsight.infrastructure.data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Farsight.api.Controllers
{
    [ApiController]
    [Route("api/tenants")]
    [RoleAuthorize("SuperAdmin")]
    public class UpdateTenantController : ControllerBase
    {
        private readonly MasterCRMDbContext _masterDb;

        public UpdateTenantController(MasterCRMDbContext masterDb)
        {
            _masterDb = masterDb;
        }

        [HttpPut("{companyId:int}")]
        public async Task<IActionResult> UpdateTenant(int companyId, [FromBody] UpdateTenantRequest request)
        {
            var company = await _masterDb.Companies.FirstOrDefaultAsync(c => c.CompanyId == companyId);
            if (company == null) return NotFound(new { message = $"Company #{companyId} not found." });

            if (!string.IsNullOrWhiteSpace(request.CompanyName))
            {
                company.CompanyName = request.CompanyName.Trim();
            }

            if (!string.IsNullOrWhiteSpace(request.SubscriptionPlan))
            {
                var db = await _masterDb.CompanyDatabases.FirstOrDefaultAsync(d => d.CompanyId == companyId);
                if (db != null)
                {
                    db.CredentialKey = request.SubscriptionPlan.Trim();
                }
            }

            await _masterDb.SaveChangesAsync();
            return Ok(new { message = "Tenant details updated successfully." });
        }
    }
}
