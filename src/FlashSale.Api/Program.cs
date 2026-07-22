using System.Security.Claims;
using System.Threading.RateLimiting;
using FlashSale.Api.Middleware;
using FlashSale.Application.Validators;
using FlashSale.Infrastructure;
using FluentValidation;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.OpenApi;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// -----------------------------------------------------------------------------
// 1. Configure Serilog Structured Logging
// -----------------------------------------------------------------------------
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

// -----------------------------------------------------------------------------
// 2. Dependency Injection - Service Registration
// -----------------------------------------------------------------------------
builder.Services.AddControllers();

// Register FluentValidation Validators
builder.Services.AddValidatorsFromAssemblyContaining<CreateOrderRequestDtoValidator>();

// Register Global Exception Handler & Problem Details (RFC 7807)
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Register Infrastructure Services (EF Core, Identity, JWT, Redis)
builder.Services.AddInfrastructureServices(builder.Configuration);

// Configure ASP.NET Core Rate Limiting
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        context.HttpContext.Response.ContentType = "application/json";

        var response = new
        {
            Status = 429,
            Title = "Too Many Requests",
            Message = "Rate limit exceeded. Please wait before attempting another purchase."
        };

        await context.HttpContext.Response.WriteAsJsonAsync(response, token);
    };

    options.AddPolicy("OrderPurchasePolicy", httpContext =>
    {
        var partitionKey = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier) 
            ?? httpContext.User.FindFirstValue("sub")
            ?? httpContext.Connection.RemoteIpAddress?.ToString()
            ?? "anonymous";

        return RateLimitPartition.GetFixedWindowLimiter(partitionKey, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 5,
            Window = TimeSpan.FromSeconds(10),
            QueueLimit = 0
        });
    });
});

// Add API Explorer and Swagger Generator
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Flash Sale API",
        Version = "v1",
        Description = "High-Performance Distributed Flash Sale REST API built with Clean Architecture, ASP.NET Core, EF Core, SQL Server, and Redis."
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter JWT Bearer token format: Bearer <your-token>"
    });
});

var app = builder.Build();

// -----------------------------------------------------------------------------
// 3. HTTP Request Pipeline (Middleware) Configuration
// -----------------------------------------------------------------------------
// Global Exception Handling Middleware MUST be first in HTTP pipeline
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Flash Sale API v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseSerilogRequestLogging();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapControllers();

app.Run();

public partial class Program { }
