using KareemPortfolio.Domain.Exceptions;

namespace KareemPortfolio.Domain.PortfolioIdentity;

public sealed record LocalizedText
{
    public LocalizedText(string en, string ar)
    {
        En = Normalize(en);
        Ar = Normalize(ar);
    }

    public string En { get; init; }

    public string Ar { get; init; }

    public string Resolve(string culture)
    {
        return culture.Equals("ar", StringComparison.OrdinalIgnoreCase) ? Ar : En;
    }

    public void Validate(string field, ICollection<PortfolioValidationError> errors, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(En))
        {
            errors.Add(new PortfolioValidationError($"{field}.en", "Errors.LocalizedText.EnglishRequired"));
        }

        if (string.IsNullOrWhiteSpace(Ar))
        {
            errors.Add(new PortfolioValidationError($"{field}.ar", "Errors.LocalizedText.ArabicRequired"));
        }

        if (En.Length > maxLength)
        {
            errors.Add(new PortfolioValidationError($"{field}.en", "Errors.LocalizedText.EnglishTooLong"));
        }

        if (Ar.Length > maxLength)
        {
            errors.Add(new PortfolioValidationError($"{field}.ar", "Errors.LocalizedText.ArabicTooLong"));
        }
    }

    private static string Normalize(string value)
    {
        return (value ?? string.Empty).Trim();
    }
}
