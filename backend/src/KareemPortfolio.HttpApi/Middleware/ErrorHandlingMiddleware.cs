using System.Net;
using KareemPortfolio.Application.Contracts.Abstractions;
using KareemPortfolio.Domain.Errors;
using KareemPortfolio.Domain.Exceptions;
using KareemPortfolio.HttpApi.Localization;

namespace KareemPortfolio.HttpApi.Middleware;

public sealed class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;

    public ErrorHandlingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context,
        IPortfolioStringLocalizer localizer,
        RequestCultureResolver cultureResolver)
    {
        try
        {
            await _next(context);
        }
        catch (PortfolioValidationException exception)
        {
            await WriteAsync(
                context,
                localizer,
                cultureResolver,
                HttpStatusCode.BadRequest,
                exception.Code,
                exception.MessageKey,
                exception.Errors.Select(error => new
                {
                    error.Field,
                    Message = localizer[error.MessageKey, cultureResolver.Resolve(context)],
                    error.MessageKey
                }));
        }
        catch (PortfolioBusinessException exception)
        {
            await WriteAsync(
                context,
                localizer,
                cultureResolver,
                HttpStatusCode.BadRequest,
                exception.Code,
                exception.MessageKey,
                exception.Details);
        }
        catch
        {
            await WriteAsync(
                context,
                localizer,
                cultureResolver,
                HttpStatusCode.InternalServerError,
                PortfolioErrorCodes.Unexpected,
                "Errors.Common.Unexpected",
                null);
        }
    }

    private static async Task WriteAsync(
        HttpContext context,
        IPortfolioStringLocalizer localizer,
        RequestCultureResolver cultureResolver,
        HttpStatusCode statusCode,
        string code,
        string messageKey,
        object? details)
    {
        var culture = cultureResolver.Resolve(context);
        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsJsonAsync(new
        {
            Code = code,
            Message = localizer[messageKey, culture],
            MessageKey = messageKey,
            Culture = culture,
            Direction = localizer.ResolveDirection(culture),
            Details = details
        });
    }
}
