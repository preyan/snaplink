namespace SnapLink.Api.DTOs;

/// <summary>Link metadata and analytics returned by the API.</summary>
public sealed record LinkStatsResponse(
    long Id,
    string ShortCode,
    string ShortUrl,
    string LongUrl,
    DateTimeOffset CreatedAt,
    DateTimeOffset? ExpiresAt,
    long ClickCount,
    IReadOnlyList<DailyClickCount> DailyClicks,
    IReadOnlyList<ReferrerCount> TopReferrers,
    IReadOnlyList<ClickEventResponse> RecentClicks);

/// <summary>A click count for a UTC date.</summary>
public sealed record DailyClickCount(DateTimeOffset Date, long Count);

/// <summary>A click count grouped by referrer.</summary>
public sealed record ReferrerCount(string Referrer, long Count);

/// <summary>A recent click event.</summary>
public sealed record ClickEventResponse(
    long Id,
    DateTimeOffset ClickedAt,
    string? Referrer,
    string? UserAgent);
