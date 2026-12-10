using Farsight.api.Attributes;
using Farsight.api.Common;
using Farsight.domain.entities;
using Farsight.infrastructure.data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace Farsight.api.Controllers
{
    [ApiController]
    [Route("api/employees")]
    [RoleAuthorize("Admin")]
    public class ResetEmployeePasswordController : ControllerBase
    {
        private readonly MasterCRMDbContext _masterDb;

        public ResetEmployeePasswordController(MasterCRMDbContext masterDb)
        {
            _masterDb = masterDb;
        }

        [HttpPost("{id:int}/reset-password")]
        public async Task<IActionResult> ResetPassword(int id, [FromBody] ResetEmployeePasswordRequest request)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            var callerUserId = Request.GetUserIdClaim();
            var employee = await _masterDb.AppUsers.FirstOrDefaultAsync(u => u.UserId == id && u.CompanyId == companyId);
            if (employee == null)
            {
                return NotFound(new { message = $"Employee #{id} not found in your company." });
            }

            if (callerUserId.HasValue && employee.UserId == callerUserId.Value)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "Forbidden: You cannot reset your own owner password here." });
            }

            if (!string.Equals(employee.Role, "Manager", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(employee.Role, "Staff", StringComparison.OrdinalIgnoreCase))
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "Forbidden: Owners cannot reset another Admin password from this screen." });
            }

            if (!CreateEmployeeController.IsStrongPassword(request.TemporaryPassword, out var pwdError))
            {
                return BadRequest(new { message = pwdError });
            }

            employee.Password = request.TemporaryPassword;
            employee.MustChangePassword = true;
            await _masterDb.SaveChangesAsync();

            return Ok(new { message = $"Temporary password reset for '{employee.FullName}'." });
        }
    }
}
