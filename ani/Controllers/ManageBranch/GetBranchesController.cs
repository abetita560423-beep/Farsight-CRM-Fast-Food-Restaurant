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
    [ApiController]
    [Route("api/dashboard")]
    public class GetBranchesController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;
        private readonly MasterCRMDbContext _masterDb;

        public GetBranchesController(ITenantDatabaseContextFactory tenantFactory, MasterCRMDbContext masterDb)
        {
            _tenantFactory = tenantFactory;
            _masterDb = masterDb;
        }

        [HttpGet("branches")]
        [RoleAuthorize("Admin", "Manager", "Staff")]
        public async Task<IActionResult> GetBranches()
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);
            var branchRows = await tenantDb.Branches
                .AsNoTracking()
                .OrderBy(b => b.BranchId)
                .ToListAsync();

            var todayStart = DateTime.Today;
            var tomorrowStart = todayStart.AddDays(1);
            var todayByBranch = await tenantDb.CustomerOrders
                .AsNoTracking()
                .Where(o => o.IsActive && o.BranchId.HasValue && o.OrderDate >= todayStart && o.OrderDate < tomorrowStart)
                .GroupBy(o => o.BranchId!.Value)
                .Select(g => new
                {
                    BranchId = g.Key,
                    TodaySales = g.Sum(x => x.TotalAmount),
                    TodayOrders = g.Count()
                })
                .ToDictionaryAsync(x => x.BranchId);

            var staffCounts = await _masterDb.AppUsers
                .AsNoTracking()
                .Where(u => u.CompanyId == companyId && u.BranchId.HasValue && (u.Role == "Manager" || u.Role == "Staff"))
                .GroupBy(u => u.BranchId!.Value)
                .Select(g => new { BranchId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.BranchId, x => x.Count);

            var branches = branchRows.Select(b =>
            {
                todayByBranch.TryGetValue(b.BranchId, out var metrics);
                staffCounts.TryGetValue(b.BranchId, out var teamCount);
                return new
                {
                    b.BranchId,
                    b.BranchCode,
                    b.BranchName,
                    b.ManagerName,
                    b.Location,
                    b.City,
                    b.ContactNumber,
                    b.Email,
                    OpeningTime = string.IsNullOrWhiteSpace(b.OpeningTime) ? "08:00" : b.OpeningTime,
                    ClosingTime = string.IsNullOrWhiteSpace(b.ClosingTime) ? "22:00" : b.ClosingTime,
                    OffersDineIn = b.OffersDineIn ?? true,
                    OffersTakeOut = b.OffersTakeOut ?? true,
                    OffersDelivery = b.OffersDelivery ?? false,
                    Active = b.IsActive,
                    b.CreatedDate,
                    TodaySales = metrics?.TodaySales ?? 0m,
                    TodayOrders = metrics?.TodayOrders ?? 0,
                    StaffCount = teamCount
                };
            }).ToList();

            return Ok(branches);
        }
    }
}
