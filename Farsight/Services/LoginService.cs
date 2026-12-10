using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Farsight.Services
{
    public class LoginService
    {
        public async Task<OperationResult<CurrentUser>> LoginAsync(string email, string password)
        {
            string cleanEmail = (email ?? string.Empty).Trim();
            string cleanPassword = (password ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(cleanEmail) || string.IsNullOrWhiteSpace(cleanPassword))
            {
                return OperationResult<CurrentUser>.Fail("Please enter both Email and Password.");
            }

            try
            {
                var payload = new
                {
                    Email = cleanEmail,
                    Password = cleanPassword
                };

                var user = await ApiClient.PostAsync<CurrentUser>("api/auth/login", payload);
                if (user == null)
                {
                    return OperationResult<CurrentUser>.Fail("Invalid user response from server.");
                }

                ApiClient.SessionCompanyId = user.CompanyId;
                ApiClient.CurrentUser = user;
                ApiClient.SetAuthHeaders(user.Role, user.CompanyId, user.Token);

                if (string.IsNullOrWhiteSpace(user.CompanyName))
                {
                    if (user.CompanyId.HasValue && user.CompanyId.Value > 0)
                    {
                        user.CompanyName = user.CompanyId.Value == 1
                            ? "Farsight Burger Franchise"
                            : $"Company #{user.CompanyId.Value}";
                        try
                        {
                            var comps = await ApiClient.GetAsync<List<CompanyItem>>("api/tenants/companies");
                            var match = comps != null
                                ? comps.FirstOrDefault(c => c.CompanyId == user.CompanyId.Value)
                                : null;
                            if (match != null && !string.IsNullOrWhiteSpace(match.CompanyName))
                            {
                                user.CompanyName = match.CompanyName;
                            }
                        }
                        catch { }
                    }
                    else
                    {
                        user.CompanyName = "Global Platform";
                    }
                }

                return OperationResult<CurrentUser>.OkData(user);
            }
            catch (Exception ex)
            {
                return OperationResult<CurrentUser>.Fail(ex.Message);
            }
        }
    }
}
