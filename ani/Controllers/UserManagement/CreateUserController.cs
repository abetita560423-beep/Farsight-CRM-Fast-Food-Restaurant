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
    [Route("api/auth")]
    public class CreateUserController : ControllerBase
    {
        private readonly MasterCRMDbContext _masterDb;

        public CreateUserController(MasterCRMDbContext masterDb)
        {
            _masterDb = masterDb;
        }

        [HttpPost("users")]
        [RoleAuthorize("SuperAdmin", "Admin")]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request)
        {
            var callerRole = Request.GetRoleHeader();
            var callerCompanyId = Request.GetCompanyIdHeader();

            if (string.IsNullOrWhiteSpace(request.FullName) ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { message = "Full Name, Email, and Password are required." });
            }

            int? targetCompanyId;
            string targetRole = string.IsNullOrWhiteSpace(request.Role) ? "Staff" : request.Role.Trim();

            if (string.Equals(callerRole, "SuperAdmin", StringComparison.OrdinalIgnoreCase))
            {
                targetRole = "Admin";

                if (!request.CompanyId.HasValue || request.CompanyId.Value <= 0)
                {
                    return BadRequest(new { message = "CompanyId is required when registering a tenant Owner." });
                }
                targetCompanyId = request.CompanyId.Value;
            }
            else
            {
                if (!callerCompanyId.HasValue)
                {
                    return StatusCode(StatusCodes.Status403Forbidden, new { message = "Missing CompanyId token claim for Admin role." });
                }
                if (request.CompanyId.HasValue && request.CompanyId.Value != callerCompanyId.Value)
                {
                    return StatusCode(StatusCodes.Status403Forbidden, new { message = "Forbidden: Cannot create users for another company." });
                }
                targetCompanyId = callerCompanyId.Value;

                if (!string.Equals(targetRole, "Manager", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(targetRole, "Staff", StringComparison.OrdinalIgnoreCase))
                {
                    return BadRequest(new { message = "Only Manager or Staff roles are allowed." });
                }
            }

            var cleanEmail = request.Email.Trim().ToLower();
            var existing = await _masterDb.AppUsers.AnyAsync(u => u.Email.ToLower() == cleanEmail);
            if (existing)
            {
                return Conflict(new { message = $"Email '{request.Email}' is already registered." });
            }

            var newUser = new AppUser
            {
                FullName = request.FullName.Trim(),
                Email = request.Email.Trim(),
                Password = request.Password,
                Role = targetRole,
                CompanyId = targetCompanyId,
                IsActive = true
            };

            _masterDb.AppUsers.Add(newUser);
            await _masterDb.SaveChangesAsync();

            var result = new UserDto(newUser.UserId, newUser.FullName, newUser.Email, newUser.Role, newUser.CompanyId, newUser.IsActive);
            return Created($"/api/auth/users/{newUser.UserId}", result);
        }
    }
}
