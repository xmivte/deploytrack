using System.Text.Json.Serialization;
using DeployTrack.Api.Data;
using DeployTrack.Api.Errors;
using DeployTrack.Api.OpenApi;
using DeployTrack.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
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

// The OpenAPI document is built from these JSON options, not the ones above, so the
// converter is added here too. Otherwise the document describes enums as numbers.
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = ValidationResponses.Create;
});

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer<BearerSecurityTransformer>();
    options.AddOperationTransformer<BearerSecurityTransformer>();
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DeployTrack")));

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // Keep claim names exactly as written in the token ("sub", "role") instead of
        // letting .NET rename them to long XML-style URIs.
        options.MapInboundClaims = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = TokenService.GetSigningKey(builder.Configuration),
            ValidateLifetime = true,

            // By default .NET accepts tokens up to 5 minutes after they expire.
            ClockSkew = TimeSpan.Zero,

            NameClaimType = "sub",
            RoleClaimType = "role"
        };

        options.Events = new JwtBearerEvents
        {
            // Runs after the signature and expiry checks passed. A token whose id was put
            // on the revoked list at logout is rejected here, which gives 401.
            OnTokenValidated = async context =>
            {
                string? tokenId = context.Principal?.FindFirst("jti")?.Value;
                var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();

                bool revoked = await db.RevokedAccessTokens.AnyAsync(r => r.Jti == tokenId);
                if (revoked)
                {
                    context.Fail("The access token has been revoked.");
                }
            }
        };
    });

builder.Services.AddAuthorization();

// The frontend runs on a different address than the API, so the browser only lets it call
// the API if the API names that address here. Locally it is the Vite dev server; on Azure
// the list is replaced through Cors__AllowedOrigins__0 and so on.
string[] allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod());
});

builder.Services.AddScoped<ProjectService>();
builder.Services.AddScoped<EnvironmentService>();
builder.Services.AddScoped<DeploymentService>();
builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<UserService>();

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

// The OpenAPI document is served at /openapi/v1.json and the Scalar UI at /scalar. Both are
// also on in the deployed copy, so the API documentation can be opened from the website.
app.MapOpenApi();
app.MapScalarApiReference();

app.UseCors();

// Authentication reads the token and sets the user; authorization then checks
// [Authorize] rules against that user. The order matters.
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
