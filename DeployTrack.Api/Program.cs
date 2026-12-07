using System.Text.Json.Serialization;
using DeployTrack.Api.Data;
using DeployTrack.Api.Errors;
using DeployTrack.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers(options =>
    {
        // Report validation errors under the JSON field names ("name") instead of the
        // C# property names ("Name").
        options.ModelMetadataDetailsProviders.Add(new SystemTextJsonValidationMetadataProvider());
    })
    .AddJsonOptions(options =>
    {
        // Enums are written and read as text, for example "Production" instead of 3.
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = ValidationResponses.Create;
});

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DeployTrack")));

builder.Services.AddScoped<ProjectService>();
builder.Services.AddScoped<EnvironmentService>();
builder.Services.AddScoped<DeploymentService>();

var app = builder.Build();

// Create or update the database schema and fill it with demo data on startup, so a
// fresh clone only needs "docker compose up" and "dotnet run".
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    // Password for the seeded demo users. The local value lives in appsettings.json;
    // a deployed copy sets its own through the DemoUsers__Password environment variable.
    string demoPassword = builder.Configuration["DemoUsers:Password"]
        ?? throw new InvalidOperationException("DemoUsers:Password is not configured.");
    DbSeeder.Seed(db, demoPassword);
}

app.UseExceptionHandler();

// Gives empty error responses, such as 404 for an unknown address, a ProblemDetails body.
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    // The OpenAPI document is served at /openapi/v1.json and the Scalar UI at /scalar.
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapControllers();

app.Run();
