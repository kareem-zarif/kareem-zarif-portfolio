namespace KareemPortfolio.Domain.Exceptions;

public class PortfolioBusinessException : Exception
{
    public PortfolioBusinessException(string code, string messageKey, object? details = null)
        : base(messageKey)
    {
        Code = code;
        MessageKey = messageKey;
        Details = details;
    }

    public string Code { get; }

    public string MessageKey { get; }

    public object? Details { get; }
}
