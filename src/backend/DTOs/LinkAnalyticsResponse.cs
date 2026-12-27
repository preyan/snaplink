namespace SnapLink.Api.DTOs;

/// <summary>Analytics for a short link.</summary>
public sealed record LinkAnalyticsResponse(
    string ShortCode,
    string OriginalUrl,
    long ClickCount,
    DateTimeOffset CreatedAt,
    DateTimeOffset? ExpiresAt,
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
