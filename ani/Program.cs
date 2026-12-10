using Farsight.api.Services;
using Farsight.domain.entities;
using Farsight.infrastructure.data;
using Farsight.infrastructure.services;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<MasterCRMDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("MasterCRM")));

builder.Services.AddDbContext<TenantCRMDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("TenantCRM")));

builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<TokenService>();
builder.Services.AddScoped<ITenantClaimContext, HttpTenantClaimContext>();
builder.Services.AddScoped<ITenantDatabaseResolver, TenantDatabaseResolver>();
builder.Services.AddScoped<ITenantDatabaseContextFactory, TenantDbContextFactory>();
builder.Services.AddHostedService<LocalToCloudSyncWorker>();

// Add services to the container.
builder.Services.AddControllers();

// Configure OpenAPI / Swagger with header parameters for easy testing
builder.Services.AddOpenApi(options =>
{
    options.AddOperationTransformer((operation, context, cancellationToken) =>
    {
        operation.Parameters ??= new List<IOpenApiParameter>();
        operation.Parameters.Add(new OpenApiParameter
        {
            Name = "X-Role",
            In = ParameterLocation.Header,
            Required = false,
            Description = "RBAC Role: SuperAdmin, Admin, Manager, Staff",
            Schema = new OpenApiSchema { Type = JsonSchemaType.String }
        });
        operation.Parameters.Add(new OpenApiParameter
        {
            Name = "X-CompanyId",
            In = ParameterLocation.Header,
            Required = false,
            Description = "Tenant Company ID (e.g. 1)",
            Schema = new OpenApiSchema { Type = JsonSchemaType.Integer }
        });
        return Task.CompletedTask;
    });
});

var app = builder.Build();

// Global Exception-Handling Middleware
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (UnauthorizedAccessException unauthEx)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        await context.Response.WriteAsJsonAsync(new { message = unauthEx.Message });
    }
    catch (DbUpdateException dbEx)
    {
        context.Response.ContentType = "application/json";
        var sqlEx = dbEx.InnerException as SqlException;
        if (sqlEx != null && (sqlEx.Number == 2601 || sqlEx.Number == 2627))
        {
            context.Response.StatusCode = StatusCodes.Status409Conflict;
            await context.Response.WriteAsJsonAsync(new { message = "A record with this unique code, name, or email already exists." });
        }
        else
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            var innerMsg = dbEx.InnerException != null ? dbEx.InnerException.Message : dbEx.Message;
            await context.Response.WriteAsJsonAsync(new { message = "Database update failed: " + innerMsg });
        }
    }
    catch (Exception ex)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await context.Response.WriteAsJsonAsync(new { message = "An unexpected server error occurred: " + ex.Message });
    }
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    app.UseHttpsRedirection();
}

// Bearer JWT token authentication & strict CompanyId claim isolation
app.Use(async (context, next) =>
{
    var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
    if (!string.IsNullOrWhiteSpace(authHeader) && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
    {
        var token = authHeader.Substring("Bearer ".Length).Trim();
        var tokenService = context.RequestServices.GetRequiredService<TokenService>();
        var principal = tokenService.ValidateToken(token);
        if (principal != null)
        {
            context.User = principal;

            var role = principal.FindFirst("Role")?.Value;
            if (!string.Equals(role, "SuperAdmin", StringComparison.OrdinalIgnoreCase))
            {
                var claimCompanyRaw = principal.FindFirst("CompanyId")?.Value;
                if (int.TryParse(claimCompanyRaw, out int claimCompanyId) && claimCompanyId > 0)
                {
                    var headerCompRaw = context.Request.Headers["X-CompanyId"].FirstOrDefault();
                    if (!string.IsNullOrWhiteSpace(headerCompRaw) &&
                        int.TryParse(headerCompRaw, out int headerCompId) &&
                        headerCompId != claimCompanyId)
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        context.Response.ContentType = "application/json";
                        await context.Response.WriteAsJsonAsync(new { message = "Forbidden: Request CompanyId header does not match authenticated CompanyId claim." });
                        return;
                    }

                    var queryCompRaw = context.Request.Query["companyId"].FirstOrDefault();
                    if (!string.IsNullOrWhiteSpace(queryCompRaw) &&
                        int.TryParse(queryCompRaw, out int queryCompId) &&
                        queryCompId != claimCompanyId)
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        context.Response.ContentType = "application/json";
                        await context.Response.WriteAsJsonAsync(new { message = "Forbidden: Query CompanyId does not match authenticated CompanyId claim." });
                        return;
                    }
                }
            }
        }
    }

    await next();
});

