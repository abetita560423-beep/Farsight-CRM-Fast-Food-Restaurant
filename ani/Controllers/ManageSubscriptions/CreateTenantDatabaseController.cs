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
    public class CreateTenantDatabaseController : ControllerBase
    {
        private readonly MasterCRMDbContext _masterDb;

        public CreateTenantDatabaseController(MasterCRMDbContext masterDb)
        {
            _masterDb = masterDb;
        }

        [HttpPost("databases")]
        public async Task<IActionResult> CreateDatabase([FromBody] CreateCompanyDatabaseRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.ServerName) || string.IsNullOrWhiteSpace(request.DatabaseName))
            {
                return BadRequest(new { message = "Server Name and Database Name are required." });
            }

            var companyExists = await _masterDb.Companies.AnyAsync(c => c.CompanyId == request.CompanyId);
            if (!companyExists)
            {
                return BadRequest(new { message = $"Company {request.CompanyId} does not exist." });
            }

            var db = new CompanyDatabase
            {
                CompanyId = request.CompanyId,
                ServerName = request.ServerName.Trim(),
                DatabaseName = request.DatabaseName.Trim(),
                UserId = string.IsNullOrWhiteSpace(request.UserId) ? null : request.UserId.Trim(),
                Password = string.IsNullOrWhiteSpace(request.Password) ? null : request.Password.Trim(),
                IsActive = request.IsActive
            };

            _masterDb.CompanyDatabases.Add(db);
            await _masterDb.SaveChangesAsync();

            return Created($"/api/tenants/databases/{db.CompanyDatabaseId}", db);
        }
    }
}
