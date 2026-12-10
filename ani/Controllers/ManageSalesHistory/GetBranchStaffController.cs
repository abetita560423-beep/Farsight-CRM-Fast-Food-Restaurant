using Farsight.api.Attributes;
using Farsight.api.Common;
using Farsight.infrastructure.data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Farsight.api.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class GetBranchStaffController : ControllerBase
    {
        private readonly MasterCRMDbContext _masterDb;

        public GetBranchStaffController(MasterCRMDbContext masterDb)
        {
            _masterDb = masterDb;
        }

        [HttpGet("staff")]
        [RoleAuthorize("Manager")]
        public async Task<IActionResult> GetBranchStaff()
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            var staff = await _masterDb.AppUsers
                .AsNoTracking()
                .Where(u => u.CompanyId == companyId && u.IsActive && u.Role == "Staff")
                .OrderBy(u => u.FullName)
                .Select(u => new { u.UserId, u.FullName })
                .ToListAsync();

            return Ok(staff);
        }
    }
}
