namespace KareemPortfolio.Domain.Exceptions;

public sealed class PortfolioValidationException : PortfolioBusinessException
{
    public PortfolioValidationException(string code, IReadOnlyList<PortfolioValidationError> errors)
        : base(code, "Errors.ValidationFailed", errors)
    {
        Errors = errors;
    }

    public IReadOnlyList<PortfolioValidationError> Errors { get; }
}

public sealed record PortfolioValidationError(string Field, string MessageKey);
