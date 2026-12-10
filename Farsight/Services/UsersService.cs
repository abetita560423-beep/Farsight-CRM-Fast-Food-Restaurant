using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Farsight.Services
{
    public class OperationResult
    {
        public bool Success { get; set; }
        public string FormError { get; set; }
        public string InfoMessage { get; set; }
        public Dictionary<string, string> FieldErrors { get; set; } = new Dictionary<string, string>();

        public static OperationResult Ok(string infoMessage = null)
        {
            return new OperationResult { Success = true, InfoMessage = infoMessage };
        }

        public static OperationResult Fail(string formError)
        {
            return new OperationResult { Success = false, FormError = formError };
        }

        public static OperationResult FailFields(Dictionary<string, string> fieldErrors, string formError = null)
        {
            return new OperationResult
            {
                Success = false,
                FieldErrors = fieldErrors ?? new Dictionary<string, string>(),
                FormError = formError
            };
        }
    }

    public class OperationResult<T> : OperationResult
    {
        public T Data { get; set; }

        public static OperationResult<T> OkData(T data, string infoMessage = null)
        {
            return new OperationResult<T> { Success = true, Data = data, InfoMessage = infoMessage };
        }

        public static new OperationResult<T> Fail(string formError)
        {
            return new OperationResult<T> { Success = false, FormError = formError };
        }
    }

    public class NavScreenItem
    {
        public string Key { get; set; }
        public string PageTitle { get; set; }
        public string PageSubtitle { get; set; }
    }

    public class SessionConfiguration
    {
        public string FullName { get; set; }
        public string Role { get; set; }
        public string RoleBadgeText { get; set; }
        public string CompanyDisplayName { get; set; }
        public bool IsSuperAdmin { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsManager { get; set; }
        public bool IsStaff { get; set; }

        public bool CanAddProduct { get; set; }
        public bool CanEditProduct { get; set; }
        public bool CanDeleteProduct { get; set; }

        public bool CanAddCustomer { get; set; }
        public bool CanEditCustomer { get; set; }
        public bool CanDeleteCustomer { get; set; }

        public bool CanCreateOrder { get; set; }
        public bool CanToggleOrderStatus { get; set; }
        public bool CanDeleteOrder { get; set; }

        public bool CanAddFeedback { get; set; }
        public bool CanUpdateFeedback { get; set; }
        public bool CanDeleteFeedback { get; set; }

        public string ManageUsersTitle { get; set; }
        public string AddUserButtonText { get; set; }
        public List<NavScreenItem> NavItems { get; set; } = new List<NavScreenItem>();
        public NavScreenItem DefaultScreen { get; set; }
    }

    public class BranchOverviewData
    {
        public List<BranchItem> Branches { get; set; } = new List<BranchItem>();
        public List<UserItem> Users { get; set; } = new List<UserItem>();
        public List<EmployeeItem> Employees { get; set; } = new List<EmployeeItem>();
    }

    public class BranchKpiSummary
    {
        public string ActiveBranchesValue { get; set; } = "0 / 0";
        public string ActiveBranchesSub { get; set; } = "0 inactive";
        public string AssignedTeamValue { get; set; } = "0 Assigned";
        public string AssignedTeamSub { get; set; } = "0 unassigned in User Accounts";
        public string TopBranchName { get; set; } = "—";
        public string TopBranchSub { get; set; } = "No sales yet today";
    }

    public class BranchListRow
    {
        [System.ComponentModel.Browsable(false)]
        public int BranchId { get; set; }
        [System.ComponentModel.Browsable(false)]
        public string Code { get; set; }
        public string BranchName { get; set; }
        public string Manager { get; set; }
        public string Location { get; set; }
        public int Team { get; set; }
        public string Status { get; set; }
    }

    public class BranchTeamRow
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }
        public string Status { get; set; }
    }

    public class UsersService
    {
        public static int ParseLeadingInt(string text, int defaultValue = 0)
        {
            if (string.IsNullOrWhiteSpace(text)) return defaultValue;
            var match = Regex.Match(text, @"^\s*(\d+)");
            if (match.Success && int.TryParse(match.Groups[1].Value, out int val))
            {
                return val;
            }
            return defaultValue;
        }

        public static OperationResult MapApiException(Exception ex)
        {
            string msg = ex != null ? ex.Message : "An error occurred while saving.";
            var errors = new Dictionary<string, string>();
            if (msg.IndexOf("code", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                errors["code"] = msg;
                return OperationResult.FailFields(errors);
            }
            if (msg.IndexOf("email", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                errors["email"] = msg;
                return OperationResult.FailFields(errors);
            }
            return OperationResult.Fail(msg);
        }

        public SessionConfiguration GetSessionConfiguration()
        {
            var user = ApiClient.CurrentUser;
            if (user == null) return null;

            string companyDisplayName = !string.IsNullOrWhiteSpace(user.CompanyName)
                ? user.CompanyName
                : (user.CompanyId.HasValue ? $"Company #{user.CompanyId.Value}" : "Global Platform");

            bool isSuperAdmin = string.Equals(user.Role, "SuperAdmin", StringComparison.OrdinalIgnoreCase);
            bool isAdmin = string.Equals(user.Role, "Admin", StringComparison.OrdinalIgnoreCase);
            bool isManager = string.Equals(user.Role, "Manager", StringComparison.OrdinalIgnoreCase);
            bool isStaff = string.Equals(user.Role, "Staff", StringComparison.OrdinalIgnoreCase);

            var cfg = new SessionConfiguration
            {
                FullName = user.FullName,
                Role = user.Role,
                RoleBadgeText = (user.Role ?? string.Empty).ToUpperInvariant(),
                CompanyDisplayName = companyDisplayName,
                IsSuperAdmin = isSuperAdmin,
                IsAdmin = isAdmin,
                IsManager = isManager,
                IsStaff = isStaff,
                CanAddProduct = isAdmin,
                CanEditProduct = isAdmin,
                CanDeleteProduct = isAdmin,
                CanAddCustomer = isAdmin || isStaff,
                CanEditCustomer = isAdmin || isManager,
                CanDeleteCustomer = isAdmin,
                CanCreateOrder = isStaff,
                CanToggleOrderStatus = false,
                CanDeleteOrder = false,
                CanAddFeedback = isAdmin || isStaff,
                CanUpdateFeedback = isAdmin || isManager,
                CanDeleteFeedback = isAdmin || isManager,
                ManageUsersTitle = "Manage Tenants (Double-click row for details)",
                AddUserButtonText = isSuperAdmin ? "Create Tenant Owner" : "Create User"
            };

            string monthSubtitle = $"{DateTime.Now:MMMM yyyy} • All Branches";

            if (isAdmin)
            {
                cfg.NavItems.Add(new NavScreenItem { Key = "Dashboard", PageTitle = "Dashboard", PageSubtitle = monthSubtitle });
                cfg.NavItems.Add(new NavScreenItem { Key = "Branches", PageTitle = "Branches", PageSubtitle = $"{companyDisplayName} • Branch Locations & Staff" });
                cfg.NavItems.Add(new NavScreenItem { Key = "Manage Account", PageTitle = "Manage Account", PageSubtitle = $"{companyDisplayName} • Company Employee Accounts" });
                cfg.NavItems.Add(new NavScreenItem { Key = "Menu & Products", PageTitle = "Menu & Products", PageSubtitle = $"{companyDisplayName} • Catalog Management" });
                cfg.NavItems.Add(new NavScreenItem { Key = "Product Performance", PageTitle = "Product Performance", PageSubtitle = $"{DateTime.Now:MMMM yyyy} • Item Sales Analytics" });
                cfg.NavItems.Add(new NavScreenItem { Key = "Branch Performance", PageTitle = "Branch Performance", PageSubtitle = $"{DateTime.Now:MMMM yyyy} • Branch Comparison" });
                cfg.NavItems.Add(new NavScreenItem { Key = "Manage Promotion", PageTitle = "Manage Promotion", PageSubtitle = $"{companyDisplayName} • Customers, Promotions, Rewards & Activity" });
                cfg.NavItems.Add(new NavScreenItem { Key = "Reports", PageTitle = "Reports", PageSubtitle = $"{companyDisplayName} • Operational Exports & Printing" });
            }
            else if (isSuperAdmin)
            {
                cfg.NavItems.Add(new NavScreenItem { Key = "Manage Tenants", PageTitle = "Manage Tenants", PageSubtitle = "Tenant Owners, Subscriptions & Status" });
            }
            else if (isManager)
            {
                cfg.NavItems.Add(new NavScreenItem { Key = "Dashboard", PageTitle = "Manager Dashboard", PageSubtitle = $"{companyDisplayName} • Branch Overview" });
                cfg.NavItems.Add(new NavScreenItem { Key = "Menu & Products", PageTitle = "Menu & Products", PageSubtitle = $"{companyDisplayName} • Catalog View" });
                cfg.NavItems.Add(new NavScreenItem { Key = "Customer Profiles", PageTitle = "Customer Profiles", PageSubtitle = $"{companyDisplayName} • Loyalty & Profiles" });
                cfg.NavItems.Add(new NavScreenItem { Key = "Manage Sales History", PageTitle = "Manage Sales History", PageSubtitle = $"{companyDisplayName} • Double-click an order to view items" });
                cfg.NavItems.Add(new NavScreenItem { Key = "Feedback & Inquiries", PageTitle = "Feedback & Inquiries", PageSubtitle = $"{companyDisplayName} • Customer Resolution" });
                cfg.NavItems.Add(new NavScreenItem { Key = "Active Promotions", PageTitle = "Active Promotions", PageSubtitle = $"{companyDisplayName} • Read-Only Active Offers" });
                cfg.NavItems.Add(new NavScreenItem { Key = "Reports", PageTitle = "Reports", PageSubtitle = $"{companyDisplayName} • Own-Branch Reports" });
            }
            else
            {
                cfg.NavItems.Add(new NavScreenItem { Key = "Home", PageTitle = "Staff Home", PageSubtitle = $"{companyDisplayName} • Counter Operations" });
                cfg.NavItems.Add(new NavScreenItem { Key = "Menu & Products", PageTitle = "Menu & Products", PageSubtitle = $"{companyDisplayName} • Menu Reference" });
                cfg.NavItems.Add(new NavScreenItem { Key = "Customer Profiles", PageTitle = "Customer Profiles", PageSubtitle = $"{companyDisplayName} • Customer Lookup & Registration" });
                cfg.NavItems.Add(new NavScreenItem { Key = "Orders & Transactions", PageTitle = "Orders & Transactions", PageSubtitle = $"{companyDisplayName} • Counter Sales" });
                cfg.NavItems.Add(new NavScreenItem { Key = "Feedback & Inquiries", PageTitle = "Feedback & Inquiries", PageSubtitle = $"{companyDisplayName} • Log Customer Feedback" });
            }

            cfg.DefaultScreen = cfg.NavItems.FirstOrDefault();
            return cfg;
        }

        public bool IsCurrentUserSuperAdmin()
        {
            return string.Equals(ApiClient.CurrentUser?.Role, "SuperAdmin", StringComparison.OrdinalIgnoreCase);
        }

        public bool IsCurrentUserAdmin()
        {
            return string.Equals(ApiClient.CurrentUser?.Role, "Admin", StringComparison.OrdinalIgnoreCase);
        }

        public async Task<OperationResult<List<TenantOverviewItem>>> GetManageTenantsAsync()
        {
            try
            {
                var tenants = await ApiClient.GetAsync<List<TenantOverviewItem>>("api/tenants/manage") ?? new List<TenantOverviewItem>();
                return OperationResult<List<TenantOverviewItem>>.OkData(tenants);
            }
            catch (Exception ex)
            {
                return OperationResult<List<TenantOverviewItem>>.Fail(ex.Message);
            }
        }

        public async Task<OperationResult<List<UserItem>>> GetUsersAsync()
        {
            try
            {
                var users = await ApiClient.GetAsync<List<UserItem>>("api/auth/users") ?? new List<UserItem>();
                return OperationResult<List<UserItem>>.OkData(users);
            }
            catch (Exception ex)
            {
                return OperationResult<List<UserItem>>.Fail(ex.Message);
            }
        }

        public async Task<OperationResult> CreateTenantOwnerAsync(string name, string email, string password, string companySelection)
        {
            var errors = new Dictionary<string, string>();
            if (string.IsNullOrWhiteSpace(name)) errors["name"] = "Owner Full Name is required.";
            if (string.IsNullOrWhiteSpace(email)) errors["email"] = "Owner Email Address is required.";
            if (string.IsNullOrWhiteSpace(password)) errors["password"] = "Password is required.";
            if (errors.Count > 0) return OperationResult.FailFields(errors);

            try
            {
                await ApiClient.PostAsync<object>("api/auth/users", new
                {
                    FullName = name.Trim(),
                    Email = email.Trim(),
                    Password = password.Trim(),
                    Role = "Admin",
                    CompanyId = ParseLeadingInt(companySelection, 1)
                });
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return MapApiException(ex);
            }
        }

        public async Task<OperationResult> CreateCompanyUserAsync(string name, string email, string password, string role)
        {
            var errors = new Dictionary<string, string>();
            if (string.IsNullOrWhiteSpace(name)) errors["name"] = "Full Name is required.";
            if (string.IsNullOrWhiteSpace(email)) errors["email"] = "Email Address is required.";
            if (string.IsNullOrWhiteSpace(password)) errors["password"] = "Password is required.";
            if (errors.Count > 0) return OperationResult.FailFields(errors);

            try
            {
                await ApiClient.PostAsync<object>("api/auth/users", new
                {
                    FullName = name.Trim(),
                    Email = email.Trim(),
                    Password = password.Trim(),
                    Role = string.IsNullOrWhiteSpace(role) ? "Staff" : role.Trim(),
                    CompanyId = ApiClient.SessionCompanyId ?? ApiClient.CurrentUser?.CompanyId
                });
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return MapApiException(ex);
            }
        }
    }
}
