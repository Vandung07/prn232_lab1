using Microsoft.OpenApi.Models;
using PRN232.LAB1.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "PRN232 LAB1 LMS REST API",
        Version = "v1",
        Description = "Learning Management System API using 3-layer architecture."
    });
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not configured.");

builder.Services.AddLmsServices(connectionString);

var app = builder.Build();
var skipAutoMigration = builder.Configuration.GetValue("SkipAutoMigration", false) ||
                        string.Equals(
                            Environment.GetEnvironmentVariable("SKIP_AUTO_MIGRATION"),
                            "true",
                            StringComparison.OrdinalIgnoreCase);

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "PRN232 LAB1 LMS REST API v1");
});

if (!skipAutoMigration)
{
    await app.Services.ApplyLmsMigrationsAsync();
}

app.MapControllers();

await app.RunAsync();
