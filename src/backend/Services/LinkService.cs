using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using SnapLink.Api.Data;
using SnapLink.Api.DTOs;
using SnapLink.Api.Models;

namespace SnapLink.Api.Services;

public sealed class LinkService(
    AppDbContext dbContext,
    IMemoryCache cache,
    IServiceScopeFactory scopeFactory) : ILinkService
{
    private static string CacheKey(string code) => $"short-link:{code}";

    public async Task<ShortLinkResponse?> CreateAsync(CreateLinkRequest request, CancellationToken cancellationToken)
    {
        if (request.LongUrl.Length > 2048)
        {
            throw new ArgumentException("LongUrl must not exceed 2048 characters.", nameof(request));
        }

        if (!Uri.TryCreate(request.LongUrl, UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException("LongUrl must be an absolute HTTP or HTTPS URL.", nameof(request));
        }

        if (request.ExpiresAt.HasValue && request.ExpiresAt.Value <= DateTimeOffset.UtcNow)
        {
            throw new ArgumentException("ExpiresAt must be in the future.", nameof(request));
        }

        var customCode = request.CustomAlias?.Trim();
        if (customCode is not null && (customCode.Length == 0 || customCode.Length > 16
            || customCode.Any(character => !char.IsAsciiDigit(character)
                && (character < 'a' || character > 'z')
                && (character < 'A' || character > 'Z'))))
        {
            throw new ArgumentException("CustomAlias must be 1-16 Base62 characters.", nameof(request));
        }

        if (customCode is not null &&
            await dbContext.ShortLinks.AnyAsync(link => link.ShortCode == customCode, cancellationToken))
        {
            return null;
        }

        var shortLink = new ShortLink
        {
            ShortCode = customCode ?? $"_{Guid.NewGuid():N}"[..16],
            OriginalUrl = uri.ToString(),
            CustomAlias = customCode is not null,
            CreatedAt = DateTimeOffset.UtcNow,
            ExpiresAt = request.ExpiresAt,
            ClickCount = 0
        };

        dbContext.ShortLinks.Add(shortLink);

        if (customCode is null)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            shortLink.ShortCode = Base62Encoder.Encode(shortLink.Id);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        cache.Set(CacheKey(shortLink.ShortCode), (shortLink.OriginalUrl, shortLink.ExpiresAt));
        return Map(shortLink);
    }

    public async Task<PagedLinksResponse> ListAsync(int page, int pageSize, CancellationToken cancellationToken)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var query = dbContext.ShortLinks.AsNoTracking();
        var totalCount = await query.CountAsync(cancellationToken);
        var links = await query
            .OrderByDescending(link => link.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedLinksResponse(
            links.Select(Map).ToList(),
            page,
            pageSize,
            totalCount);
    }

    public async Task<LinkStatsResponse?> GetStatsAsync(string code, CancellationToken cancellationToken)
    {
        var link = await dbContext.ShortLinks
            .AsNoTracking()
            .SingleOrDefaultAsync(shortLink => shortLink.ShortCode == code, cancellationToken);
        if (link is null)
        {
            return null;
        }

        var since = DateTimeOffset.UtcNow.AddDays(-7);
        var events = await dbContext.ClickEvents
            .AsNoTracking()
            .Where(click => click.ShortLinkId == link.Id && click.ClickedAt >= since)
            .OrderByDescending(click => click.ClickedAt)
            .ToListAsync(cancellationToken);

        var recent = events.Take(20)
            .Select(click => new ClickEventResponse(click.Id, click.ClickedAt, click.Referrer, click.UserAgent))
            .ToList();
        var today = DateTimeOffset.UtcNow.UtcDateTime.Date;
        var daily = Enumerable.Range(0, 7)
            .Select(offset =>
            {
                var date = today.AddDays(offset - 6);
                var dateOffset = new DateTimeOffset(
                    DateTime.SpecifyKind(date, DateTimeKind.Utc));
                return new DailyClickCount(
                    dateOffset,
                    events.Count(click => click.ClickedAt.UtcDateTime.Date == date));
            })
            .ToList();
        var referrers = events
            .GroupBy(click => string.IsNullOrWhiteSpace(click.Referrer) ? "Direct" : click.Referrer!)
            .Select(group => new ReferrerCount(group.Key, group.LongCount()))
            .OrderByDescending(item => item.Count)
            .Take(10)
            .ToList();

        return new LinkStatsResponse(
            link.Id,
            link.ShortCode,
            $"/{link.ShortCode}",
            link.OriginalUrl,
            link.CreatedAt,
            link.ExpiresAt,
            link.ClickCount,
            daily,
            referrers,
            recent);
    }

    public async Task<bool> DeleteAsync(string code, CancellationToken cancellationToken)
    {
        var link = await dbContext.ShortLinks
            .SingleOrDefaultAsync(shortLink => shortLink.ShortCode == code, cancellationToken);
        if (link is null)
        {
            return false;
        }

        dbContext.ShortLinks.Remove(link);
        await dbContext.SaveChangesAsync(cancellationToken);
        cache.Remove(CacheKey(code));
        return true;
    }

    public async Task<(string? TargetUrl, bool Expired)> ResolveRedirectAsync(string code, CancellationToken cancellationToken)
    {
        if (cache.TryGetValue(CacheKey(code), out (string TargetUrl, DateTimeOffset? ExpiresAt) cached))
        {
            if (cached.ExpiresAt.HasValue && cached.ExpiresAt.Value <= DateTimeOffset.UtcNow)
            {
                cache.Remove(CacheKey(code));
                return (null, true);
            }

            return (cached.TargetUrl, false);
        }

        var link = await dbContext.ShortLinks
            .AsNoTracking()
            .SingleOrDefaultAsync(shortLink => shortLink.ShortCode == code, cancellationToken);
        if (link is null)
        {
            return (null, false);
        }

        if (link.ExpiresAt.HasValue && link.ExpiresAt.Value <= DateTimeOffset.UtcNow)
        {
            cache.Remove(CacheKey(code));
            return (null, true);
        }

        cache.Set(CacheKey(code), (link.OriginalUrl, link.ExpiresAt));
        return (link.OriginalUrl, false);
    }

    public Task RecordClickAsync(string code, string? referrer, string? userAgent, CancellationToken cancellationToken)
    {
        _ = Task.Run(async () =>
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var scopedDbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var link = await scopedDbContext.ShortLinks
                .SingleOrDefaultAsync(shortLink => shortLink.ShortCode == code);
            if (link is null)
            {
                return;
            }

            link.ClickCount++;
            scopedDbContext.ClickEvents.Add(new ClickEvent
            {
                ShortLinkId = link.Id,
                ShortLink = link,
                ClickedAt = DateTimeOffset.UtcNow,
                Referrer = referrer,
                UserAgent = userAgent
            });
            await scopedDbContext.SaveChangesAsync();
        });
        return Task.CompletedTask;
    }

    private static ShortLinkResponse Map(ShortLink link) =>
        new(link.Id, link.ShortCode, $"/{link.ShortCode}", link.OriginalUrl,
            link.CreatedAt, link.ExpiresAt, link.ClickCount);
}
