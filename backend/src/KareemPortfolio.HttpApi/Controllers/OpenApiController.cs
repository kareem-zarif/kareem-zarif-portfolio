using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KareemPortfolio.HttpApi.Controllers;

[ApiController]
[AllowAnonymous]
[Route("swagger")]
public sealed class OpenApiController : ControllerBase
{
    [HttpGet("v1/swagger.json")]
    public IActionResult Get()
    {
        return Ok(new
        {
            openapi = "3.0.3",
            info = new
            {
                title = "Kareem Zarif Portfolio API",
                version = "v1",
                description = "Backend API for the full-stack portfolio MVP."
            },
            paths = new Dictionary<string, object>
            {
                ["/api/portfolio/identity"] = new
                {
                    get = new
                    {
                        summary = "Get localized portfolio identity and frontend design profile.",
                        parameters = new object[]
                        {
                            new { name = "culture", @in = "query", schema = new { type = "string", example = "en" } },
                            new { name = "theme", @in = "query", schema = new { type = "string", example = "dark" } }
                        },
                        responses = new Dictionary<string, object>
                        {
                            ["200"] = new { description = "Portfolio identity DTO." }
                        }
                    },
                    put = new
                    {
                        summary = "Update portfolio identity. Requires Portfolio.Identity.Manage permission.",
                        security = new object[] { new Dictionary<string, string[]> { ["bearerAuth"] = [] } },
                        responses = new Dictionary<string, object>
                        {
                            ["200"] = new { description = "Updated portfolio identity DTO." },
                            ["401"] = new { description = "Unauthorized." }
                        }
                    }
                },
                ["/api/auth/login"] = new
                {
                    post = new
                    {
                        summary = "Login as admin and receive a bearer token.",
                        responses = new Dictionary<string, object>
                        {
                            ["200"] = new { description = "Bearer token DTO." },
                            ["400"] = new { description = "Invalid credentials." }
                        }
                    }
                }
            },
            components = new
            {
                securitySchemes = new
                {
                    bearerAuth = new
                    {
                        type = "http",
                        scheme = "bearer",
                        bearerFormat = "JWT"
                    }
                }
            }
        });
    }
}
