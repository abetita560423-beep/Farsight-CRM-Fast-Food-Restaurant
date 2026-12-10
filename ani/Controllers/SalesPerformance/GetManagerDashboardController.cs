using Farsight.api.Attributes;
using Farsight.api.Common;
using Farsight.domain.entities;
using Farsight.infrastructure.data;
using Farsight.infrastructure.services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace Farsight.api.Controllers
{
    [ApiController]
    [Route("api/dashboard")]
    public class GetManagerDashboardController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;
        private readonly MasterCRMDbContext _masterDb;
        public GetManagerDashboardController(ITenantDatabaseContextFactory tenantFactory, MasterCRMDbContext masterDb)
        {
            _tenantFactory = tenantFactory;
            _masterDb = masterDb;
        }

        [HttpGet("manager")]
        [RoleAuthorize("Manager", "Admin")]
        public async Task<IActionResult> GetManagerDashboard()
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);
            DateTime today = DateTime.UtcNow.Date;

            var orderAgg = await tenantDb.CustomerOrders
                .AsNoTracking()
                .Where(o => o.IsActive)
                .GroupBy(o => o.OrderDate >= today)
                .Select(g => new { IsToday = g.Key, Sales = g.Sum(x => x.TotalAmount), Count = g.Count() })
                .ToListAsync();

            decimal todaySales = orderAgg.Where(x => x.IsToday).Sum(x => x.Sales);
            int todayCount = orderAgg.Where(x => x.IsToday).Sum(x => x.Count);
            int totalActiveOrders = orderAgg.Sum(x => x.Count);

            var fbAgg = await tenantDb.CustomerFeedbacks
                .AsNoTracking()
                .GroupBy(f => f.Status == "Open")
                .Select(g => new { IsOpen = g.Key, Count = g.Count() })
                .ToListAsync();

            int openFb = fbAgg.Where(x => x.IsOpen).Sum(x => x.Count);
            int totalFb = fbAgg.Sum(x => x.Count);

            var custAgg = await tenantDb.Customers
                .AsNoTracking()
                .GroupBy(c => c.IsActive)
                .Select(g => new { IsActive = g.Key, Count = g.Count() })
                .ToListAsync();

            int activeMembers = custAgg.Where(x => x.IsActive).Sum(x => x.Count);
            int totalMembers = custAgg.Sum(x => x.Count);

            var company = await _masterDb.Companies.AsNoTracking().FirstOrDefaultAsync(c => c.CompanyId == companyId);
            string defaultBranchName = company?.CompanyName ?? "Branch";

            var recentOrders = await tenantDb.CustomerOrders
                .AsNoTracking()
                .Include(o => o.Customer)
                .Include(o => o.Branch)
                .Include(o => o.OrderItems)
                    .ThenInclude(i => i.Product)
                .OrderByDescending(o => o.OrderDate)
                .Take(10)
                .Select(o => new
                {
                    o.CustomerOrderId,
                    o.OrderCode,
                    o.CustomerId,
                    CustomerName = o.Customer != null ? o.Customer.CustomerName : null,
                    BranchName = o.Branch != null ? o.Branch.BranchName : defaultBranchName,
                    o.TotalAmount,
                    o.OrderDate,
                    o.IsActive,
                    Items = o.OrderItems.Select(i => new
                    {
                        i.CustomerOrderItemId,
                        i.ProductId,
                        ProductName = i.Product != null ? i.Product.ProductName : null,
                        i.Quantity,
                        i.UnitPrice,
                        i.LineTotal
                    })
                })
                .ToListAsync();

            return Ok(new
            {
                TodaySalesText = "₱" + todaySales.ToString("#,##0.00"),
                TodaySalesSub = $"{todayCount} orders today",
                OrdersCountText = totalActiveOrders.ToString("#,##0"),
                OrdersCountSub = "Total branch orders",
                OpenFeedbackText = openFb.ToString("#,##0"),
                OpenFeedbackSub = $"{totalFb} total inquiries",
                HasOpenFeedback = openFb > 0,
                LoyaltyMembersText = activeMembers.ToString("#,##0"),
                LoyaltyMembersSub = $"{totalMembers} registered customers",
                SourceOrders = recentOrders,
                RecentOrders = recentOrders.Select(o => new
                {
                    Order = o.OrderCode,
                    Customer = string.IsNullOrWhiteSpace(o.CustomerName) ? $"Customer #{o.CustomerId}" : o.CustomerName,
                    Branch = o.BranchName,
                    Total = o.TotalAmount,
                    Date = o.OrderDate
                }).ToList()
            });
        }

    }
}
