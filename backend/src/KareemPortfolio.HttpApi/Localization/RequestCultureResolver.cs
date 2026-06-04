using KareemPortfolio.Application.Contracts.Abstractions;

namespace KareemPortfolio.HttpApi.Localization;

public sealed class RequestCultureResolver
{
    private readonly IPortfolioStringLocalizer _localizer;

    public RequestCultureResolver(IPortfolioStringLocalizer localizer)
    {
        _localizer = localizer;
    }

    public string Resolve(HttpContext context)
    {
        var queryCulture = context.Request.Query["culture"].FirstOrDefault();
        if (!string.IsNullOrWhiteSpace(queryCulture))
        {
            return _localizer.NormalizeCulture(queryCulture);
        }

        var acceptLanguage = context.Request.Headers.AcceptLanguage.FirstOrDefault();
        return _localizer.NormalizeCulture(acceptLanguage);
    }
}
