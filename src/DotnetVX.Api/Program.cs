using DotnetVX.Api.Features.Users;
using DotnetVX.Api.Infrastructure;
using DotnetVX.Api.Infrastructure.Data;
using DotnetVX.Api.Infrastructure.Http;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddCoreConfiguration(builder.Configuration)
    .AddInfrastructure(builder.Configuration)
    .AddApiSecurity()
    .AddApiDocumentation();

builder.Services.AddScoped<UserService>();
builder.Services.AddControllers();

var app = builder.Build();

await DbInitializer.InitializeAsync(app.Services);

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseExceptionHandler();
app.UseDotnetVxDocs();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseCors("DefaultCors");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("live"),
});

app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready"),
});

app.MapControllers().RequireRateLimiting("fixed");

app.Run();

public partial class Program;
