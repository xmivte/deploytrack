using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // The OpenAPI document is served at /openapi/v1.json and the Scalar UI at /scalar.
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapControllers();

app.Run();
