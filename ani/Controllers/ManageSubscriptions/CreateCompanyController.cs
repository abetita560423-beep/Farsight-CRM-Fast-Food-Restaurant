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
    public class CreateCompanyController : ControllerBase
    {
        private readonly MasterCRMDbContext _masterDb;

        public CreateCompanyController(MasterCRMDbContext masterDb)
        {
            _masterDb = masterDb;
        }

        [HttpPost("companies")]
        public async Task<IActionResult> CreateCompany([FromBody] CreateCompanyRequest request)
        {
            var code = request.CompanyCode?.Trim();
            if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(request.CompanyName))
            {
                return BadRequest(new { message = "Company Code and Company Name are required." });
            }

            var existing = await _masterDb.Companies.AnyAsync(c => c.CompanyCode == code);
            if (existing)
            {
                return Conflict(new { message = $"Company with code '{code}' already exists." });
            }

            var company = new Company
            {
                CompanyCode = code,
                CompanyName = request.CompanyName.Trim(),
                IsActive = request.IsActive,
                CreatedDate = DateTime.UtcNow
            };

            _masterDb.Companies.Add(company);
            await _masterDb.SaveChangesAsync();

            return Created($"/api/tenants/companies/{company.CompanyId}", company);
        }
    }
}
