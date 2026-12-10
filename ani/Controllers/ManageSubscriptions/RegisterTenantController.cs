using Farsight.api.Attributes;
using Farsight.domain.entities;
using Farsight.infrastructure.data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace Farsight.api.Controllers
{
    [ApiController]
    [Route("api/tenants")]
    [RoleAuthorize("SuperAdmin")]
    public class RegisterTenantController : ControllerBase
    {
        private readonly MasterCRMDbContext _masterDb;

        public RegisterTenantController(MasterCRMDbContext masterDb)
        {
            _masterDb = masterDb;
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterTenant([FromBody] RegisterTenantRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.CompanyName) ||
                string.IsNullOrWhiteSpace(request.CompanyCode) ||
                string.IsNullOrWhiteSpace(request.OwnerFullName) ||
                string.IsNullOrWhiteSpace(request.OwnerEmail) ||
                string.IsNullOrWhiteSpace(request.TemporaryPassword))
            {
                return BadRequest(new { message = "Company Name, Code, Owner Full Name, Owner Email, and Temporary Password are required." });
            }

            var code = request.CompanyCode.Trim();
            var codeExists = await _masterDb.Companies.AnyAsync(c => c.CompanyCode == code);
            if (codeExists)
            {
                return Conflict(new { message = $"Company with code '{code}' already exists." });
            }

            var cleanEmail = request.OwnerEmail.Trim().ToLower();
            var emailExists = await _masterDb.AppUsers.AnyAsync(u => u.Email.ToLower() == cleanEmail);
            if (emailExists)
            {
                return Conflict(new { message = $"Owner email '{request.OwnerEmail}' is already registered." });
            }

            var company = new Company
            {
                CompanyCode = code,
                CompanyName = request.CompanyName.Trim(),
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };
            _masterDb.Companies.Add(company);
            await _masterDb.SaveChangesAsync();

            var owner = new AppUser
            {
                FullName = request.OwnerFullName.Trim(),
                Email = request.OwnerEmail.Trim(),
                Password = request.TemporaryPassword,
                Role = "Admin",
                CompanyId = company.CompanyId,
                IsActive = true
            };
            _masterDb.AppUsers.Add(owner);

            var plan = string.IsNullOrWhiteSpace(request.SubscriptionPlan) ? "Standard" : request.SubscriptionPlan.Trim();
            var db = new CompanyDatabase
            {
                CompanyId = company.CompanyId,
                ServerName = ".\\SQLEXPRESS",
                DatabaseName = $"Farsight_Tenant_{code}",
                CredentialKey = plan,
                IsActive = true
            };
            _masterDb.CompanyDatabases.Add(db);

            await _masterDb.SaveChangesAsync();

            return Ok(new
            {
                message = "Tenant registered successfully.",
                company.CompanyId,
                company.CompanyName,
                OwnerName = owner.FullName,
                OwnerEmail = owner.Email,
                SubscriptionPlan = plan,
                DatabaseName = db.DatabaseName
            });
        }
    }
}
