using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Scalar.AspNetCore;
using ShopStock.API.Extensions;
using ShopStock.API.Middlewares;
using ShopStock.Services;

var builder = WebApplication.CreateBuilder(args);

// Layers: API → Services → Repositories (ADR-0005). AddServices also registers the repository layer.
builder.Services.AddServices(builder.Configuration);

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
        // Enums travel as the same snake_case text as in the database: "return_hold".
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseLower)));

builder.Services.AddProblemDetails(options => options.CustomizeProblemDetails = ProblemDetailsDefaults.AddCode);
builder.Services.AddExceptionHandler<AppExceptionHandler>();
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(); // API docs in the browser at /scalar (NFR-MNT-03)
}

app.MapControllers();

// API and database status (NFR-MNT-06). 200 when healthy, 503 otherwise.
app.MapHealthChecks("/health", new HealthCheckOptions { ResponseWriter = WriteHealthAsync });

await app.InitializeDatabaseIfEnabledAsync();
await app.RunAsync();

static Task WriteHealthAsync(HttpContext context, HealthReport report) =>
    context.Response.WriteAsJsonAsync(new
    {
        status = report.Status.ToString(),
        checks = report.Entries.ToDictionary(entry => entry.Key, entry => entry.Value.Status.ToString()),
    });
