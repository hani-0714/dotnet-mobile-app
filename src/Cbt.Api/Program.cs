using System.Threading.RateLimiting;
using Asp.Versioning;
using Cbt.Api.Middleware;
using Cbt.Application;
using Cbt.Infrastructure;
using Cbt.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

InsertLocalConfiguration(builder);

builder.Host.UseSerilog((context, config) =>
    config.ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext()
        .WriteTo.Console());

builder.Services.Configure<ApiBehaviorOptions>(o =>
    o.SuppressModelStateInvalidFilter = false);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration, builder.Environment);

builder.Services.AddApiVersioning(o =>
{
    o.DefaultApiVersion = new ApiVersion(1, 0);
    o.AssumeDefaultVersionWhenUnspecified = true;
    o.ReportApiVersions = true;
}).AddApiExplorer(o =>
{
    o.GroupNameFormat = "'v'VVV";
    o.SubstituteApiVersionInUrl = true;
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHealthChecks();
if (!builder.Environment.IsEnvironment("Testing"))
{
    builder.Services.AddHealthChecks()
        .AddDbContextCheck<AppDbContext>("database");
}

builder.Services.AddRateLimiter(options =>
{
    options.AddPolicy("otp", httpContext => RateLimitPartition.GetFixedWindowLimiter(
        httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 20,
            Window = TimeSpan.FromMinutes(1)
        }));
});

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseSerilogRequestLogging();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRateLimiter();
app.MapControllers();
app.MapHealthChecks("/health");
app.MapHealthChecks("/health/ready");

if (app.Environment.IsDevelopment())
{
    try
    {
        await DatabaseSeeder.SeedAsync(app.Services);
    }
    catch (Exception ex)
    {
        Log.Warning(ex, "Database seed skipped — update connection string and run migrations.");
    }
}

app.Run();

static void InsertLocalConfiguration(WebApplicationBuilder builder)
{
    var envName = builder.Environment.EnvironmentName;
    for (var i = 0; i < builder.Configuration.Sources.Count; i++)
    {
        if (builder.Configuration.Sources[i] is Microsoft.Extensions.Configuration.Json.JsonConfigurationSource { Path: not null } src
            && src.Path.Contains($"appsettings.{envName}.json", StringComparison.OrdinalIgnoreCase))
        {
            builder.Configuration.Sources.Insert(i + 1, new Microsoft.Extensions.Configuration.Json.JsonConfigurationSource
            {
                Path = "appsettings.Local.json",
                Optional = true,
                ReloadOnChange = true,
                FileProvider = builder.Environment.ContentRootFileProvider
            });
            break;
        }
    }

    if (!builder.Configuration.Sources.Any(s => s is Microsoft.Extensions.Configuration.Json.JsonConfigurationSource f && f.Path?.Contains("appsettings.Local.json") == true))
    {
        for (var i = 0; i < builder.Configuration.Sources.Count; i++)
        {
            if (builder.Configuration.Sources[i] is Microsoft.Extensions.Configuration.Json.JsonConfigurationSource { Path: not null } src
                && src.Path.Equals("appsettings.json", StringComparison.OrdinalIgnoreCase))
            {
                builder.Configuration.Sources.Insert(i + 1, new Microsoft.Extensions.Configuration.Json.JsonConfigurationSource
                {
                    Path = "appsettings.Local.json",
                    Optional = true,
                    ReloadOnChange = true,
                    FileProvider = builder.Environment.ContentRootFileProvider
                });
                break;
            }
        }
    }
}

public partial class Program;
