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
    public class ResetOwnerPasswordController : ControllerBase
    {
        private readonly MasterCRMDbContext _masterDb;

        public ResetOwnerPasswordController(MasterCRMDbContext masterDb)
        {
            _masterDb = masterDb;
        }

        [HttpPost("{companyId:int}/reset-owner-password")]
        public async Task<IActionResult> ResetOwnerPassword(int companyId, [FromBody] ResetPasswordRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.NewPassword))
            {
                return BadRequest(new { message = "New Password is required." });
            }

            var owner = await _masterDb.AppUsers.FirstOrDefaultAsync(u => u.CompanyId == companyId && u.Role == "Admin");
            if (owner == null) return NotFound(new { message = $"No owner user found for Company #{companyId}." });

            owner.Password = request.NewPassword;
            await _masterDb.SaveChangesAsync();

            return Ok(new { message = $"Owner password for '{owner.Email}' reset successfully." });
        }
    }
}
