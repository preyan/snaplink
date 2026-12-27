namespace SnapLink.Api.DTOs;

/// <summary>Short link details returned by the API.</summary>
public sealed record LinkResponse(
    long Id,
    string ShortCode,
    string OriginalUrl,
    bool CustomAlias,
    DateTimeOffset CreatedAt,
    DateTimeOffset? ExpiresAt,
    long ClickCount);
