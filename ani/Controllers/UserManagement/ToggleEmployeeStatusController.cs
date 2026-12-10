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
    public class ToggleEmployeeStatusController : ControllerBase
    {
        private readonly MasterCRMDbContext _masterDb;

        public ToggleEmployeeStatusController(MasterCRMDbContext masterDb)
        {
            _masterDb = masterDb;
        }

        [HttpPost("{id:int}/toggle-status")]
        public async Task<IActionResult> ToggleStatus(int id)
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
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "Forbidden: You cannot deactivate your own account." });
            }

            if (!string.Equals(employee.Role, "Manager", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(employee.Role, "Staff", StringComparison.OrdinalIgnoreCase))
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "Forbidden: Owners cannot deactivate another Admin account from this screen." });
            }

            employee.IsActive = !employee.IsActive;
            await _masterDb.SaveChangesAsync();

            return Ok(new EmployeeDto(
                employee.UserId,
                employee.FullName,
                employee.Email,
                employee.Role,
                employee.BranchId,
                employee.BranchName,
                employee.IsActive,
                employee.MustChangePassword));
        }
    }
}
