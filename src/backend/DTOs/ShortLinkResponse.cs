namespace SnapLink.Api.DTOs;

/// <summary>Short link details returned by the API.</summary>
public sealed record ShortLinkResponse(
    long Id,
    string ShortCode,
    string ShortUrl,
    string LongUrl,
    DateTimeOffset CreatedAt,
    DateTimeOffset? ExpiresAt,
    long ClickCount);
