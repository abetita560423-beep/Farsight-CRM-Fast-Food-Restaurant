using Farsight.api.Attributes;
using Farsight.api.Common;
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
    [Route("api/employees")]
    [RoleAuthorize("Admin")]
    public class GetEmployeesController : ControllerBase
    {
        private readonly MasterCRMDbContext _masterDb;

        public GetEmployeesController(MasterCRMDbContext masterDb)
        {
            _masterDb = masterDb;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            var employees = await _masterDb.AppUsers
                .AsNoTracking()
                .Where(u => u.CompanyId == companyId && (u.Role == "Manager" || u.Role == "Staff"))
                .OrderBy(u => u.UserId)
                .Select(u => new EmployeeDto(
                    u.UserId,
                    u.FullName,
                    u.Email,
                    u.Role,
                    u.BranchId,
                    u.BranchName,
                    u.IsActive,
                    u.MustChangePassword))
                .ToListAsync();

            return Ok(employees);
        }
    }
}
