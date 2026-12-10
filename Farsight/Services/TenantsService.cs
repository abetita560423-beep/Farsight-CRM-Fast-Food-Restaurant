using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Farsight.Services
{
    public class TenantsOverviewData
    {
        public List<CompanyItem> Companies { get; set; } = new List<CompanyItem>();
        public List<DatabaseItem> Databases { get; set; } = new List<DatabaseItem>();
    }

    public class TenantsService
    {
        public async Task<OperationResult<TenantsOverviewData>> GetCompaniesAndDatabasesAsync()
        {
            try
            {
                var comps = await ApiClient.GetAsync<List<CompanyItem>>("api/tenants/companies") ?? new List<CompanyItem>();
                var dbs = await ApiClient.GetAsync<List<DatabaseItem>>("api/tenants/databases") ?? new List<DatabaseItem>();
                return OperationResult<TenantsOverviewData>.OkData(new TenantsOverviewData
                {
                    Companies = comps,
                    Databases = dbs
                });
            }
            catch (Exception ex)
            {
                return OperationResult<TenantsOverviewData>.Fail(ex.Message);
            }
        }

        public async Task<List<string>> GetCompanyChoicesAsync()
        {
            try
            {
                var companies = await ApiClient.GetAsync<List<CompanyItem>>("api/tenants/companies") ?? new List<CompanyItem>();
                return companies.Select(c => $"{c.CompanyId} - {c.CompanyName} ({c.CompanyCode})").ToList();
            }
            catch
            {
                return new List<string>();
            }
        }

        public async Task<OperationResult> RegisterCompanyAsync(
            string companyName,
            string companyCode,
            string ownerName,
            string ownerEmail,
            string ownerPassword,
            string phone,
            string address,
            string plan)
        {
            var errors = new Dictionary<string, string>();
            if (string.IsNullOrWhiteSpace(companyName)) errors["name"] = "Company Name is required.";
            if (string.IsNullOrWhiteSpace(companyCode)) errors["code"] = "Company Code is required.";
            if (string.IsNullOrWhiteSpace(ownerName)) errors["ownerName"] = "Owner Full Name is required.";
            if (string.IsNullOrWhiteSpace(ownerEmail)) errors["ownerEmail"] = "Owner Email is required.";
            if (string.IsNullOrWhiteSpace(ownerPassword)) errors["ownerPass"] = "Temporary Password is required.";
            if (errors.Count > 0) return OperationResult.FailFields(errors);

            try
            {
                await ApiClient.PostAsync<object>("api/tenants/register", new
                {
                    CompanyName = companyName.Trim(),
                    CompanyCode = companyCode.Trim(),
                    OwnerFullName = ownerName.Trim(),
                    OwnerEmail = ownerEmail.Trim(),
                    TemporaryPassword = ownerPassword.Trim(),
                    ContactPhone = (phone ?? string.Empty).Trim(),
                    Address = (address ?? string.Empty).Trim(),
                    SubscriptionPlan = string.IsNullOrWhiteSpace(plan) ? "Standard" : plan.Trim()
                });
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return UsersService.MapApiException(ex);
            }
        }

        public async Task<OperationResult> RegisterDatabaseAsync(
            string companySelection,
            string serverName,
            string databaseName,
            string sqlUserId,
            string sqlPassword)
        {
            var errors = new Dictionary<string, string>();
            if (string.IsNullOrWhiteSpace(serverName)) errors["server"] = "Server Name is required.";
            if (string.IsNullOrWhiteSpace(databaseName)) errors["database"] = "Database Name is required.";
            if (errors.Count > 0) return OperationResult.FailFields(errors);

            try
            {
                string cleanUser = (sqlUserId ?? string.Empty).Trim();
                string cleanPass = (sqlPassword ?? string.Empty).Trim();
                await ApiClient.PostAsync<object>("api/tenants/databases", new
                {
                    CompanyId = UsersService.ParseLeadingInt(companySelection, 1),
                    ServerName = serverName.Trim(),
                    DatabaseName = databaseName.Trim(),
                    UserId = string.IsNullOrWhiteSpace(cleanUser) ? null : cleanUser,
                    Password = string.IsNullOrWhiteSpace(cleanPass) ? null : cleanPass,
                    IsActive = true
                });
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return UsersService.MapApiException(ex);
            }
        }

        public async Task<OperationResult<TenantDetailsItem>> GetTenantDetailsAsync(int companyId)
        {
            try
            {
                var details = await ApiClient.GetAsync<TenantDetailsItem>($"api/tenants/{companyId}/details");
                return OperationResult<TenantDetailsItem>.OkData(details);
            }
            catch (Exception ex)
            {
                return OperationResult<TenantDetailsItem>.Fail(ex.Message);
            }
        }

        public async Task<OperationResult> UpdateTenantAsync(int companyId, string companyName, string subscriptionPlan)
        {
            if (string.IsNullOrWhiteSpace(companyName))
            {
                return OperationResult.FailFields(new Dictionary<string, string>
                {
                    { "name", "Company Name is required." }
                });
            }

            try
            {
                await ApiClient.PutAsync<object>($"api/tenants/{companyId}", new
                {
                    CompanyName = companyName.Trim(),
                    SubscriptionPlan = string.IsNullOrWhiteSpace(subscriptionPlan) ? "Standard" : subscriptionPlan.Trim()
                });
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return UsersService.MapApiException(ex);
            }
        }

        public async Task<OperationResult> ToggleTenantStatusAsync(int companyId)
        {
            try
            {
                await ApiClient.PostAsync<object>($"api/tenants/{companyId}/toggle-status", new { });
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail(ex.Message);
            }
        }

        public async Task<OperationResult> ResetOwnerPasswordAsync(int companyId, string newPassword, string confirmPassword)
        {
            var errors = new Dictionary<string, string>();
            string pwd = (newPassword ?? string.Empty).Trim();
            string confirm = (confirmPassword ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(pwd) || pwd.Length < 6)
            {
                errors["pwd"] = "Password must be at least 6 characters.";
            }
            if (pwd != confirm)
            {
                errors["confirm"] = "Passwords do not match.";
            }
            if (errors.Count > 0) return OperationResult.FailFields(errors);

            try
            {
                await ApiClient.PostAsync<object>($"api/tenants/{companyId}/reset-owner-password", new { NewPassword = pwd });
                return OperationResult.Ok("Owner password has been reset successfully.");
            }
            catch (Exception ex)
            {
                return UsersService.MapApiException(ex);
            }
        }

        public async Task<OperationResult<TestConnectionResult>> TestConnectionAsync(int companyId)
        {
            try
            {
                var result = await ApiClient.PostAsync<TestConnectionResult>($"api/tenants/{companyId}/test-connection", new { });
                return OperationResult<TestConnectionResult>.OkData(result);
            }
            catch (Exception ex)
            {
                return OperationResult<TestConnectionResult>.Fail(ex.Message);
            }
        }
    }
}
