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
    public class UpdateEmployeeController : ControllerBase
    {
        private readonly MasterCRMDbContext _masterDb;

        public UpdateEmployeeController(MasterCRMDbContext masterDb)
        {
            _masterDb = masterDb;
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateEmployeeRequest request)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            if (request.CompanyId.HasValue && request.CompanyId.Value != companyId)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "Forbidden: Cannot modify employees of another company." });
            }

            var callerUserId = Request.GetUserIdClaim();
            var employee = await _masterDb.AppUsers.FirstOrDefaultAsync(u => u.UserId == id && u.CompanyId == companyId);
            if (employee == null)
            {
                return NotFound(new { message = $"Employee #{id} not found in your company." });
            }

            if (callerUserId.HasValue && employee.UserId == callerUserId.Value)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "Forbidden: You cannot edit your own owner account from this screen." });
            }

            if (!string.Equals(employee.Role, "Manager", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(employee.Role, "Staff", StringComparison.OrdinalIgnoreCase))
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "Forbidden: Owners cannot modify another Admin account from this screen." });
            }

            if (string.IsNullOrWhiteSpace(request.FullName))
            {
                return BadRequest(new { message = "Full Name is required." });
            }

            if (string.IsNullOrWhiteSpace(request.Email) || !CreateEmployeeController.IsValidEmail(request.Email))
            {
                return BadRequest(new { message = "A valid Email Address is required." });
            }

            var role = CreateEmployeeController.NormalizeAllowedEmployeeRole(request.Role);
            if (role == null)
            {
                return BadRequest(new { message = "Invalid role. Only Manager or Staff roles are allowed." });
            }

            var cleanEmail = request.Email.Trim().ToLower();
            var duplicateEmail = await _masterDb.AppUsers.AnyAsync(u => u.UserId != id && u.Email.ToLower() == cleanEmail);
            if (duplicateEmail)
            {
                return Conflict(new { message = $"Email '{request.Email.Trim()}' is already registered in the system." });
            }

            employee.FullName = request.FullName.Trim();
            employee.Email = request.Email.Trim();
            employee.Role = role;
            employee.BranchId = request.BranchId;
            employee.BranchName = string.IsNullOrWhiteSpace(request.Branch) ? null : request.Branch.Trim();
            employee.IsActive = request.IsActive;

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
