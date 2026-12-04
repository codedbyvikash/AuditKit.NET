using AuditKit.AspNetCore.Extensions;
using AuditKit.Core.Options;
using AuditKit.EntityFrameworkCore.Extensions;
using AuditKit.PostgreSql.Extensions;
using AuditKit.Sample.API.Persistence;
using AuditKit.SqlServer.Extensions;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Register API services.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Load AuditKit configuration.
builder.Services.Configure<AuditKitOptions>(
    builder.Configuration.GetSection("AuditKit"));

// Register automatic entity audit logging.
builder.Services.AddAuditKitEntityFrameworkCore();

// Register automatic HTTP logging.
builder.Services.AddAuditKitAspNetCore();

// Read the selected database provider.
var storageProvider = builder.Configuration[
    "AuditKit:StorageProvider"] ?? "SqlServer";

// Configure database and audit storage.
switch (storageProvider.ToLowerInvariant())
{
    case "sqlserver":

        var sqlConnection = builder.Configuration
            .GetConnectionString("SqlServer")!;

        builder.Services.AddAuditKitSqlServer(options =>
        {
            options.ConnectionString = sqlConnection;
        });

        builder.Services.AddDbContext<ApplicationDbContext>(
            (serviceProvider, options) =>
            {
                options.UseSqlServer(sqlConnection);

                options.UseAuditKit(serviceProvider);
            });

        break;

    case "postgresql":

        var postgresConnection = builder.Configuration
            .GetConnectionString("PostgreSql")!;

        builder.Services.AddAuditKitPostgreSql(options =>
        {
            options.ConnectionString = postgresConnection;
        });

        builder.Services.AddDbContext<ApplicationDbContext>(
            (serviceProvider, options) =>
            {
                options.UseNpgsql(postgresConnection);

                options.UseAuditKit(serviceProvider);
            });

        break;

    default:

        throw new InvalidOperationException(
            $"Unsupported provider: {storageProvider}");
}

var app = builder.Build();

// Enable Swagger and initialize local audit tables.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    if (storageProvider.Equals(
        "SqlServer",
        StringComparison.OrdinalIgnoreCase))
    {
        await app.Services
            .InitializeAuditKitSqlServerAsync();
    }
    else
    {
        await app.Services
            .InitializeAuditKitPostgreSqlAsync();
    }
}

app.UseHttpsRedirection();

// Add automatic HTTP logging.
app.UseAuditKit();

// Handle application errors inside the logging middleware.
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = 500;

        await context.Response.WriteAsJsonAsync(new
        {
            message = "An unexpected error occurred."
        });
    });
});

app.UseAuthorization();

app.MapControllers();

app.Run();