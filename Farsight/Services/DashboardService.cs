using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Farsight.Services
{
    public class BarMetricItem
    {
        public string Label { get; set; }
        public double Value { get; set; }
        public string DisplayValue { get; set; }
    }

    public class BranchFilterOption
    {
        public int? BranchId { get; set; }
        public string BranchName { get; set; }

        public override string ToString()
        {
            return BranchName;
        }
    }

    public class BiDashboardFilter
    {
        public string Period { get; set; } = "Month"; // Day, Week, Month, Year, Custom
        public DateTime FromDate { get; set; } = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        public DateTime ToDate { get; set; } = DateTime.Today;
        public int? BranchId { get; set; }
    }

    public class AdminDashboardData
    {
        public string Period { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string Granularity { get; set; }
        public string TrendXAxisTitle { get; set; }

        public string TotalSalesText { get; set; }
        public string TotalSalesCompareText { get; set; }
        public bool TotalSalesComparePositive { get; set; }
        public bool TotalSalesCompareNeutral { get; set; }

        public string OrdersText { get; set; }
        public string OrdersCompareText { get; set; }
        public bool OrdersComparePositive { get; set; }
        public bool OrdersCompareNeutral { get; set; }

        public string CustomersText { get; set; }
        public string CustomersCompareText { get; set; }
        public bool CustomersComparePositive { get; set; }
        public bool CustomersCompareNeutral { get; set; }

        public string AvgOrderValueText { get; set; }
        public string AvgOrderValueCompareText { get; set; }
        public bool AvgOrderValueComparePositive { get; set; }
        public bool AvgOrderValueCompareNeutral { get; set; }

        public string RepeatRateText { get; set; }
        public string RepeatRateCompareText { get; set; }
        public bool RepeatRateComparePositive { get; set; }
        public bool RepeatRateCompareNeutral { get; set; }

        public List<BarMetricItem> SalesTrend { get; set; } = new List<BarMetricItem>();
        public List<BarMetricItem> BestSellers { get; set; } = new List<BarMetricItem>();
        public List<BarMetricItem> LowestSellers { get; set; } = new List<BarMetricItem>();
        public List<BarMetricItem> BranchSales { get; set; } = new List<BarMetricItem>();
        public List<BarMetricItem> ProductShare { get; set; } = new List<BarMetricItem>();
        public List<BarMetricItem> NewCustomersSeries { get; set; } = new List<BarMetricItem>();
        public List<BarMetricItem> ReturningCustomersSeries { get; set; } = new List<BarMetricItem>();

        public string PromoLowest { get; set; }
        public string PromoSide { get; set; }
        public string PromoDrink { get; set; }
        public string PromoText { get; set; }

        public List<BranchFilterOption> Branches { get; set; } = new List<BranchFilterOption>();
    }

    public class ManagerDashboardData
    {
        public string TodaySalesText { get; set; }
        public string TodaySalesSub { get; set; }
        public string OrdersCountText { get; set; }
        public string OrdersCountSub { get; set; }
        public string OpenFeedbackText { get; set; }
        public string OpenFeedbackSub { get; set; }
        public bool HasOpenFeedback { get; set; }
        public string LoyaltyMembersText { get; set; }
        public string LoyaltyMembersSub { get; set; }
        public List<OrderItem> SourceOrders { get; set; } = new List<OrderItem>();
        public List<RecentOrderDisplayRow> RecentOrders { get; set; } = new List<RecentOrderDisplayRow>();
    }

    public class DrilldownBreakdownPoint
    {
        public string Label { get; set; }
        public int Count { get; set; }
        public bool IsPeak { get; set; }
    }

    public class DrilldownTopItem
    {
        public string Name { get; set; }
        public int Quantity { get; set; }
        public int MaxQuantity { get; set; }
    }

    public class DrilldownBranchShare
    {
        public string BranchName { get; set; }
        public decimal Amount { get; set; }
        public string AmountText { get; set; }
        public decimal SharePercent { get; set; }
    }

    public class DrilldownOrderRow
    {
        public int OrderId { get; set; }
        public string Receipt { get; set; }
        public string Time { get; set; }
        public string DateTimeText { get; set; }
        public string Customer { get; set; }
        public string Branch { get; set; }
        public decimal Total { get; set; }
        public string TotalText { get; set; }
        public List<OrderItemDetail> Items { get; set; } = new List<OrderItemDetail>();
    }

    public class DashboardDrilldownData
    {
        public string GraphTag { get; set; }
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string CurrentBucket { get; set; }
        public string PrevBucket { get; set; }
        public string NextBucket { get; set; }
        public bool HasOrders { get; set; }

        public string TotalSalesText { get; set; }
        public string TotalSalesSub { get; set; }
        public string OrdersCountText { get; set; }
        public string OrdersCountSub { get; set; }
        public string AvgOrderValueText { get; set; }
        public string AvgOrderValueSub { get; set; }
        public string PeakHourText { get; set; }
        public string PeakHourSub { get; set; }

        public string BreakdownTitle { get; set; }
        public List<DrilldownBreakdownPoint> BreakdownPoints { get; set; } = new List<DrilldownBreakdownPoint>();

        public string InsightText { get; set; }

        public string TopItemsTitle { get; set; }
        public List<DrilldownTopItem> TopItems { get; set; } = new List<DrilldownTopItem>();
        public List<DrilldownBranchShare> BranchShares { get; set; } = new List<DrilldownBranchShare>();

        public int TotalOrderCount { get; set; }
        public List<DrilldownOrderRow> Orders { get; set; } = new List<DrilldownOrderRow>();
    }

    public class StaffHomeData
    {
        public string TodaySalesText { get; set; }
        public string TodaySalesSub { get; set; }
        public string TodayOrdersText { get; set; }
        public string TodayOrdersSub { get; set; }
        public string ActiveCustomersText { get; set; }
        public string ActiveCustomersSub { get; set; }
        public List<RecentOrderDisplayRow> TodayOrders { get; set; } = new List<RecentOrderDisplayRow>();
    }

    public class DashboardService
    {
        public BiDashboardFilter CreatePresetFilter(string period, int? branchId = null)
        {
            DateTime today = DateTime.Today;
            DateTime from;
            DateTime to = today;

            if (string.Equals(period, "Day", StringComparison.OrdinalIgnoreCase))
            {
                from = today;
            }
            else if (string.Equals(period, "Week", StringComparison.OrdinalIgnoreCase))
            {
                from = today.AddDays(-6);
            }
            else if (string.Equals(period, "Year", StringComparison.OrdinalIgnoreCase))
            {
                from = new DateTime(today.Year, 1, 1);
            }
            else
            {
                period = "Month";
                from = new DateTime(today.Year, today.Month, 1);
            }

            return new BiDashboardFilter
            {
                Period = period,
                FromDate = from,
                ToDate = to,
                BranchId = branchId
            };
        }

        public async Task<OperationResult<AdminDashboardData>> GetAdminDashboardAsync(BiDashboardFilter filter = null)
        {
            var f = filter ?? CreatePresetFilter("Month");
            try
            {
                string endpoint =
                    $"api/dashboard/admin?period={Uri.EscapeDataString(f.Period ?? "Month")}" +
                    $"&from={f.FromDate:yyyy-MM-dd}&to={f.ToDate:yyyy-MM-dd}";

                if (f.BranchId.HasValue && f.BranchId.Value > 0)
                {
                    endpoint += $"&branchId={f.BranchId.Value}";
                }

                var data = await ApiClient.GetAsync<AdminDashboardData>(endpoint) ?? new AdminDashboardData();
                return OperationResult<AdminDashboardData>.OkData(data);
            }
            catch (Exception ex)
            {
                return OperationResult<AdminDashboardData>.Fail(ex.Message);
            }
        }

        public Task<OperationResult<DashboardDrilldownData>> GetDrilldown(string graphType, string bucket, BiDashboardFilter filter)
        {
            return GetDrilldownAsync(graphType, bucket, filter);
        }

        public async Task<OperationResult<DashboardDrilldownData>> GetDrilldownAsync(string chart, string label, BiDashboardFilter filter)
        {
            var f = filter ?? CreatePresetFilter("Month");
            try
            {
                string endpoint =
                    $"api/dashboard/drilldown?chart={Uri.EscapeDataString(chart ?? string.Empty)}" +
                    $"&label={Uri.EscapeDataString(label ?? string.Empty)}" +
                    $"&period={Uri.EscapeDataString(f.Period ?? "Month")}" +
                    $"&from={f.FromDate:yyyy-MM-dd}&to={f.ToDate:yyyy-MM-dd}";

                if (f.BranchId.HasValue && f.BranchId.Value > 0)
                {
                    endpoint += $"&branchId={f.BranchId.Value}";
                }

                var data = await ApiClient.GetAsync<DashboardDrilldownData>(endpoint) ?? new DashboardDrilldownData();
                return OperationResult<DashboardDrilldownData>.OkData(data);
            }
            catch (Exception ex)
            {
                return OperationResult<DashboardDrilldownData>.Fail(ex.Message);
            }
        }

        public async Task<OperationResult<ManagerDashboardData>> GetManagerDashboardAsync()
        {
            try
            {
                var data = await ApiClient.GetAsync<ManagerDashboardData>("api/dashboard/manager") ?? new ManagerDashboardData();
                return OperationResult<ManagerDashboardData>.OkData(data);
            }
            catch (Exception ex)
            {
                return OperationResult<ManagerDashboardData>.Fail(ex.Message);
            }
        }

        public async Task<OperationResult<StaffHomeData>> GetStaffHomeAsync()
        {
            try
            {
                var data = await ApiClient.GetAsync<StaffHomeData>("api/dashboard/staff") ?? new StaffHomeData();
                return OperationResult<StaffHomeData>.OkData(data);
            }
            catch (Exception ex)
            {
                return OperationResult<StaffHomeData>.Fail(ex.Message);
            }
        }

        public async Task<BranchOverviewData> GetBranchesOverviewAsync()
        {
            List<BranchItem> branches;
            try
            {
                branches = await ApiClient.GetAsync<List<BranchItem>>("api/dashboard/branches") ?? new List<BranchItem>();
            }
            catch
            {
                branches = new List<BranchItem>();
            }

            List<UserItem> users;
            try
            {
                users = await ApiClient.GetAsync<List<UserItem>>("api/auth/users") ?? new List<UserItem>();
            }
            catch
            {
                users = new List<UserItem>();
            }

            List<EmployeeItem> employees;
            try
            {
                employees = await ApiClient.GetAsync<List<EmployeeItem>>("api/employees") ?? new List<EmployeeItem>();
            }
            catch
            {
                employees = new List<EmployeeItem>();
            }

            return new BranchOverviewData
            {
                Branches = branches,
                Users = users,
                Employees = employees
            };
        }

        public string GetNextBranchCode(List<BranchItem> branches)
        {
            int maxNum = 0;
            if (branches != null)
            {
                foreach (var b in branches)
                {
                    if (string.IsNullOrWhiteSpace(b.BranchCode)) continue;
                    var match = System.Text.RegularExpressions.Regex.Match(b.BranchCode, @"(\d+)$");
                    if (match.Success && int.TryParse(match.Groups[1].Value, out int n) && n > maxNum)
                    {
                        maxNum = n;
                    }
                }
            }
            return $"BR-{(maxNum + 1):000}";
        }

        public BranchKpiSummary ComputeBranchKpis(List<BranchItem> branches, List<EmployeeItem> employees)
        {
            var branchList = branches ?? new List<BranchItem>();
            var empList = employees ?? new List<EmployeeItem>();

            int activeBranches = branchList.Count(b => b.Active);
            int inactiveBranches = branchList.Count - activeBranches;

            int assigned = empList.Count(e => e.BranchId.HasValue && e.BranchId.Value > 0);
            int unassigned = empList.Count - assigned;

            var topBranch = branchList
                .OrderByDescending(b => b.TodaySales)
                .ThenByDescending(b => b.TodayOrders)
                .FirstOrDefault();

            return new BranchKpiSummary
            {
                ActiveBranchesValue = $"{activeBranches} / {branchList.Count}",
                ActiveBranchesSub = inactiveBranches == 0 ? "All branches active" : $"{inactiveBranches} archived",
                AssignedTeamValue = $"{assigned} Assigned",
                AssignedTeamSub = $"{unassigned} unassigned in User Accounts",
                TopBranchName = topBranch != null ? topBranch.BranchName : "—",
                TopBranchSub = topBranch != null && (topBranch.TodaySales > 0m || topBranch.TodayOrders > 0)
                    ? $"₱{topBranch.TodaySales:#,##0.00} • {topBranch.TodayOrders} orders"
                    : "No sales yet today"
            };
        }

        public List<BranchListRow> BuildFilteredBranchRows(List<BranchItem> branches, string search, string statusFilter)
        {
            var list = branches ?? new List<BranchItem>();
            string q = (search ?? string.Empty).Trim();
            string status = statusFilter ?? "All";

            var result = new List<BranchListRow>();
            foreach (var b in list)
            {
                if (string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase) && !b.Active) continue;
                if ((string.Equals(status, "Archived", StringComparison.OrdinalIgnoreCase) || string.Equals(status, "Inactive", StringComparison.OrdinalIgnoreCase)) && b.Active) continue;

                if (!string.IsNullOrEmpty(q))
                {
                    bool hit =
                        (b.BranchCode ?? string.Empty).IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (b.BranchName ?? string.Empty).IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (b.ManagerName ?? string.Empty).IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (b.Location ?? string.Empty).IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0;
                    if (!hit) continue;
                }

                result.Add(new BranchListRow
                {
                    BranchId = b.BranchId,
                    Code = b.BranchCode,
                    BranchName = b.BranchName,
                    Manager = string.IsNullOrWhiteSpace(b.ManagerName) ? "Unassigned" : b.ManagerName,
                    Location = string.IsNullOrWhiteSpace(b.Location) ? "—" : b.Location,
                    Team = b.StaffCount,
                    Status = b.Active ? "Active" : "Archived"
                });
            }
            return result;
        }

        public List<BranchTeamRow> GetBranchTeamRows(List<EmployeeItem> employees, int branchId)
        {
            var list = employees ?? new List<EmployeeItem>();
            return list
                .Where(e => e.BranchId.HasValue && e.BranchId.Value == branchId)
                .OrderByDescending(e => string.Equals(e.Role, "Manager", StringComparison.OrdinalIgnoreCase))
                .ThenBy(e => e.FullName)
                .Select(e => new BranchTeamRow
                {
                    UserId = e.UserId,
                    FullName = e.FullName,
                    Role = e.Role,
                    Status = e.IsActive ? "Active" : "Archived"
                })
                .ToList();
        }

        public List<string> GetAssignableEmployeeChoices(List<EmployeeItem> employees, int branchId)
        {
            var list = employees ?? new List<EmployeeItem>();
            return list
                .Where(e => e.IsActive && (!e.BranchId.HasValue || e.BranchId.Value != branchId))
                .OrderBy(e => e.BranchId.HasValue ? 1 : 0)
                .ThenBy(e => e.FullName)
                .Select(e =>
                {
                    string currentLoc = e.BranchId.HasValue && !string.IsNullOrWhiteSpace(e.Branch)
                        ? $"Transfer from {e.Branch}"
                        : "Unassigned";
                    return $"{e.UserId} - {e.FullName} ({e.Role}) [{currentLoc}]";
                })
                .ToList();
        }

        public async Task<OperationResult> AddBranchAsync(string code, string name, string manager, string location, string phone)
        {
            var errors = new Dictionary<string, string>();
            if (string.IsNullOrWhiteSpace(code)) errors["code"] = "Branch Code is required.";
            if (string.IsNullOrWhiteSpace(name)) errors["name"] = "Branch Name is required.";
            if (errors.Count > 0) return OperationResult.FailFields(errors);

            try
            {
                await ApiClient.PostAsync<BranchItem>("api/dashboard/branches", new
                {
                    BranchCode = code.Trim(),
                    BranchName = name.Trim(),
                    ManagerName = string.IsNullOrWhiteSpace(manager) ? "Unassigned" : manager.Trim(),
                    Location = (location ?? string.Empty).Trim(),
                    ContactNumber = (phone ?? string.Empty).Trim()
                });
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return UsersService.MapApiException(ex);
            }
        }

        public async Task<OperationResult> UpdateBranchAsync(int branchId, string code, string name, string manager, string location, string phone)
        {
            var errors = new Dictionary<string, string>();
            if (string.IsNullOrWhiteSpace(code)) errors["code"] = "Branch Code is required.";
            if (string.IsNullOrWhiteSpace(name)) errors["name"] = "Branch Name is required.";
            if (errors.Count > 0) return OperationResult.FailFields(errors);

            try
            {
                await ApiClient.PutAsync<BranchItem>($"api/dashboard/branches/{branchId}", new
                {
                    BranchCode = code.Trim(),
                    BranchName = name.Trim(),
                    ManagerName = string.IsNullOrWhiteSpace(manager) ? "Unassigned" : manager.Trim(),
                    Location = (location ?? string.Empty).Trim(),
                    ContactNumber = (phone ?? string.Empty).Trim()
                });
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return UsersService.MapApiException(ex);
            }
        }

        public async Task<OperationResult> ToggleBranchStatusAsync(int branchId)
        {
            try
            {
                await ApiClient.PutAsync<object>($"api/dashboard/branches/{branchId}/toggle-status", new { });
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail(ex.Message);
            }
        }

        public async Task<OperationResult> DeleteBranchAsync(int branchId)
        {
            try
            {
                await ApiClient.DeleteAsync($"api/dashboard/branches/{branchId}");
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail(ex.Message);
            }
        }

        public async Task<OperationResult> AssignEmployeeToBranchAsync(int branchId, string employeeSelection)
        {
            int userId = UsersService.ParseLeadingInt(employeeSelection, 0);
            if (userId <= 0)
            {
                var errors = new Dictionary<string, string>();
                errors["employee"] = "Please select an employee to assign.";
                return OperationResult.FailFields(errors);
            }

            try
            {
                await ApiClient.PutAsync<object>($"api/dashboard/branches/{branchId}/assign-employee", new { UserId = userId });
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail(ex.Message);
            }
        }

        public async Task<OperationResult> UnassignEmployeeFromBranchAsync(int branchId, int userId)
        {
            try
            {
                await ApiClient.PutAsync<object>($"api/dashboard/branches/{branchId}/unassign-employee", new { UserId = userId });
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail(ex.Message);
            }
        }
    }
}
