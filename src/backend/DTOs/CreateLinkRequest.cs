namespace SnapLink.Api.DTOs;

/// <summary>Request payload for creating a short link.</summary>
public sealed record CreateLinkRequest
{
    public required string LongUrl { get; init; }

    public string? CustomAlias { get; init; }

    public DateTimeOffset? ExpiresAt { get; init; }
}
