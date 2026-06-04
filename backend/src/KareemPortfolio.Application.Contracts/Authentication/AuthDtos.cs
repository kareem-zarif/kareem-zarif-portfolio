namespace KareemPortfolio.Application.Contracts.Authentication;

public sealed record LoginRequestDto(string UserName, string Password);

public sealed record LoginResultDto(
    string AccessToken,
    string TokenType,
    DateTimeOffset ExpiresAtUtc,
    IReadOnlyList<string> Permissions);
