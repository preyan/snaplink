namespace SnapLink.Api.Models;

public class ClickEvent
{
    public long Id { get; set; }

    public long ShortLinkId { get; set; }

    public DateTimeOffset ClickedAt { get; set; }

    public string? Referrer { get; set; }

    public string? UserAgent { get; set; }

    public ShortLink ShortLink { get; set; } = null!;
}
