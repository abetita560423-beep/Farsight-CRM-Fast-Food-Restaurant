using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

public sealed class LocalToCloudSyncWorker : BackgroundService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<LocalToCloudSyncWorker> _logger;

    public LocalToCloudSyncWorker(IConfiguration configuration, ILogger<LocalToCloudSyncWorker> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var enabled = _configuration.GetValue("TenantSync:Enabled", false);
        if (!enabled)
        {
            _logger.LogInformation("Tenant synchronization is disabled.");
            return;
        }

        var local = _configuration.GetConnectionString("TenantSyncLocal")
            ?? _configuration.GetConnectionString("TenantCRM");
        var cloud = _configuration.GetConnectionString("MonsterASP");
        if (string.IsNullOrWhiteSpace(local) || string.IsNullOrWhiteSpace(cloud))
        {
            _logger.LogError("Tenant synchronization requires ConnectionStrings:TenantCRM (or TenantSyncLocal) and ConnectionStrings:MonsterASP.");
            return;
        }

        var interval = TimeSpan.FromSeconds(Math.Max(10, _configuration.GetValue("TenantSync:IntervalSeconds", 30)));
        using var timer = new PeriodicTimer(interval);
        await SyncOnceAsync(local, cloud, stoppingToken);
        while (await timer.WaitForNextTickAsync(stoppingToken))
            await SyncOnceAsync(local, cloud, stoppingToken);
    }

    private async Task SyncOnceAsync(string localString, string cloudString, CancellationToken token)
    {
        try
        {
            await using var local = new SqlConnection(localString);
            await using var cloud = new SqlConnection(cloudString);
            await local.OpenAsync(token);
            await cloud.OpenAsync(token);

            var products = await ReadAsync(local, "Products", new[] { "ProductId", "ProductCode", "ProductName", "UnitPrice", "IsActive", "CreatedDate" }, token);
            var customers = await ReadAsync(local, "Customers", new[] { "CustomerId", "CustomerCode", "CustomerName", "ContactNumber", "EmailAddress", "Address", "IsActive", "CreatedAt" }, token);
            var orders = await ReadAsync(local, "CustomerOrders", new[] { "CustomerOrderId", "OrderCode", "CustomerId", "TotalAmount", "OrderDate", "IsActive", "CreatedAt" }, token);
            var items = await ReadAsync(local, "CustomerOrderItems", new[] { "CustomerOrderItemId", "CustomerOrderId", "ProductId", "Quantity", "UnitPrice", "LineTotal" }, token);
            var feedback = await ReadAsync(local, "CustomerFeedback", new[] { "FeedbackId", "FeedbackCode", "CustomerId", "FeedbackType", "Subject", "Comments", "Rating", "Status", "CreatedAt" }, token);

            var productMap = await SyncProductsAsync(local, cloud, products, token);
            var customerMap = await SyncCustomersAsync(local, cloud, customers, token);
            var orderMap = await SyncOrdersAsync(local, cloud, orders, customerMap, token);
            await SyncItemsAsync(local, cloud, items, orderMap, productMap, token);
            await SyncFeedbackAsync(local, cloud, feedback, customerMap, token);

            _logger.LogInformation("Local-to-cloud tenant synchronization completed. Products={Products}, Customers={Customers}, Orders={Orders}, Items={Items}, Feedback={Feedback}.", products.Count, customers.Count, orders.Count, items.Count, feedback.Count);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Local-to-cloud tenant synchronization failed. The next cycle will retry.");
        }
    }

    private async Task<Dictionary<int, int>> SyncProductsAsync(SqlConnection local, SqlConnection cloud, List<Dictionary<string, object?>> rows, CancellationToken token)
    {
        var map = new Dictionary<int, int>();
        foreach (var r in rows)
        {
            var localId = Convert.ToInt32(r["ProductId"]);
            var syncId = await EnsureSyncIdAsync(local, "Products", "ProductId", localId, token);
            var existing = await FindAsync(cloud, "Products", "SyncId", syncId, token);
            if (existing is null)
            {
                var conflict = await FindAsync(cloud, "Products", "ProductCode", r["ProductCode"]!, token);
                if (conflict is not null) { Conflict("Products", r["ProductCode"]); map[localId] = Convert.ToInt32(conflict["ProductId"]); continue; }
                await InsertAsync(cloud, "Products", new Dictionary<string, object?> { ["SyncId"] = syncId, ["ProductCode"] = r["ProductCode"], ["ProductName"] = r["ProductName"], ["UnitPrice"] = r["UnitPrice"], ["IsActive"] = r["IsActive"], ["CreatedDate"] = r["CreatedDate"] }, token);
                existing = await FindAsync(cloud, "Products", "SyncId", syncId, token);
            }
            map[localId] = Convert.ToInt32(existing!["ProductId"]);
        }
        return map;
    }

    private async Task<Dictionary<int, int>> SyncCustomersAsync(SqlConnection local, SqlConnection cloud, List<Dictionary<string, object?>> rows, CancellationToken token)
    {
        var map = new Dictionary<int, int>();
        foreach (var r in rows)
        {
            var localId = Convert.ToInt32(r["CustomerId"]);
            var syncId = await EnsureSyncIdAsync(local, "Customers", "CustomerId", localId, token);
            var existing = await FindAsync(cloud, "Customers", "SyncId", syncId, token);
            if (existing is null)
            {
                var conflict = await FindAsync(cloud, "Customers", "CustomerCode", r["CustomerCode"]!, token);
                if (conflict is not null) { Conflict("Customers", r["CustomerCode"]); map[localId] = Convert.ToInt32(conflict["CustomerId"]); continue; }
                await InsertAsync(cloud, "Customers", new Dictionary<string, object?> { ["SyncId"] = syncId, ["CustomerCode"] = r["CustomerCode"], ["CustomerName"] = r["CustomerName"], ["ContactNumber"] = r["ContactNumber"], ["EmailAddress"] = r["EmailAddress"], ["Address"] = r["Address"], ["IsActive"] = r["IsActive"], ["CreatedAt"] = r["CreatedAt"] }, token);
                existing = await FindAsync(cloud, "Customers", "SyncId", syncId, token);
            }
            map[localId] = Convert.ToInt32(existing!["CustomerId"]);
        }
        return map;
    }

    private async Task<Dictionary<int, int>> SyncOrdersAsync(SqlConnection local, SqlConnection cloud, List<Dictionary<string, object?>> rows, Dictionary<int, int> customers, CancellationToken token)
    {
        var map = new Dictionary<int, int>();
        foreach (var r in rows)
        {
            var localId = Convert.ToInt32(r["CustomerOrderId"]);
            var syncId = await EnsureSyncIdAsync(local, "CustomerOrders", "CustomerOrderId", localId, token);
            var existing = await FindAsync(cloud, "CustomerOrders", "SyncId", syncId, token);
            if (existing is null)
            {
                var conflict = await FindAsync(cloud, "CustomerOrders", "OrderCode", r["OrderCode"]!, token);
                if (conflict is not null) { Conflict("CustomerOrders", r["OrderCode"]); map[localId] = Convert.ToInt32(conflict["CustomerOrderId"]); continue; }
                if (!customers.TryGetValue(Convert.ToInt32(r["CustomerId"]), out var cloudCustomer)) { Conflict("CustomerOrders", r["OrderCode"]); continue; }
                await InsertAsync(cloud, "CustomerOrders", new Dictionary<string, object?> { ["SyncId"] = syncId, ["OrderCode"] = r["OrderCode"], ["CustomerId"] = cloudCustomer, ["TotalAmount"] = r["TotalAmount"], ["OrderDate"] = r["OrderDate"], ["IsActive"] = r["IsActive"], ["CreatedAt"] = r["CreatedAt"] }, token);
                existing = await FindAsync(cloud, "CustomerOrders", "SyncId", syncId, token);
            }
            map[localId] = Convert.ToInt32(existing!["CustomerOrderId"]);
        }
        return map;
    }

    private async Task SyncItemsAsync(SqlConnection local, SqlConnection cloud, List<Dictionary<string, object?>> rows, Dictionary<int, int> orders, Dictionary<int, int> products, CancellationToken token)
    {
        foreach (var r in rows)
        {
            var localId = Convert.ToInt32(r["CustomerOrderItemId"]);
            var syncId = await EnsureSyncIdAsync(local, "CustomerOrderItems", "CustomerOrderItemId", localId, token);
            if (await FindAsync(cloud, "CustomerOrderItems", "SyncId", syncId, token) is not null) continue;
            if (!orders.TryGetValue(Convert.ToInt32(r["CustomerOrderId"]), out var order) || !products.TryGetValue(Convert.ToInt32(r["ProductId"]), out var product)) { Conflict("CustomerOrderItems", localId); continue; }
            await InsertAsync(cloud, "CustomerOrderItems", new Dictionary<string, object?> { ["SyncId"] = syncId, ["CustomerOrderId"] = order, ["ProductId"] = product, ["Quantity"] = r["Quantity"], ["UnitPrice"] = r["UnitPrice"], ["LineTotal"] = r["LineTotal"] }, token);
        }
    }

    private async Task SyncFeedbackAsync(SqlConnection local, SqlConnection cloud, List<Dictionary<string, object?>> rows, Dictionary<int, int> customers, CancellationToken token)
    {
        foreach (var r in rows)
        {
            var localId = Convert.ToInt32(r["FeedbackId"]);
            var syncId = await EnsureSyncIdAsync(local, "CustomerFeedback", "FeedbackId", localId, token);
            if (await FindAsync(cloud, "CustomerFeedback", "SyncId", syncId, token) is not null) continue;
            if (!customers.TryGetValue(Convert.ToInt32(r["CustomerId"]), out var customer)) { Conflict("CustomerFeedback", r["FeedbackCode"]); continue; }
            if (await FindAsync(cloud, "CustomerFeedback", "FeedbackCode", r["FeedbackCode"]!, token) is not null) { Conflict("CustomerFeedback", r["FeedbackCode"]); continue; }
            await InsertAsync(cloud, "CustomerFeedback", new Dictionary<string, object?> { ["SyncId"] = syncId, ["FeedbackCode"] = r["FeedbackCode"], ["CustomerId"] = customer, ["FeedbackType"] = r["FeedbackType"], ["Subject"] = r["Subject"], ["Comments"] = r["Comments"], ["Rating"] = r["Rating"], ["Status"] = r["Status"], ["CreatedAt"] = r["CreatedAt"] }, token);
        }
    }

    private void Conflict(string table, object? key) => _logger.LogWarning("Synchronization conflict skipped: {Table}, key {Key}. No cloud row was overwritten.", table, key);

    private static async Task<List<Dictionary<string, object?>>> ReadAsync(SqlConnection c, string table, string[] columns, CancellationToken token)
    {
        await using var cmd = new SqlCommand($"SELECT {string.Join(",", columns.Select(SqlName))} FROM {SqlName(table)}", c);
        await using var reader = await cmd.ExecuteReaderAsync(token);
        var result = new List<Dictionary<string, object?>>();
        while (await reader.ReadAsync(token))
        {
            var row = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
            foreach (var column in columns) row[column] = reader[column] is DBNull ? null : reader[column];
            result.Add(row);
        }
        return result;
    }

    private static async Task<Guid> EnsureSyncIdAsync(SqlConnection c, string table, string keyColumn, int id, CancellationToken token)
    {
        await using var get = new SqlCommand($"SELECT SyncId FROM {SqlName(table)} WHERE {SqlName(keyColumn)}=@id", c);
        get.Parameters.AddWithValue("@id", id);
        var value = await get.ExecuteScalarAsync(token);
        if (value is Guid g) return g;
        var syncId = Guid.NewGuid();
        await using var update = new SqlCommand($"UPDATE {SqlName(table)} SET SyncId=@syncId WHERE {SqlName(keyColumn)}=@id", c);
        update.Parameters.AddWithValue("@syncId", syncId);
        update.Parameters.AddWithValue("@id", id);
        await update.ExecuteNonQueryAsync(token);
        return syncId;
    }

    private static async Task<Dictionary<string, object?>?> FindAsync(SqlConnection c, string table, string column, object value, CancellationToken token)
    {
        await using var cmd = new SqlCommand($"SELECT TOP(1) * FROM {SqlName(table)} WHERE {SqlName(column)}=@value", c);
        cmd.Parameters.AddWithValue("@value", value);
        await using var reader = await cmd.ExecuteReaderAsync(token);
        if (!await reader.ReadAsync(token)) return null;
        var row = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < reader.FieldCount; i++) row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
        return row;
    }

    private static async Task InsertAsync(SqlConnection c, string table, Dictionary<string, object?> values, CancellationToken token)
    {
        var columns = string.Join(",", values.Keys.Select(SqlName));
        var parameters = string.Join(",", values.Keys.Select((_, i) => "@p" + i));
        await using var cmd = new SqlCommand($"INSERT INTO {SqlName(table)} ({columns}) VALUES ({parameters})", c);
        var i = 0;
        foreach (var value in values.Values) cmd.Parameters.AddWithValue("@p" + i++, value ?? DBNull.Value);
        await cmd.ExecuteNonQueryAsync(token);
    }

    private static string SqlName(string name) => "[" + name.Replace("]", "]]", StringComparison.Ordinal) + "]";
}
