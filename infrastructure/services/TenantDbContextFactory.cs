using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using Farsight.infrastructure.data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Farsight.infrastructure.services
{
    public class TenantDbContextFactory : ITenantDatabaseContextFactory
    {
        private readonly MasterCRMDbContext _masterDb;
        private readonly IConfiguration _configuration;
        private readonly ITenantClaimContext? _claimContext;
        private static readonly ConcurrentDictionary<int, bool> _migratedTenants = new ConcurrentDictionary<int, bool>();

        public TenantDbContextFactory(
            MasterCRMDbContext masterDb,
            IConfiguration configuration,
            ITenantClaimContext? claimContext = null)
        {
            _masterDb = masterDb;
            _configuration = configuration;
            _claimContext = claimContext;
        }

        public async Task<TenantCRMDbContext> CreateAsync(int companyId)
        {
            // Enforce strict tenant isolation against the authenticated user's CompanyId token claim
            if (_claimContext != null &&
                _claimContext.IsAuthenticated &&
                !string.Equals(_claimContext.Role, "SuperAdmin", StringComparison.OrdinalIgnoreCase))
            {
                if (!_claimContext.CompanyId.HasValue || _claimContext.CompanyId.Value != companyId)
                {
                    throw new UnauthorizedAccessException(
                        $"Forbidden: Requested tenant company #{companyId} does not match authenticated CompanyId claim #{_claimContext.CompanyId}.");
                }
            }

            var companyDatabase = await _masterDb.CompanyDatabases
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.CompanyId == companyId &&
                    x.IsActive);

            if (companyDatabase == null)
            {
                throw new InvalidOperationException(
                    $"No active tenant database configured for Company #{companyId}. Please register database routing under Tenant Companies.");
            }

            bool isLocalServer = string.IsNullOrWhiteSpace(companyDatabase.ServerName)
                || companyDatabase.ServerName.StartsWith(".\\", StringComparison.OrdinalIgnoreCase)
                || companyDatabase.ServerName.Equals(".", StringComparison.OrdinalIgnoreCase)
                || companyDatabase.ServerName.StartsWith("(local", StringComparison.OrdinalIgnoreCase)
                || companyDatabase.ServerName.StartsWith("localhost", StringComparison.OrdinalIgnoreCase);

            var userId = !string.IsNullOrWhiteSpace(companyDatabase.UserId)
                ? companyDatabase.UserId
                : (isLocalServer ? null : _configuration[$"TenantCredentials:{companyDatabase.CredentialKey}:UserId"]);

            var password = !string.IsNullOrWhiteSpace(companyDatabase.Password)
                ? companyDatabase.Password
                : (isLocalServer ? null : _configuration[$"TenantCredentials:{companyDatabase.CredentialKey}:Password"]);

            string connectionString;

            if (!string.IsNullOrWhiteSpace(userId) && !string.IsNullOrWhiteSpace(password))
            {
                connectionString =
                    $"Server=tcp:{companyDatabase.ServerName},1433;" +
                    $"Database={companyDatabase.DatabaseName};" +
                    $"User Id={userId};" +
                    $"Password={password};" +
                    $"Encrypt=True;" +
                    $"TrustServerCertificate=True;" +
                    $"MultipleActiveResultSets=True;" +
                    $"Connect Timeout=60;";
            }
            else
            {
                connectionString =
                    $"Server={companyDatabase.ServerName};" +
                    $"Database={companyDatabase.DatabaseName};" +
                    $"Integrated Security=True;" +
                    $"Encrypt=True;" +
                    $"TrustServerCertificate=True;" +
                    $"MultipleActiveResultSets=True;";
            }

            var options = new DbContextOptionsBuilder<TenantCRMDbContext>()
                .UseSqlServer(connectionString)
                .Options;

            var context = new TenantCRMDbContext(options);

            // Call Database.MigrateAsync() once per tenant per app run (cache migrated tenant ids)
            if (_migratedTenants.TryAdd(companyId, true))
            {
                try
                {
                    await context.Database.MigrateAsync();
                }
                catch (Exception ex)
                {
                    _migratedTenants.TryRemove(companyId, out _);
                    throw new InvalidOperationException(
                        $"Failed to connect or migrate tenant database '{companyDatabase.DatabaseName}' (Company #{companyId}): {ex.Message}", ex);
                }
            }

            return context;
        }
    }
}
