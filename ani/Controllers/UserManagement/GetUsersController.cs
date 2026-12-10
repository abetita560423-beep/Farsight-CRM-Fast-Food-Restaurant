using Farsight.api.Attributes;
using Farsight.api.Common;
using Farsight.domain.entities;
using Farsight.infrastructure.data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Farsight.api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class GetUsersController : ControllerBase
    {
        private readonly MasterCRMDbContext _masterDb;

        public GetUsersController(MasterCRMDbContext masterDb)
        {
            _masterDb = masterDb;
        }

        [HttpGet("users")]
        [RoleAuthorize("SuperAdmin", "Admin")]
        public async Task<IActionResult> GetUsers()
        {
            var callerRole = Request.GetRoleHeader();
            var callerCompanyId = Request.GetCompanyIdHeader();

            var query = _masterDb.AppUsers.AsNoTracking();

            if (!string.Equals(callerRole, "SuperAdmin", StringComparison.OrdinalIgnoreCase))
            {
                if (!callerCompanyId.HasValue)
                {
                    return StatusCode(StatusCodes.Status403Forbidden, new { message = "Missing CompanyId token claim for Admin role." });
                }
                query = query.Where(u => u.CompanyId == callerCompanyId.Value);
            }

            var users = await query
                .OrderBy(u => u.UserId)
                .Select(u => new UserDto(u.UserId, u.FullName, u.Email, u.Role, u.CompanyId, u.IsActive))
                .ToListAsync();

            return Ok(users);
        }
    }
}
