using SnapLink.Api.DTOs;

namespace SnapLink.Api.Services;

public interface ILinkService
{
    Task<ShortLinkResponse?> CreateAsync(CreateLinkRequest request, CancellationToken cancellationToken);

    Task<PagedLinksResponse> ListAsync(int page, int pageSize, CancellationToken cancellationToken);

    Task<LinkStatsResponse?> GetStatsAsync(string code, CancellationToken cancellationToken);

    Task<bool> DeleteAsync(string code, CancellationToken cancellationToken);

    Task<(string? TargetUrl, bool Expired)> ResolveRedirectAsync(string code, CancellationToken cancellationToken);

    Task RecordClickAsync(string code, string? referrer, string? userAgent, CancellationToken cancellationToken);
}
