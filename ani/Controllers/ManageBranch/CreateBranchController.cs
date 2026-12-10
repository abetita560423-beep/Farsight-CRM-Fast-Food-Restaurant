using Farsight.api.Attributes;
using Farsight.api.Common;
using Farsight.domain.entities;
using Farsight.infrastructure.data;
using Farsight.infrastructure.services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace Farsight.api.Controllers
{
    public class CreateBranchRequest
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
    public class CreateBranchController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;
        private readonly MasterCRMDbContext _masterDb;

        public CreateBranchController(ITenantDatabaseContextFactory tenantFactory, MasterCRMDbContext masterDb)
        {
            _tenantFactory = tenantFactory;
            _masterDb = masterDb;
        }

        [HttpPost("branches")]
        [RoleAuthorize("Admin")]
        public async Task<IActionResult> CreateBranch([FromBody] CreateBranchRequest request)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            if (string.IsNullOrWhiteSpace(request.BranchName))
            {
                return BadRequest(new { message = "Branch Name is required." });
            }

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);
            string code = (request.BranchCode ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(code))
            {
                int nextNum = await tenantDb.Branches.CountAsync() + 1;
                code = $"BR-{nextNum:000}";
                while (await tenantDb.Branches.AnyAsync(b => b.BranchCode == code))
                {
                    nextNum++;
                    code = $"BR-{nextNum:000}";
                }
            }
            else if (code.Length > 20)
            {
                return BadRequest(new { message = "Branch code must be 20 characters or fewer." });
            }
            else if (await tenantDb.Branches.AnyAsync(b => b.BranchCode == code))
            {
                return Conflict(new { message = $"Branch with code '{code}' already exists." });
            }

            string resolvedManagerName = string.IsNullOrWhiteSpace(request.ManagerName) ? "Unassigned" : request.ManagerName.Trim();
            AppUser? managerUser = null;
            if (request.ManagerUserId.HasValue && request.ManagerUserId.Value > 0)
            {
                managerUser = await _masterDb.AppUsers.FirstOrDefaultAsync(u =>
                    u.UserId == request.ManagerUserId.Value &&
                    u.CompanyId == companyId &&
                    u.Role == "Manager");
                if (managerUser != null)
                {
                    resolvedManagerName = managerUser.FullName;
                }
            }

            var branch = new Branch
            {
                BranchCode = code,
                BranchName = request.BranchName.Trim(),
                ManagerName = resolvedManagerName,
                Location = request.Location?.Trim(),
                City = request.City?.Trim(),
                ContactNumber = request.ContactNumber?.Trim(),
                Email = request.Email?.Trim(),
                OpeningTime = string.IsNullOrWhiteSpace(request.OpeningTime) ? "08:00" : request.OpeningTime.Trim(),
                ClosingTime = string.IsNullOrWhiteSpace(request.ClosingTime) ? "22:00" : request.ClosingTime.Trim(),
                OffersDineIn = request.OffersDineIn ?? true,
                OffersTakeOut = request.OffersTakeOut ?? true,
                OffersDelivery = request.OffersDelivery ?? false,
                IsActive = request.IsActive ?? true,
                CreatedDate = DateTime.UtcNow
            };

            tenantDb.Branches.Add(branch);
            await tenantDb.SaveChangesAsync();

            if (managerUser != null)
            {
                managerUser.BranchId = branch.BranchId;
                managerUser.BranchName = branch.BranchName;
                await _masterDb.SaveChangesAsync();
            }

            return Created($"/api/dashboard/branches/{branch.BranchId}", new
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
                branch.CreatedDate,
                TodaySales = 0m,
                TodayOrders = 0,
                StaffCount = managerUser != null ? 1 : 0
            });
        }
    }
}
