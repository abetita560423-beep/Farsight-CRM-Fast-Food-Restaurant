using System;
using System.Collections.Generic;

namespace Farsight.domain.entities
{
    // Auth DTOs
    public record LoginRequest(string Email, string Password);
    public record LoginResponse(
        int UserId,
        string FullName,
        string Email,
        string Role,
        int? CompanyId,
        string? CompanyName = null,
        int? BranchId = null,
        bool MustChangePassword = false,
        string? Token = null);
    public record CreateUserRequest(string FullName, string Email, string Password, string Role, int? CompanyId);
    public record UserDto(int UserId, string FullName, string Email, string Role, int? CompanyId, bool IsActive);

    // Employee Management DTOs (Admin / Company Owner only)
    public record EmployeeDto(
        int UserId,
        string FullName,
        string Email,
        string Role,
        int? BranchId,
        string? Branch,
        bool IsActive,
        bool MustChangePassword);

    public record CreateEmployeeRequest(
        string FullName,
        string Email,
        string TemporaryPassword,
        string Role,
        int? BranchId = null,
        string? Branch = null,
        bool IsActive = true,
        int? CompanyId = null);

    public record UpdateEmployeeRequest(
        string FullName,
        string Email,
        string Role,
        int? BranchId = null,
        string? Branch = null,
        bool IsActive = true,
        int? CompanyId = null);

    public record ResetEmployeePasswordRequest(string TemporaryPassword);

    // Tenant / Master DB DTOs
    public record CreateCompanyRequest(string CompanyCode, string CompanyName, bool IsActive = true);
    public record CreateCompanyDatabaseRequest(int CompanyId, string ServerName, string DatabaseName, string? UserId = null, string? Password = null, bool IsActive = true);
    public record RegisterTenantRequest(string CompanyName, string CompanyCode, string OwnerFullName, string OwnerEmail, string TemporaryPassword, string? ContactPhone = null, string? Address = null, string SubscriptionPlan = "Standard");
    public record TenantOverviewDto(int CompanyId, string CompanyName, string OwnerName, string OwnerEmail, string SubscriptionPlan, string Status, string Database, bool Active);
    public record TenantDetailsDto(int CompanyId, string CompanyName, string CompanyCode, DateTime CreatedDate, bool IsActive, string OwnerName, string OwnerEmail, string SubscriptionPlan, string DatabaseName, string ServerName, int CustomerCount, int ProductCount, int OrderCount);
    public record ResetPasswordRequest(string NewPassword);
    public record UpdateTenantRequest(string CompanyName, string SubscriptionPlan);

    // Customer DTOs
    public class CreateCustomerRequest
    {
        public string? CustomerCode { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string? ContactNumber { get; set; }
        public string? EmailAddress { get; set; }
        public string? Address { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class UpdateCustomerRequest
    {
        public string CustomerName { get; set; } = string.Empty;
        public string? ContactNumber { get; set; }
        public string? EmailAddress { get; set; }
        public string? Address { get; set; }
        public bool IsActive { get; set; } = true;
    }

    // Product DTOs
    public class CreateProductRequest
    {
        public string? ProductCode { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int? CategoryId { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class UpdateProductRequest
    {
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int? CategoryId { get; set; }
        public bool IsActive { get; set; } = true;
    }

    // Order DTOs
    public class CreateOrderItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }

    public class CreateOrderDto
    {
        public string? OrderCode { get; set; }
        public int? CustomerId { get; set; }
        public int? PromotionId { get; set; }
        public List<CreateOrderItemDto> Items { get; set; } = new();
        public int RedeemPoints { get; set; }
    }

    public record UpdateOrderStatusDto(bool IsActive);

    // Feedback DTOs
    public class CreateFeedbackRequest
    {
        public string? FeedbackCode { get; set; }
        public int CustomerId { get; set; }
        public string FeedbackType { get; set; } = "Feedback";
        public string Subject { get; set; } = string.Empty;
        public string? Comments { get; set; }
        public int? Rating { get; set; }
    }

    public record UpdateFeedbackStatusRequest(string Status, int? Rating = null, string? Comments = null);
}
