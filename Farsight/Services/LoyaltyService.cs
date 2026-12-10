using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Farsight.Services
{
    public class LoyaltyService
    {
        public const int MaxPointsPerRequest = 100;
        public const int MinReasonLength = 15;
        public const int MinRejectNoteLength = 10;

        public bool IsCurrentUserManager()
        {
            return ApiClient.CurrentUser != null &&
                   string.Equals(ApiClient.CurrentUser.Role, "Manager", StringComparison.OrdinalIgnoreCase);
        }

        public bool CanManagerRequestForFeedback(FeedbackItem feedback)
        {
            if (!IsCurrentUserManager() || feedback == null) return false;
            if (feedback.CustomerId <= 0 || feedback.HasOpenLoyaltyRequest) return false;
            int? myBranchId = ApiClient.CurrentUser != null ? ApiClient.CurrentUser.BranchId : (int?)null;
            if (!myBranchId.HasValue || myBranchId.Value <= 0) return false;
            return !feedback.BranchId.HasValue || feedback.BranchId.Value == myBranchId.Value;
        }

        public string GetDisabledReasonForFeedback(FeedbackItem feedback)
        {
            if (!IsCurrentUserManager()) return "Only Managers can request loyalty points.";
            int? myBranchId = ApiClient.CurrentUser != null ? ApiClient.CurrentUser.BranchId : (int?)null;
            if (!myBranchId.HasValue || myBranchId.Value <= 0) return "Your manager account is not assigned to a branch.";
            if (feedback == null) return "Select a feedback row first.";
            if (feedback.CustomerId <= 0) return "Selected feedback has no linked customer.";
            if (feedback.HasOpenLoyaltyRequest) return "A pending loyalty point request already exists for this feedback.";
            if (feedback.BranchId.HasValue && feedback.BranchId.Value != myBranchId.Value) return "This feedback belongs to another branch.";
            return string.Empty;
        }

        public string[] GetFeedbackRewardSuggestions(string feedbackType)
        {
            string type = (feedbackType ?? "Feedback").Trim();
            if (string.Equals(type, "Complaint", StringComparison.OrdinalIgnoreCase))
            {
                return new[]
                {
                    "Service recovery points for a reported issue during their branch visit.",
                    "Goodwill loyalty points to apologize for an order delay or inaccuracy.",
                    "Thanking customer for flagging an issue so the branch team could resolve it."
                };
            }
            if (string.Equals(type, "Suggestion", StringComparison.OrdinalIgnoreCase))
            {
                return new[]
                {
                    "Appreciation points for sharing a helpful improvement suggestion.",
                    "Recognizing constructive menu or service feedback from our branch guest.",
                    "Thanking customer for taking time to submit actionable store feedback."
                };
            }
            return new[]
            {
                "Thanking customer for sharing valuable feedback about their dining experience.",
                "Appreciation bonus points for submitting helpful customer inquiry and feedback.",
                "Recognizing guest engagement to encourage continued visits to our branch."
            };
        }

        public Dictionary<string, string> ValidateRequestInput(FeedbackItem feedback, string pointsText, string reason)
        {
            var errors = new Dictionary<string, string>();
            if (feedback == null || feedback.FeedbackId <= 0 || feedback.CustomerId <= 0)
            {
                errors["feedback"] = "Selected feedback must have an existing customer.";
            }
            else if (!CanManagerRequestForFeedback(feedback))
            {
                errors["feedback"] = feedback.HasOpenLoyaltyRequest
                    ? "A pending loyalty point request already exists for this feedback."
                    : "You can only request loyalty points for feedback from your own branch.";
            }

            if (!int.TryParse((pointsText ?? string.Empty).Trim(), out int pts) || pts < 1 || pts > MaxPointsPerRequest)
            {
                errors["points"] = $"Points must be between 1 and {MaxPointsPerRequest} per request.";
            }

            string cleanReason = (reason ?? string.Empty).Trim();
            if (cleanReason.Length < MinReasonLength)
            {
                errors["reason"] = $"Reason must be at least {MinReasonLength} characters.";
            }

            return errors;
        }

        public async Task<OperationResult> CreateRequestAsync(FeedbackItem feedback, string pointsText, string reason)
        {
            var errors = ValidateRequestInput(feedback, pointsText, reason);
            if (errors.Count > 0) return OperationResult.FailFields(errors);

            int.TryParse((pointsText ?? string.Empty).Trim(), out int pts);
            try
            {
                await ApiClient.PostAsync<object>("api/loyalty/requests", new
                {
                    FeedbackId = feedback.FeedbackId,
                    Points = pts,
                    Reason = (reason ?? string.Empty).Trim()
                });
                return OperationResult.Ok("Loyalty point request submitted for Admin approval.");
            }
            catch (Exception ex)
            {
                return UsersService.MapApiException(ex);
            }
        }

        public async Task<OperationResult<List<LoyaltyPointRequestItem>>> GetMyRequestsAsync()
        {
            try
            {
                var rows = await ApiClient.GetAsync<List<LoyaltyPointRequestItem>>("api/loyalty/requests/mine")
                    ?? new List<LoyaltyPointRequestItem>();
                return OperationResult<List<LoyaltyPointRequestItem>>.OkData(rows);
            }
            catch (Exception ex)
            {
                return OperationResult<List<LoyaltyPointRequestItem>>.Fail(ex.Message);
            }
        }

        public async Task<OperationResult> CancelMyRequestAsync(int requestId)
        {
            try
            {
                await ApiClient.DeleteAsync($"api/loyalty/requests/{requestId}");
                return OperationResult.Ok("Request cancelled.");
            }
            catch (Exception ex)
            {
                return OperationResult.Fail(ex.Message);
            }
        }

        public async Task<OperationResult<List<LoyaltyPointRequestItem>>> GetAllRequestsAsync()
        {
            try
            {
                var rows = await ApiClient.GetAsync<List<LoyaltyPointRequestItem>>("api/loyalty/requests")
                    ?? new List<LoyaltyPointRequestItem>();
                return OperationResult<List<LoyaltyPointRequestItem>>.OkData(rows);
            }
            catch (Exception ex)
            {
                return OperationResult<List<LoyaltyPointRequestItem>>.Fail(ex.Message);
            }
        }

        public int CountPending(List<LoyaltyPointRequestItem> requests)
        {
            if (requests == null) return 0;
            int count = 0;
            foreach (var r in requests)
            {
                if (string.Equals(r.Status, "Pending", StringComparison.OrdinalIgnoreCase)) count++;
            }
            return count;
        }

        public async Task<OperationResult> ApproveRequestAsync(int requestId)
        {
            try
            {
                var resp = await ApiClient.PostAsync<Dictionary<string, object>>($"api/loyalty/requests/{requestId}/approve", new { });
                string msg = resp != null && resp.ContainsKey("message") && resp["message"] != null
                    ? resp["message"].ToString()
                    : "Loyalty point request approved.";
                return OperationResult.Ok(msg);
            }
            catch (Exception ex)
            {
                return OperationResult.Fail(ex.Message);
            }
        }

        public string ValidateRejectNote(string reviewNote)
        {
            string clean = (reviewNote ?? string.Empty).Trim();
            if (clean.Length < MinRejectNoteLength)
            {
                return $"Review note must be at least {MinRejectNoteLength} characters.";
            }
            return null;
        }

        public async Task<OperationResult> RejectRequestAsync(int requestId, string reviewNote)
        {
            string err = ValidateRejectNote(reviewNote);
            if (!string.IsNullOrWhiteSpace(err))
            {
                return OperationResult.FailFields(new Dictionary<string, string> { ["note"] = err });
            }

            try
            {
                await ApiClient.PostAsync<object>($"api/loyalty/requests/{requestId}/reject", new
                {
                    ReviewNote = (reviewNote ?? string.Empty).Trim()
                });
                return OperationResult.Ok("Loyalty point request rejected.");
            }
            catch (Exception ex)
            {
                return UsersService.MapApiException(ex);
            }
        }
    }
}
