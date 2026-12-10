using Farsight.api.Attributes;
using Farsight.api.Common;
using Farsight.infrastructure.data;
using Farsight.infrastructure.services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Farsight.api.Controllers
{
    public class UpdateBranchRequest
    {
        public string? BranchCode { get; set; }
        public string BranchName { get; set; } = string.Empty;
        public string? ManagerName { get; set; }
        public int? ManagerUserId { get; set; }
        public string? Location { get; set; }
        public string? City { get; set; }
        public string? ContactNumber { get; set; }
        public string? Email { get; set; }
        public string? OpeningTime { get; set; }
        public string? ClosingTime { get; set; }
        public bool? OffersDineIn { get; set; }
        public bool? OffersTakeOut { get; set; }
        public bool? OffersDelivery { get; set; }
        public bool? IsActive { get; set; }
    }

    [ApiController]
    [Route("api/dashboard")]
    public class UpdateBranchController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;
        private readonly MasterCRMDbContext _masterDb;

        public UpdateBranchController(ITenantDatabaseContextFactory tenantFactory, MasterCRMDbContext masterDb)
        {
            _tenantFactory = tenantFactory;
            _masterDb = masterDb;
        }

        [HttpPut("branches/{id:int}")]
        [RoleAuthorize("Admin")]
        public async Task<IActionResult> UpdateBranch(int id, [FromBody] UpdateBranchRequest request)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            if (string.IsNullOrWhiteSpace(request.BranchName))
            {
                return BadRequest(new { message = "Branch Name is required." });
            }

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);
            var branch = await tenantDb.Branches.FirstOrDefaultAsync(b => b.BranchId == id);
            if (branch == null) return NotFound(new { message = "Branch not found." });

            string code = string.IsNullOrWhiteSpace(request.BranchCode) ? branch.BranchCode : request.BranchCode.Trim();
            if (code.Length > 20)
            {
                return BadRequest(new { message = "Branch code must be 20 characters or fewer." });
            }
            if (await tenantDb.Branches.AnyAsync(b => b.BranchId != id && b.BranchCode == code))
            {
                return Conflict(new { message = $"Branch with code '{code}' already exists." });
            }

            string newName = request.BranchName.Trim();
            bool nameChanged = !string.Equals(branch.BranchName, newName, StringComparison.Ordinal);

            string resolvedManagerName = string.IsNullOrWhiteSpace(request.ManagerName) ? "Unassigned" : request.ManagerName.Trim();
            if (request.ManagerUserId.HasValue)
            {
                if (request.ManagerUserId.Value > 0)
                {
                    var mgr = await _masterDb.AppUsers.FirstOrDefaultAsync(u =>
                        u.UserId == request.ManagerUserId.Value &&
                        u.CompanyId == companyId &&
                        u.Role == "Manager");
                    if (mgr != null)
                    {
                        mgr.BranchId = branch.BranchId;
                        mgr.BranchName = newName;
                        resolvedManagerName = mgr.FullName;
                        await _masterDb.SaveChangesAsync();
                    }
                }
                else
                {
                    resolvedManagerName = "Unassigned";
                }
            }

            branch.BranchCode = code;
            branch.BranchName = newName;
            branch.ManagerName = resolvedManagerName;
            branch.Location = request.Location?.Trim();
            branch.City = request.City?.Trim();
            branch.ContactNumber = request.ContactNumber?.Trim();
            branch.Email = request.Email?.Trim();
            branch.OpeningTime = string.IsNullOrWhiteSpace(request.OpeningTime) ? "08:00" : request.OpeningTime.Trim();
            branch.ClosingTime = string.IsNullOrWhiteSpace(request.ClosingTime) ? "22:00" : request.ClosingTime.Trim();
            if (request.OffersDineIn.HasValue) branch.OffersDineIn = request.OffersDineIn.Value;
            if (request.OffersTakeOut.HasValue) branch.OffersTakeOut = request.OffersTakeOut.Value;
            if (request.OffersDelivery.HasValue) branch.OffersDelivery = request.OffersDelivery.Value;
            if (request.IsActive.HasValue) branch.IsActive = request.IsActive.Value;

            await tenantDb.SaveChangesAsync();

            if (nameChanged)
            {
                var assignedUsers = await _masterDb.AppUsers
                    .Where(u => u.CompanyId == companyId && u.BranchId == id)
                    .ToListAsync();
                foreach (var u in assignedUsers)
                {
                    u.BranchName = newName;
                }
                if (assignedUsers.Count > 0)
                {
                    await _masterDb.SaveChangesAsync();
                }
            }

            return Ok(new
            {
                branch.BranchId,
                branch.BranchCode,
                branch.BranchName,
                branch.ManagerName,
                branch.Location,
                branch.City,
                branch.ContactNumber,
                branch.Email,
                OpeningTime = branch.OpeningTime ?? "08:00",
                ClosingTime = branch.ClosingTime ?? "22:00",
                OffersDineIn = branch.OffersDineIn ?? true,
                OffersTakeOut = branch.OffersTakeOut ?? true,
                OffersDelivery = branch.OffersDelivery ?? false,
                Active = branch.IsActive,
                branch.CreatedDate
            });
        }
    }
}
