using KareemPortfolio.Application;
using KareemPortfolio.Application.Contracts.Abstractions;
using KareemPortfolio.Application.Contracts.Authentication;
using KareemPortfolio.Application.Contracts.Permissions;
using KareemPortfolio.HttpApi.Authentication;
using KareemPortfolio.HttpApi.Localization;
using KareemPortfolio.HttpApi.Middleware;
using KareemPortfolio.Infrastructure;
using Microsoft.AspNetCore.Authentication;
using Microsoft.OpenApi;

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
    options.AddPolicy(
        PortfolioPermissions.AppShell.Manage,
        policy => policy.RequireClaim("permission", PortfolioPermissions.AppShell.Manage));
    options.AddPolicy(
        PortfolioPermissions.HomePage.Manage,
        policy => policy.RequireClaim("permission", PortfolioPermissions.HomePage.Manage));
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Kareem Zarif Portfolio API",
        Version = "v1",
        Description = "Backend API for the full-stack portfolio MVP."
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter the bearer token returned from /api/auth/login."
    });
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});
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

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Kareem Zarif Portfolio API v1");
    });
}

app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseHttpsRedirection();
app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
