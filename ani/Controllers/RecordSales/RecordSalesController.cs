using Farsight.api.Attributes;
using Farsight.api.Common;
using Farsight.domain.entities;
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
    [Route("api/orders")]
    public class RecordSalesController : ControllerBase
    {
        private readonly ITenantDatabaseContextFactory _tenantFactory;
        private readonly ITenantClaimContext _claimContext;

        public RecordSalesController(
            ITenantDatabaseContextFactory tenantFactory,
            ITenantClaimContext claimContext)
        {
            _tenantFactory = tenantFactory;
            _claimContext = claimContext;
        }

        [HttpPost]
        [RoleAuthorize("Staff")]
        public async Task<IActionResult> Create([FromBody] CreateOrderDto request)
        {
            var (isValid, companyId, error) = Request.TryGetCompanyId();
            if (!isValid) return StatusCode(StatusCodes.Status403Forbidden, new { message = error });

            if (request.Items == null || request.Items.Count == 0)
            {
                return BadRequest(new { message = "Order must contain at least one item." });
            }

            if (request.RedeemPoints < 0)
            {
                return BadRequest(new { message = "Redeemed loyalty points cannot be negative." });
            }

            await using var tenantDb = await _tenantFactory.CreateAsync(companyId);

            int orderCount = await tenantDb.CustomerOrders.CountAsync();
            int ordSuffix = orderCount + 1;
            string orderCode = $"ORD-{ordSuffix:D5}";
            while (await tenantDb.CustomerOrders.AnyAsync(o => o.OrderCode == orderCode))
            {
                ordSuffix++;
                orderCode = $"ORD-{ordSuffix:D5}";
            }

            Customer? customer;
            bool isWalkIn = !request.CustomerId.HasValue || request.CustomerId.Value <= 0;
            if (isWalkIn)
            {
                customer = await tenantDb.Customers.FirstOrDefaultAsync(c => c.CustomerCode == GetCustomersController.WalkInCustomerCode);
                if (customer == null)
                {
                    customer = new Customer
                    {
                        CustomerCode = GetCustomersController.WalkInCustomerCode,
                        CustomerName = "Walk-in (Unregistered)",
                        IsActive = true,
                        LoyaltyPoints = 0,
                        CreatedAt = DateTime.UtcNow
                    };
                    tenantDb.Customers.Add(customer);
                    await tenantDb.SaveChangesAsync();
                }
            }
            else
            {
                customer = await tenantDb.Customers.FirstOrDefaultAsync(c => c.CustomerId == request.CustomerId!.Value);
                if (customer == null)
                {
                    return BadRequest(new { message = $"Customer {request.CustomerId} not found in this tenant." });
                }
                if (customer.CustomerCode == GetCustomersController.WalkInCustomerCode)
                {
                    isWalkIn = true;
                }
            }

            if (isWalkIn && request.RedeemPoints > 0)
            {
                return BadRequest(new { message = "Walk-in (unregistered) customers cannot redeem loyalty points." });
            }

            if (!isWalkIn && request.RedeemPoints > customer.LoyaltyPoints)
            {
                return BadRequest(new { message = $"Insufficient loyalty points. Available: {customer.LoyaltyPoints} pts." });
            }

            var productIds = request.Items.Select(i => i.ProductId).Distinct().ToList();
            var products = await tenantDb.Products
                .Where(p => productIds.Contains(p.ProductId))
                .ToDictionaryAsync(p => p.ProductId);

            if (products.Count != productIds.Count)
            {
                return BadRequest(new { message = "One or more selected products were not found in the catalog." });
            }

            int? branchId = null;
            if (_claimContext.BranchId.HasValue &&
                await tenantDb.Branches.AnyAsync(b => b.BranchId == _claimContext.BranchId.Value))
            {
                branchId = _claimContext.BranchId.Value;
            }
            else
            {
                branchId = await tenantDb.Branches
                    .AsNoTracking()
                    .Where(b => b.IsActive)
                    .OrderBy(b => b.BranchId)
                    .Select(b => (int?)b.BranchId)
                    .FirstOrDefaultAsync();
            }

            var order = new CustomerOrder
            {
                OrderCode = orderCode,
                CustomerId = customer.CustomerId,
                BranchId = branchId,
                OrderDate = DateTime.UtcNow,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            foreach (var item in request.Items)
            {
                if (item.Quantity <= 0)
                {
                    return BadRequest(new { message = "Item quantity must be greater than zero." });
                }

                var product = products[item.ProductId];
                var lineTotal = product.UnitPrice * item.Quantity;

                order.OrderItems.Add(new CustomerOrderItem
                {
                    ProductId = product.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = product.UnitPrice,
                    LineTotal = lineTotal
                });

                order.TotalAmount += lineTotal;
            }

            var orderProductSet = productIds.ToHashSet();
            DateTime nowUtc = DateTime.UtcNow;

            var activePromos = await tenantDb.Promotions
                .AsNoTracking()
                .Include(p => p.Items)
                .Where(p => p.IsActive &&
                            p.StartDate <= nowUtc &&
                            p.EndDate >= nowUtc &&
                            p.Items.Any())
                .ToListAsync();

            Promotion? bestPromo = null;
            decimal bestDiscount = 0m;
            decimal subtotal = order.TotalAmount;

            foreach (var promo in activePromos)
            {
                if (request.PromotionId.HasValue && request.PromotionId.Value > 0 && promo.PromotionId != request.PromotionId.Value)
                {
                    continue;
                }

                var requiredProductIds = promo.Items.Select(pi => pi.ProductId).Distinct().ToList();
                if (requiredProductIds.Count == 0 || !requiredProductIds.All(id => orderProductSet.Contains(id)))
                {
                    continue;
                }

                decimal discount = 0m;
                if (promo.DiscountPercent > 0m)
                {
                    decimal bundleBase = requiredProductIds.Sum(id => products[id].UnitPrice);
                    discount = Math.Round(bundleBase * (Math.Min(100m, promo.DiscountPercent) / 100m), 2);
                }

                if (bestPromo == null || discount > bestDiscount)
                {
                    bestPromo = promo;
                    bestDiscount = Math.Min(subtotal, discount);
                }
            }

            decimal totalDiscount = 0m;
            if (bestPromo != null)
            {
                order.PromotionId = bestPromo.PromotionId;
                totalDiscount += bestDiscount;
            }

            decimal afterPromo = Math.Max(0m, subtotal - totalDiscount);
            int pointsRedeemed = 0;
            if (!isWalkIn && request.RedeemPoints > 0 && afterPromo > 0m)
            {
                int maxUsable = (int)Math.Floor(afterPromo * 0.50m);
                pointsRedeemed = Math.Min(request.RedeemPoints, Math.Min(customer.LoyaltyPoints, maxUsable));
                if (pointsRedeemed > 0)
                {
                    totalDiscount += pointsRedeemed;
                    customer.LoyaltyPoints -= pointsRedeemed;
                    tenantDb.LoyaltyTransactions.Add(new LoyaltyTransaction
                    {
                        CustomerId = customer.CustomerId,
                        Points = -pointsRedeemed,
                        Type = "Redeemed",
                        Reason = $"Redeemed on order {orderCode}",
                        CreatedByUserId = _claimContext.UserId ?? 0,
                        CreatedDate = nowUtc
                    });
                }
            }

            order.DiscountAmount = totalDiscount;
            order.TotalAmount = Math.Max(0m, subtotal - totalDiscount);

            if (!isWalkIn && order.TotalAmount >= 100m)
            {
                int earnedPts = (int)Math.Floor(order.TotalAmount / 100m);
                if (earnedPts > 0)
                {
                    customer.LoyaltyPoints += earnedPts;
                    tenantDb.LoyaltyTransactions.Add(new LoyaltyTransaction
                    {
                        CustomerId = customer.CustomerId,
                        Points = earnedPts,
                        Type = "Earned",
                        Reason = $"Earned from order {orderCode}",
                        CreatedByUserId = _claimContext.UserId ?? 0,
                        CreatedDate = nowUtc
                    });
                }
            }

            tenantDb.CustomerOrders.Add(order);
            await tenantDb.SaveChangesAsync();

            return Created($"/api/orders/{order.CustomerOrderId}", new
            {
                order.CustomerOrderId,
                order.OrderCode,
                order.CustomerId,
                order.PromotionId,
                order.DiscountAmount,
                PointsRedeemed = pointsRedeemed,
                order.TotalAmount,
                order.OrderDate,
                Items = order.OrderItems.Select(i => new
                {
                    i.CustomerOrderItemId,
                    i.ProductId,
                    i.Quantity,
                    i.UnitPrice,
                    i.LineTotal
                })
            });
        }
    }
}
