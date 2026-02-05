using CrmAi.Api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ===== Database =====
builder.Services.AddDbContext<CrmDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// ===== Health Checks =====
builder.Services.AddHealthChecks()
    .AddDbContextCheck<CrmDbContext>();

// ===== OpenAPI =====
builder.Services.AddOpenApi();

// ===== ProblemDetails =====
builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        context.ProblemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
    };
});

var app = builder.Build();

// ===== Exception Handling com ProblemDetails =====
app.UseExceptionHandler();
app.UseStatusCodePages();

// ===== Development =====
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();

// ===== Health Endpoint =====
app.MapHealthChecks("/health");

// ===== API Info Endpoint =====
app.MapGet("/", () => Results.Ok(new
{
    name = "CRM-AI API",
    version = "1.0.0",
    status = "running"
}))
.WithName("GetApiInfo")
.WithTags("Info");

app.Run();
