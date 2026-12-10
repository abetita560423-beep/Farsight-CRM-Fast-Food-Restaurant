using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Threading.Tasks;

namespace Farsight.Services
{
    public class BranchOption
    {
        public int BranchId { get; set; }
        public string BranchName { get; set; }

        public override string ToString()
        {
            return BranchName;
        }
    }

    public class EmployeesService
    {
        public string[] GetAllowedRoles()
        {
            return new[] { "Manager", "Staff" };
        }

        public async Task<List<BranchOption>> GetBranchesIfExistAsync()
        {
            try
            {
                var branches = await ApiClient.GetAsync<List<BranchItem>>("api/dashboard/branches") ?? new List<BranchItem>();
                var list = new List<BranchOption>();
                foreach (var b in branches)
                {
                    if (!string.IsNullOrWhiteSpace(b.BranchName))
                    {
                        list.Add(new BranchOption
                        {
                            BranchId = b.BranchId,
                            BranchName = b.BranchName
                        });
                    }
                }
                return list;
            }
            catch
            {
                return new List<BranchOption>();
            }
        }

        public async Task<OperationResult<List<EmployeeItem>>> GetAllAsync()
        {
            try
            {
                var employees = await ApiClient.GetAsync<List<EmployeeItem>>("api/employees") ?? new List<EmployeeItem>();
                return OperationResult<List<EmployeeItem>>.OkData(employees);
            }
            catch (Exception ex)
            {
                return OperationResult<List<EmployeeItem>>.Fail(ex.Message);
            }
        }

        public async Task<OperationResult> CreateEmployeeAsync(
            string fullName,
            string email,
            string temporaryPassword,
            string role,
            string branchName,
            bool isActive)
        {
            var errors = new Dictionary<string, string>();

            if (string.IsNullOrWhiteSpace(fullName))
            {
                errors["fullName"] = "Full Name is required.";
            }

            if (string.IsNullOrWhiteSpace(email) || !IsValidEmail(email))
            {
                errors["email"] = "Enter a valid Email Address.";
            }

            if (!IsStrongPassword(temporaryPassword, out string pwdError))
            {
                errors["password"] = pwdError;
            }

            string normalizedRole = NormalizeRole(role);
            if (normalizedRole == null)
            {
                errors["role"] = "Role must be Manager or Staff.";
            }

            if (errors.Count > 0)
            {
                return OperationResult.FailFields(errors);
            }

            int? branchId = ResolveBranchId(branchName, await GetBranchesIfExistAsync());

            try
            {
                await ApiClient.PostAsync<EmployeeItem>("api/employees", new
                {
                    FullName = fullName.Trim(),
                    Email = email.Trim(),
                    TemporaryPassword = temporaryPassword,
                    Role = normalizedRole,
                    BranchId = branchId,
                    Branch = string.IsNullOrWhiteSpace(branchName) ? null : branchName.Trim(),
                    IsActive = isActive
                });

                return OperationResult.Ok($"Employee '{fullName.Trim()}' created successfully.");
            }
            catch (Exception ex)
            {
                return MapEmployeeApiError(ex);
            }
        }

        public async Task<OperationResult> UpdateEmployeeAsync(
            int userId,
            string fullName,
            string email,
            string role,
            string branchName,
            bool isActive)
        {
            var errors = new Dictionary<string, string>();

            if (string.IsNullOrWhiteSpace(fullName))
            {
                errors["fullName"] = "Full Name is required.";
            }

            if (string.IsNullOrWhiteSpace(email) || !IsValidEmail(email))
            {
                errors["email"] = "Enter a valid Email Address.";
            }

            string normalizedRole = NormalizeRole(role);
            if (normalizedRole == null)
            {
                errors["role"] = "Role must be Manager or Staff.";
            }

            if (errors.Count > 0)
            {
                return OperationResult.FailFields(errors);
            }

            int? branchId = ResolveBranchId(branchName, await GetBranchesIfExistAsync());

            try
            {
                await ApiClient.PutAsync<EmployeeItem>($"api/employees/{userId}", new
                {
                    FullName = fullName.Trim(),
                    Email = email.Trim(),
                    Role = normalizedRole,
                    BranchId = branchId,
                    Branch = string.IsNullOrWhiteSpace(branchName) ? null : branchName.Trim(),
                    IsActive = isActive
                });

                return OperationResult.Ok($"Employee '{fullName.Trim()}' updated.");
            }
            catch (Exception ex)
            {
                return MapEmployeeApiError(ex);
            }
        }

