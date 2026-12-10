using Farsight.api.Attributes;
using Farsight.api.Common;
using Farsight.api.Services;
using Farsight.domain.entities;
using Farsight.infrastructure.data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;

namespace Farsight.api.Controllers
{
    [ApiController]
    [Route("api/employees")]
    [RoleAuthorize("Admin")]
    public class CreateEmployeeController : ControllerBase
    {
        private readonly MasterCRMDbContext _masterDb;

        public CreateEmployeeController(MasterCRMDbContext masterDb)
        {
            _masterDb = masterDb;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateEmployeeRequest request)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            if (request.CompanyId.HasValue && request.CompanyId.Value != companyId)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "Forbidden: Cannot create employees for another company." });
            }

            if (string.IsNullOrWhiteSpace(request.FullName))
            {
                return BadRequest(new { message = "Full Name is required." });
            }

            if (string.IsNullOrWhiteSpace(request.Email) || !IsValidEmail(request.Email))
            {
                return BadRequest(new { message = "A valid Email Address is required." });
            }

            if (!IsStrongPassword(request.TemporaryPassword, out var pwdError))
            {
                return BadRequest(new { message = pwdError });
            }

            var role = NormalizeAllowedEmployeeRole(request.Role);
            if (role == null)
            {
                return BadRequest(new { message = "Invalid role. Only Manager or Staff roles are allowed." });
            }

            var cleanEmail = request.Email.Trim().ToLower();
            var emailExists = await _masterDb.AppUsers.AnyAsync(u => u.Email.ToLower() == cleanEmail);
            if (emailExists)
            {
                return Conflict(new { message = $"Email '{request.Email.Trim()}' is already registered in the system." });
            }

            var dbEntry = await _masterDb.CompanyDatabases
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.CompanyId == companyId && d.IsActive);

            string? planName = dbEntry?.CredentialKey;
            int? maxUsers = SubscriptionPlanLimits.GetMaxUsers(planName);
            if (maxUsers.HasValue)
            {
                int currentCompanyUsers = await _masterDb.AppUsers.CountAsync(u => u.CompanyId == companyId);
                if (currentCompanyUsers >= maxUsers.Value)
                {
                    return BadRequest(new
                    {
                        message = $"Subscription limit reached: your '{planName}' plan allows a maximum of {maxUsers.Value} user accounts."
                    });
                }
            }

            var employee = new AppUser
            {
                FullName = request.FullName.Trim(),
                Email = request.Email.Trim(),
                Password = request.TemporaryPassword,
                Role = role,
                CompanyId = companyId,
                BranchId = request.BranchId,
                BranchName = string.IsNullOrWhiteSpace(request.Branch) ? null : request.Branch.Trim(),
                MustChangePassword = true,
                IsActive = request.IsActive
            };

            _masterDb.AppUsers.Add(employee);
            await _masterDb.SaveChangesAsync();

            var dto = new EmployeeDto(
                employee.UserId,
                employee.FullName,
                employee.Email,
                employee.Role,
                employee.BranchId,
                employee.BranchName,
                employee.IsActive,
                employee.MustChangePassword);

            return Created($"/api/employees/{employee.UserId}", dto);
        }

        internal static string? NormalizeAllowedEmployeeRole(string? role)
        {
            if (string.Equals(role?.Trim(), "Manager", StringComparison.OrdinalIgnoreCase)) return "Manager";
            if (string.Equals(role?.Trim(), "Staff", StringComparison.OrdinalIgnoreCase)) return "Staff";
            return null;
        }

        internal static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new MailAddress(email.Trim());
                return string.Equals(addr.Address, email.Trim(), StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        internal static bool IsStrongPassword(string? password, out string error)
        {
            error = string.Empty;
            if (string.IsNullOrWhiteSpace(password))
            {
                error = "Temporary password is required.";
                return false;
            }

            bool hasUpper = password.Any(char.IsUpper);
            bool hasLower = password.Any(char.IsLower);
            bool hasDigit = password.Any(char.IsDigit);

            if (password.Length < 8 || !hasUpper || !hasLower || !hasDigit)
            {
                error = "Password must be at least 8 characters and include uppercase, lowercase, and a number.";
                return false;
            }

            return true;
        }
    }
}
