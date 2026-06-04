namespace KareemPortfolio.Application.Contracts.Abstractions;

public interface IPortfolioStringLocalizer
{
    string this[string key, string? culture = null] { get; }

    string NormalizeCulture(string? culture);

    string ResolveDirection(string culture);
}
