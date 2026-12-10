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
    public class GetStaffHomeController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;
        private readonly MasterCRMDbContext _masterDb;
        public GetStaffHomeController(ITenantDatabaseContextFactory tenantFactory, MasterCRMDbContext masterDb)
        {
            _tenantFactory = tenantFactory;
            _masterDb = masterDb;
        }

        [HttpGet("staff")]
        [RoleAuthorize("Staff", "Admin")]
        public async Task<IActionResult> GetStaffHome()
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
            int totalOrders = orderAgg.Sum(x => x.Count);

            int activeCustomers = await tenantDb.Customers.AsNoTracking().CountAsync(c => c.IsActive);
            var company = await _masterDb.Companies.AsNoTracking().FirstOrDefaultAsync(c => c.CompanyId == companyId);
            string defaultBranchName = company?.CompanyName ?? "Counter";

            var todayOrders = await tenantDb.CustomerOrders
                .AsNoTracking()
                .Include(o => o.Customer)
                .Include(o => o.Branch)
                .Where(o => o.IsActive && o.OrderDate >= today)
                .OrderByDescending(o => o.OrderDate)
                .Take(25)
                .Select(o => new
                {
                    Order = o.OrderCode,
                    Customer = o.Customer != null ? o.Customer.CustomerName : $"Customer #{o.CustomerId}",
                    Branch = o.Branch != null ? o.Branch.BranchName : defaultBranchName,
                    Total = o.TotalAmount,
                    Date = o.OrderDate
                })
                .ToListAsync();

            return Ok(new
            {
                TodaySalesText = "₱" + todaySales.ToString("#,##0.00"),
                TodaySalesSub = DateTime.Now.ToString("MMM dd, yyyy"),
                TodayOrdersText = todayCount.ToString("#,##0"),
                TodayOrdersSub = $"{totalOrders} total orders on record",
                ActiveCustomersText = activeCustomers.ToString("#,##0"),
                ActiveCustomersSub = "Available for order lookup",
                TodayOrders = todayOrders
            });
        }

    }
}
