using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;

namespace Farsight.Services
{
    public class BranchEditorInput
    {
        public string BranchName { get; set; } = string.Empty;
        public string BranchCode { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public string Location { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int? ManagerUserId { get; set; }
        public string ManagerName { get; set; } = "Unassigned";
        public string OpeningTime { get; set; } = "08:00";
        public string ClosingTime { get; set; } = "22:00";
        public bool OffersDineIn { get; set; } = true;
        public bool OffersTakeOut { get; set; } = true;
        public bool OffersDelivery { get; set; } = false;
    }

    public class ManagerOption
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string DisplayText { get; set; }

        public override string ToString()
        {
            return DisplayText ?? FullName ?? "Unassigned";
        }
    }

    public class AssignableEmployeeItem
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Initials { get; set; }
        public string Role { get; set; }
        public string CurrentBranchName { get; set; }
        public bool IsUnassigned { get; set; }
    }

    public class BulkAssignResponse
    {
        public int AssignedCount { get; set; }
        public string Message { get; set; }
    }

    public class BranchesService
    {
        public static string GetInitials(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName)) return "?";
            var parts = fullName.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 1) return parts[0].Substring(0, Math.Min(2, parts[0].Length)).ToUpperInvariant();
            return (parts[0].Substring(0, 1) + parts[parts.Length - 1].Substring(0, 1)).ToUpperInvariant();
        }

        public static DateTime ParseTimeOrDefault(string hhmm, int defaultHour, int defaultMinute)
        {
            if (!string.IsNullOrWhiteSpace(hhmm) && TimeSpan.TryParse(hhmm.Trim(), out TimeSpan ts))
            {
                return DateTime.Today.Add(ts);
            }
            return DateTime.Today.AddHours(defaultHour).AddMinutes(defaultMinute);
        }

        public List<ManagerOption> GetManagerOptions(List<EmployeeItem> employees, int? currentBranchId)
        {
            var options = new List<ManagerOption>
            {
                new ManagerOption { UserId = 0, FullName = "Unassigned", DisplayText = "Unassigned" }
            };

            if (employees == null) return options;

            var managers = employees
                .Where(e => e.IsActive && string.Equals(e.Role, "Manager", StringComparison.OrdinalIgnoreCase))
                .OrderBy(e => e.BranchId.HasValue && currentBranchId.HasValue && e.BranchId.Value == currentBranchId.Value ? 0 : (e.BranchId.HasValue ? 2 : 1))
                .ThenBy(e => e.FullName)
                .ToList();

            foreach (var m in managers)
            {
                string branchHint;
                if (m.BranchId.HasValue && currentBranchId.HasValue && m.BranchId.Value == currentBranchId.Value)
                {
                    branchHint = "Current manager";
                }
                else if (m.BranchId.HasValue && !string.IsNullOrWhiteSpace(m.Branch))
                {
                    branchHint = m.Branch;
                }
                else
                {
                    branchHint = "Unassigned";
                }

                options.Add(new ManagerOption
                {
                    UserId = m.UserId,
                    FullName = m.FullName,
                    DisplayText = $"{m.FullName} ({branchHint})"
                });
            }

            return options;
        }

        public Dictionary<string, string> ValidateBranchInput(BranchEditorInput input, List<BranchItem> existingBranches, int? editingBranchId)
        {
            var errors = new Dictionary<string, string>();
            if (input == null)
            {
                errors["name"] = "Branch name is required.";
                return errors;
            }

            string name = (input.BranchName ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                errors["name"] = "Branch name is required.";
            }

            string code = (input.BranchCode ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(code))
            {
                if (code.Length > 20)
                {
                    errors["code"] = "Branch code must be 20 characters or fewer.";
                }
                else if (existingBranches != null && existingBranches.Any(b =>
                    (!editingBranchId.HasValue || b.BranchId != editingBranchId.Value) &&
                    string.Equals(b.BranchCode ?? string.Empty, code, StringComparison.OrdinalIgnoreCase)))
                {
                    errors["code"] = $"Branch code '{code}' is already in use.";
                }
            }

            string email = (input.Email ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(email))
            {
                try
                {
                    var parsed = new MailAddress(email);
                    if (!string.Equals(parsed.Address, email, StringComparison.OrdinalIgnoreCase))
                    {
                        errors["email"] = "Enter a valid email address.";
                    }
                }
                catch
                {
                    errors["email"] = "Enter a valid email address.";
                }
            }

            return errors;
        }

        public bool HasChanges(BranchEditorInput initial, BranchEditorInput current)
        {
            if (initial == null || current == null) return true;
            return !string.Equals((initial.BranchName ?? "").Trim(), (current.BranchName ?? "").Trim(), StringComparison.Ordinal) ||
                   !string.Equals((initial.BranchCode ?? "").Trim(), (current.BranchCode ?? "").Trim(), StringComparison.Ordinal) ||
                   initial.IsActive != current.IsActive ||
                   !string.Equals((initial.Location ?? "").Trim(), (current.Location ?? "").Trim(), StringComparison.Ordinal) ||
                   !string.Equals((initial.City ?? "").Trim(), (current.City ?? "").Trim(), StringComparison.Ordinal) ||
                   !string.Equals((initial.ContactNumber ?? "").Trim(), (current.ContactNumber ?? "").Trim(), StringComparison.Ordinal) ||
                   !string.Equals((initial.Email ?? "").Trim(), (current.Email ?? "").Trim(), StringComparison.Ordinal) ||
                   (initial.ManagerUserId ?? 0) != (current.ManagerUserId ?? 0) ||
                   !string.Equals((initial.OpeningTime ?? "08:00").Trim(), (current.OpeningTime ?? "08:00").Trim(), StringComparison.Ordinal) ||
                   !string.Equals((initial.ClosingTime ?? "22:00").Trim(), (current.ClosingTime ?? "22:00").Trim(), StringComparison.Ordinal) ||
                   initial.OffersDineIn != current.OffersDineIn ||
                   initial.OffersTakeOut != current.OffersTakeOut ||
                   initial.OffersDelivery != current.OffersDelivery;
        }

        public async Task<OperationResult> SaveBranchAsync(int? branchId, BranchEditorInput input, List<BranchItem> existingBranches)
        {
            var fieldErrors = ValidateBranchInput(input, existingBranches, branchId);
            if (fieldErrors.Count > 0)
            {
                return OperationResult.FailFields(fieldErrors);
            }

            var payload = new
            {
                BranchCode = (input.BranchCode ?? string.Empty).Trim(),
                BranchName = (input.BranchName ?? string.Empty).Trim(),
                ManagerUserId = input.ManagerUserId,
                ManagerName = string.IsNullOrWhiteSpace(input.ManagerName) ? "Unassigned" : input.ManagerName.Trim(),
                Location = (input.Location ?? string.Empty).Trim(),
                City = (input.City ?? string.Empty).Trim(),
                ContactNumber = (input.ContactNumber ?? string.Empty).Trim(),
                Email = (input.Email ?? string.Empty).Trim(),
                OpeningTime = string.IsNullOrWhiteSpace(input.OpeningTime) ? "08:00" : input.OpeningTime.Trim(),
                ClosingTime = string.IsNullOrWhiteSpace(input.ClosingTime) ? "22:00" : input.ClosingTime.Trim(),
                OffersDineIn = input.OffersDineIn,
                OffersTakeOut = input.OffersTakeOut,
                OffersDelivery = input.OffersDelivery,
                IsActive = input.IsActive
            };

            try
            {
                if (branchId.HasValue && branchId.Value > 0)
                {
                    await ApiClient.PutAsync<BranchItem>($"api/dashboard/branches/{branchId.Value}", payload);
                }
                else
                {
                    await ApiClient.PostAsync<BranchItem>("api/dashboard/branches", payload);
                }
                return OperationResult.Ok();
            }
            catch (Exception ex)
            {
                return UsersService.MapApiException(ex);
            }
        }

        public List<AssignableEmployeeItem> BuildAssignableEmployees(
            List<EmployeeItem> employees,
            int targetBranchId,
            string search,
            string filterChip)
        {
            var list = employees ?? new List<EmployeeItem>();
            string q = (search ?? string.Empty).Trim();
            string chip = filterChip ?? "All";

            var candidates = list
                .Where(e => e.IsActive &&
                            (string.Equals(e.Role, "Manager", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(e.Role, "Staff", StringComparison.OrdinalIgnoreCase)) &&
                            (!e.BranchId.HasValue || e.BranchId.Value != targetBranchId));

            if (string.Equals(chip, "Unassigned", StringComparison.OrdinalIgnoreCase))
            {
                candidates = candidates.Where(e => !e.BranchId.HasValue || e.BranchId.Value <= 0);
            }
            else if (string.Equals(chip, "Managers", StringComparison.OrdinalIgnoreCase))
            {
                candidates = candidates.Where(e => string.Equals(e.Role, "Manager", StringComparison.OrdinalIgnoreCase));
            }
            else if (string.Equals(chip, "Staff", StringComparison.OrdinalIgnoreCase))
            {
                candidates = candidates.Where(e => string.Equals(e.Role, "Staff", StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrEmpty(q))
            {
                candidates = candidates.Where(e =>
                    (e.FullName ?? string.Empty).IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (e.Role ?? string.Empty).IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (e.Branch ?? string.Empty).IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            return candidates
                .OrderBy(e => e.BranchId.HasValue && e.BranchId.Value > 0 ? 1 : 0)
                .ThenByDescending(e => string.Equals(e.Role, "Manager", StringComparison.OrdinalIgnoreCase))
                .ThenBy(e => e.FullName)
                .Select(e => new AssignableEmployeeItem
                {
                    UserId = e.UserId,
                    FullName = e.FullName,
                    Initials = GetInitials(e.FullName),
                    Role = e.Role,
                    IsUnassigned = !e.BranchId.HasValue || e.BranchId.Value <= 0,
                    CurrentBranchName = !string.IsNullOrWhiteSpace(e.Branch) ? e.Branch : "another branch"
                })
                .ToList();
        }

        public async Task<OperationResult<int>> AssignEmployeesAsync(int branchId, List<int> userIds)
        {
            if (userIds == null || userIds.Count == 0)
            {
                return OperationResult<int>.Fail("Select at least one employee to assign.");
            }

            try
            {
                var res = await ApiClient.PutAsync<BulkAssignResponse>(
                    $"api/dashboard/branches/{branchId}/assign-employees",
                    new { UserIds = userIds });
                int count = res != null && res.AssignedCount > 0 ? res.AssignedCount : userIds.Count;
                return OperationResult<int>.OkData(count, res?.Message);
            }
            catch (Exception ex)
            {
                return OperationResult<int>.Fail(ex.Message);
            }
        }
    }
}
