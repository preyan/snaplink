namespace SnapLink.Api.DTOs;

/// <summary>Paginated short-link results.</summary>
public sealed record PagedLinksResponse(
    IReadOnlyList<ShortLinkResponse> Items,
    int Page,
    int PageSize,
    int TotalCount);