app.UseAuthorization();

app.MapControllers();

// MonsterASP Cloud Sync & Initial Seed for Tenant 1
using (var scope = app.Services.CreateScope())
{
    var masterDb = scope.ServiceProvider.GetRequiredService<MasterCRMDbContext>();
    var tenantFactory = scope.ServiceProvider.GetRequiredService<ITenantDatabaseContextFactory>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    try
    {
        // 1. Ensure Tenant 1 Company exists in Master DB and fix blank CreatedDate
        var comp1 = await masterDb.Companies.FirstOrDefaultAsync(c => c.CompanyId == 1);
        if (comp1 == null)
        {
            comp1 = new Company
            {
                CompanyId = 1,
                CompanyCode = "COMP001",
                CompanyName = "Farsight Burger Franchise",
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };
            masterDb.Companies.Add(comp1);
            await masterDb.SaveChangesAsync();
        }
        else if (comp1.CreatedDate < new DateTime(2000, 1, 1))
        {
            comp1.CreatedDate = DateTime.UtcNow;
            await masterDb.SaveChangesAsync();
        }

        // 2. Ensure Tenant 1's CompanyDatabase routing points to MonsterASP Cloud (or appsettings config)
        var compDb1 = await masterDb.CompanyDatabases.FirstOrDefaultAsync(cd => cd.CompanyId == 1);
        if (compDb1 == null)
        {
            compDb1 = new CompanyDatabase
            {
                CompanyId = 1,
                ServerName = "mssql1.monsterasp.net",
                DatabaseName = "farsight_tenant_b",
                UserId = "db66562",
                Password = "Ex6_n9#YZb3%",
                IsActive = true
            };
            masterDb.CompanyDatabases.Add(compDb1);
            await masterDb.SaveChangesAsync();
        }

        // 3. Migrate and seed Tenant 1 database
        await using var tenantDb = await tenantFactory.CreateAsync(1);
        await tenantDb.Database.MigrateAsync();

        if (!await tenantDb.Products.AnyAsync())
        {
            tenantDb.Products.AddRange(
                new Product { ProductCode = "BRG001", ProductName = "Classic Burger", UnitPrice = 99.50m, IsActive = true, CreatedDate = DateTime.UtcNow },
                new Product { ProductCode = "BRG002", ProductName = "Double Cheese Burger", UnitPrice = 145.00m, IsActive = true, CreatedDate = DateTime.UtcNow },
                new Product { ProductCode = "FRS001", ProductName = "Crispy French Fries", UnitPrice = 55.00m, IsActive = true, CreatedDate = DateTime.UtcNow },
                new Product { ProductCode = "DRK001", ProductName = "Iced Beverage", UnitPrice = 40.00m, IsActive = true, CreatedDate = DateTime.UtcNow }
            );
            await tenantDb.SaveChangesAsync();
        }

        if (!await tenantDb.Customers.AnyAsync())
        {
            tenantDb.Customers.Add(new Customer
            {
                CustomerCode = "CUST001",
                CustomerName = "Juan Dela Cruz",
                ContactNumber = "09171234567",
                EmailAddress = "juan@example.com",
                Address = "Davao City",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            });
            await tenantDb.SaveChangesAsync();
        }
        logger.LogInformation("Tenant 1 MonsterASP Cloud synchronization and migration succeeded.");
    }
    catch (Exception ex)
    {
        logger.LogWarning(ex, "Tenant 1 database sync/migration notice: {Message}", ex.Message);
    }
}

app.Run();
