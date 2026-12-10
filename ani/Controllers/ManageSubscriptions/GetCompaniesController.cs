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
    public class GetCompaniesController : ControllerBase
    {
        private readonly MasterCRMDbContext _masterDb;

        public GetCompaniesController(MasterCRMDbContext masterDb)
        {
            _masterDb = masterDb;
        }

        [HttpGet("companies")]
        public async Task<IActionResult> GetCompanies()
        {
            var companies = await _masterDb.Companies
                .AsNoTracking()
                .OrderBy(c => c.CompanyId)
                .ToListAsync();

            return Ok(companies);
        }
    }
}
