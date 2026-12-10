using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Farsight.Services
{
    public class FeedbackService
    {
        public async Task<OperationResult<List<FeedbackItem>>> GetAllAsync()
        {
            try
            {
                var feedbacks = await ApiClient.GetAsync<List<FeedbackItem>>("api/feedback") ?? new List<FeedbackItem>();
                return OperationResult<List<FeedbackItem>>.OkData(feedbacks);
            }
            catch (Exception ex)
            {
                return OperationResult<List<FeedbackItem>>.Fail(ex.Message);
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

        public async Task<OperationResult> CreateAsync(string customerSelection, string type, string subject, string comments, string ratingText)
        {
            var errors = new Dictionary<string, string>();
            int custId = UsersService.ParseLeadingInt(customerSelection, 0);

            if (custId <= 0) errors["customer"] = "Select or enter a valid Customer ID.";
            if (string.IsNullOrWhiteSpace(subject)) errors["subject"] = "Subject is required.";
            if (errors.Count > 0) return OperationResult.FailFields(errors);

            try
            {
                await ApiClient.PostAsync<object>("api/feedback", new
                {
                    FeedbackCode = (string)null,
                    CustomerId = custId,
                    FeedbackType = string.IsNullOrWhiteSpace(type) ? "Feedback" : type.Trim(),
                    Subject = subject.Trim(),
                    Comments = (comments ?? string.Empty).Trim(),
                    Rating = UsersService.ParseLeadingInt(ratingText, 5)
                });
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return UsersService.MapApiException(ex);
            }
        }

        public async Task<OperationResult> UpdateAsync(int feedbackId, string status, string comments, string ratingText)
        {
            try
            {
                await ApiClient.PutAsync<object>($"api/feedback/{feedbackId}", new
                {
                    Status = (status ?? string.Empty).Trim(),
                    Comments = (comments ?? string.Empty).Trim(),
                    Rating = UsersService.ParseLeadingInt(ratingText, 5)
                });
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return UsersService.MapApiException(ex);
            }
        }

        public async Task<OperationResult> DeleteAsync(int feedbackId)
        {
            try
            {
                await ApiClient.DeleteAsync($"api/feedback/{feedbackId}");
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return OperationResult.Fail(ex.Message);
            }
        }
    }
}
