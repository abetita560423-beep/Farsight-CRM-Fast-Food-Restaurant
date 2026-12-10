using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Farsight.Services
{
    public class CustomersService
    {
        public async Task<OperationResult<List<CustomerItem>>> GetAllAsync()
        {
            try
            {
                var customers = await ApiClient.GetAsync<List<CustomerItem>>("api/customers") ?? new List<CustomerItem>();
                return OperationResult<List<CustomerItem>>.OkData(customers);
            }
            catch (Exception ex)
            {
                return OperationResult<List<CustomerItem>>.Fail(ex.Message);
            }
        }

        public async Task<List<string>> GetCustomerChoicesAsync()
        {
            try
            {
                var customers = await ApiClient.GetAsync<List<CustomerItem>>("api/customers") ?? new List<CustomerItem>();
                return customers.Select(c => $"{c.CustomerId} - {c.CustomerName} ({c.CustomerCode})").ToList();
            }
            catch
            {
                return new List<string>();
            }
        }

        public async Task<OperationResult> CreateAsync(string name, string phone, string email, string address)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return OperationResult.FailFields(new Dictionary<string, string>
                {
                    { "name", "Customer Name is required." }
                });
            }

            try
            {
                await ApiClient.PostAsync<object>("api/customers", new
                {
                    CustomerCode = (string)null,
                    CustomerName = name.Trim(),
                    ContactNumber = (phone ?? string.Empty).Trim(),
                    EmailAddress = (email ?? string.Empty).Trim(),
                    Address = (address ?? string.Empty).Trim(),
                    IsActive = true
                });
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return UsersService.MapApiException(ex);
            }
        }

        public async Task<OperationResult> UpdateAsync(int customerId, string name, string phone, string email, string address, bool isActive)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return OperationResult.FailFields(new Dictionary<string, string>
                {
                    { "name", "Customer Name is required." }
                });
            }

            try
            {
                await ApiClient.PutAsync<object>($"api/customers/{customerId}", new
                {
                    CustomerName = name.Trim(),
                    ContactNumber = (phone ?? string.Empty).Trim(),
                    EmailAddress = (email ?? string.Empty).Trim(),
                    Address = (address ?? string.Empty).Trim(),
                    IsActive = isActive
                });
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return UsersService.MapApiException(ex);
            }
        }

        public async Task<OperationResult> DeleteAsync(int customerId)
        {
            try
            {
                await ApiClient.DeleteAsync($"api/customers/{customerId}");
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail(ex.Message);
            }
        }
    }
}