        public async Task<OperationResult> ToggleEmployeeStatusAsync(int userId, string employeeName, bool currentIsActive)
        {
            try
            {
                await ApiClient.PostAsync<EmployeeItem>($"api/employees/{userId}/toggle-status", new { });
                string state = currentIsActive ? "deactivated" : "activated";
                return OperationResult.Ok($"Employee '{employeeName}' {state}.");
            }
            catch (Exception ex)
            {
                return OperationResult.Fail(ex.Message);
            }
        }

        public async Task<OperationResult> ResetEmployeePasswordAsync(int userId, string employeeName, string temporaryPassword, string confirmPassword)
        {
            var errors = new Dictionary<string, string>();

            if (!IsStrongPassword(temporaryPassword, out string pwdError))
            {
                errors["password"] = pwdError;
            }

            if (!string.Equals(temporaryPassword, confirmPassword, StringComparison.Ordinal))
            {
                errors["confirm"] = "Passwords do not match.";
            }

            if (errors.Count > 0)
            {
                return OperationResult.FailFields(errors);
            }

            try
            {
                await ApiClient.PostAsync<object>($"api/employees/{userId}/reset-password", new
                {
                    TemporaryPassword = temporaryPassword
                });
                return OperationResult.Ok($"Temporary password reset for '{employeeName}'.");
            }
            catch (Exception ex)
            {
                return MapEmployeeApiError(ex);
            }
        }

        private static int? ResolveBranchId(string branchName, List<BranchOption> branches)
        {
            if (string.IsNullOrWhiteSpace(branchName) || branches == null) return null;
            var match = branches.FirstOrDefault(b => string.Equals(b.BranchName, branchName.Trim(), StringComparison.OrdinalIgnoreCase));
            return match != null ? (int?)match.BranchId : null;
        }

        private static string NormalizeRole(string role)
        {
            if (string.Equals(role?.Trim(), "Manager", StringComparison.OrdinalIgnoreCase)) return "Manager";
            if (string.Equals(role?.Trim(), "Staff", StringComparison.OrdinalIgnoreCase)) return "Staff";
            return null;
        }

        private static bool IsValidEmail(string email)
        {
            try
            {
                var trimmed = email.Trim();
                var addr = new MailAddress(trimmed);
                return string.Equals(addr.Address, trimmed, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        private static bool IsStrongPassword(string password, out string error)
        {
            error = string.Empty;
            if (string.IsNullOrWhiteSpace(password))
            {
                error = "Temporary password is required.";
                return false;
            }

            bool hasUpper = password.Any(char.IsUpper);
            bool hasLower = password.Any(char.IsLower);
            bool hasDigit = password.Any(char.IsDigit);

            if (password.Length < 8 || !hasUpper || !hasLower || !hasDigit)
            {
                error = "Password must be at least 8 characters with uppercase, lowercase, and a number.";
                return false;
            }

            return true;
        }

        private static OperationResult MapEmployeeApiError(Exception ex)
        {
            string msg = ex != null ? ex.Message : "Operation failed.";
            if (msg.IndexOf("email", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return OperationResult.FailFields(new Dictionary<string, string> { { "email", msg } });
            }
            if (msg.IndexOf("password", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return OperationResult.FailFields(new Dictionary<string, string> { { "password", msg } });
            }
            return OperationResult.Fail(msg);
        }
    }
}
