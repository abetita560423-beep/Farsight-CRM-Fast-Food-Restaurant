namespace Farsight.infrastructure.services
{
    public interface ITenantClaimContext
    {
        bool IsAuthenticated { get; }
        int? UserId { get; }
        string? Role { get; }
        int? CompanyId { get; }
        int? BranchId { get; }
    }
}
