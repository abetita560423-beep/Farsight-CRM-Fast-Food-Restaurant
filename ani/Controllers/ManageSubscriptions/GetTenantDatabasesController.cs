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
    public class GetTenantDatabasesController : ControllerBase
    {
        private readonly MasterCRMDbContext _masterDb;

        public GetTenantDatabasesController(MasterCRMDbContext masterDb)
        {
            _masterDb = masterDb;
        }

        [HttpGet("databases")]
        public async Task<IActionResult> GetDatabases()
        {
            var databases = await _masterDb.CompanyDatabases
                .AsNoTracking()
                .Include(d => d.Company)
                .OrderBy(d => d.CompanyDatabaseId)
                .ToListAsync();

            return Ok(databases);
        }
    }
}
