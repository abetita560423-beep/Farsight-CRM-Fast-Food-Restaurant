using Farsight.api.Services;
using Farsight.domain.entities;
using Farsight.infrastructure.data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Farsight.api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class LoginController : ControllerBase
    {
        private readonly MasterCRMDbContext _masterDb;
        private readonly TokenService _tokenService;

        public LoginController(MasterCRMDbContext masterDb, TokenService tokenService)
        {
            _masterDb = masterDb;
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { message = "Email and Password are required." });
            }

            var cleanEmail = request.Email.Trim().ToLower();

            var user = await _masterDb.AppUsers
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email.ToLower() == cleanEmail && u.Password == request.Password);

            if (user == null)
            {
                return Unauthorized(new { message = "Invalid email or password." });
            }

            if (!user.IsActive)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    message = "Login blocked: your user account is inactive. Please contact your company administrator."
                });
            }

            string companyName = "Global Platform";
            if (user.CompanyId.HasValue)
            {
                var company = await _masterDb.Companies
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.CompanyId == user.CompanyId.Value);

                if (company == null || !company.IsActive)
                {
                    return StatusCode(StatusCodes.Status403Forbidden, new
                    {
                        message = "Login blocked: your company account is inactive or suspended."
                    });
                }

                var companyDbs = await _masterDb.CompanyDatabases
                    .AsNoTracking()
                    .Where(d => d.CompanyId == user.CompanyId.Value)
                    .ToListAsync();

                if (companyDbs.Count > 0)
                {
                    var activeDb = companyDbs.FirstOrDefault(d => d.IsActive);
                    if (activeDb == null || SubscriptionPlanLimits.IsSubscriptionInactive(activeDb.CredentialKey))
                    {
                        return StatusCode(StatusCodes.Status403Forbidden, new
                        {
                            message = "Login blocked: your company subscription is inactive. Please contact platform support."
                        });
                    }
                }

                companyName = !string.IsNullOrWhiteSpace(company.CompanyName)
                    ? company.CompanyName
                    : $"Company #{user.CompanyId.Value}";
            }

            var token = _tokenService.GenerateToken(user, companyName);

            var response = new LoginResponse(
                user.UserId,
                user.FullName,
                user.Email,
                user.Role,
                user.CompanyId,
                companyName,
                user.BranchId,
                user.MustChangePassword,
                token);

            return Ok(response);
        }
    }
}
