using KareemPortfolio.Application;
using KareemPortfolio.Application.Contracts.Abstractions;
using KareemPortfolio.Application.Contracts.Authentication;
using KareemPortfolio.Application.Contracts.Permissions;
using KareemPortfolio.HttpApi.Authentication;
using KareemPortfolio.HttpApi.Localization;
using KareemPortfolio.HttpApi.Middleware;
using KareemPortfolio.Infrastructure;
using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<PortfolioAuthenticationOptions>(
    builder.Configuration.GetSection(PortfolioAuthenticationOptions.SectionName));

builder.Services.AddSingleton<IPortfolioStringLocalizer, PortfolioStringLocalizer>();
builder.Services.AddSingleton<RequestCultureResolver>();
builder.Services.AddPortfolioApplication();
builder.Services.AddPortfolioInfrastructure();

builder.Services
    .AddAuthentication(PortfolioAuthenticationHandler.SchemeName)
    .AddScheme<AuthenticationSchemeOptions, PortfolioAuthenticationHandler>(
        PortfolioAuthenticationHandler.SchemeName,
        _ => { });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(
        PortfolioPermissions.Identity.Manage,
        policy => policy.RequireClaim("permission", PortfolioPermissions.Identity.Manage));
});

builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy
            .WithOrigins(builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? [])
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseHttpsRedirection();
app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
