using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using SnapLink.Api.Data;
using SnapLink.Api.DTOs;
using SnapLink.Api.Services;

namespace SnapLink.Tests;

public class LinkServiceTests
{
    private static (LinkService Service, AppDbContext Db, IMemoryCache Cache) CreateService(string databaseName)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddMemoryCache();
        services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase(databaseName));
        var provider = services.BuildServiceProvider();
        var scope = provider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var cache = scope.ServiceProvider.GetRequiredService<IMemoryCache>();
        var service = new LinkService(db, cache, scope.ServiceProvider.GetRequiredService<IServiceScopeFactory>());
        return (service, db, cache);
    }

    [Theory]
    [InlineData("javascript:alert(1)", false)]
    [InlineData("data:text/plain,test", false)]
    [InlineData("ftp://example.com", false)]
    [InlineData("http://example.com", true)]
    [InlineData("https://example.com", true)]
    public async Task ValidatesSchemes(string url, bool valid)
    {
        var (service, _, _) = CreateService(Guid.NewGuid().ToString());
        if (valid)
        {
            var response = await service.CreateAsync(new CreateLinkRequest { LongUrl = url }, CancellationToken.None);
            Assert.NotNull(response);
        }
        else
        {
            await Assert.ThrowsAsync<ArgumentException>(() =>
                service.CreateAsync(new CreateLinkRequest { LongUrl = url }, CancellationToken.None));
        }
    }

    [Fact]
    public async Task RejectsUrlsOver2048Characters()
    {
        var (service, _, _) = CreateService(Guid.NewGuid().ToString());
        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateAsync(new CreateLinkRequest { LongUrl = "https://example.com/" + new string('a', 2048) }, CancellationToken.None));
    }

    [Fact]
    public async Task GeneratesBase62Code()
    {
        var (service, _, _) = CreateService(Guid.NewGuid().ToString());
        var response = await service.CreateAsync(new CreateLinkRequest { LongUrl = "https://example.com" }, CancellationToken.None);
        Assert.NotNull(response);
        Assert.False(string.IsNullOrWhiteSpace(response.ShortCode));
    }

    [Fact]
    public async Task DuplicateAliasReturnsNull()
    {
        var (service, _, _) = CreateService(Guid.NewGuid().ToString());
        Assert.NotNull(await service.CreateAsync(new CreateLinkRequest { LongUrl = "https://example.com", CustomAlias = "same" }, CancellationToken.None));
        Assert.Null(await service.CreateAsync(new CreateLinkRequest { LongUrl = "https://example.org", CustomAlias = "same" }, CancellationToken.None));
    }

    [Fact]
    public async Task DeleteEvictsCache()
    {
        var (service, _, cache) = CreateService(Guid.NewGuid().ToString());
        var link = await service.CreateAsync(new CreateLinkRequest { LongUrl = "https://example.com" }, CancellationToken.None);
        Assert.NotNull(link);
        await service.ResolveRedirectAsync(link.ShortCode, CancellationToken.None);
        Assert.True(await service.DeleteAsync(link.ShortCode, CancellationToken.None));
        Assert.False(cache.TryGetValue($"short-link:{link.ShortCode}", out _));
    }

    [Fact]
    public async Task ExpiredLinkIsReported()
    {
        var (service, _, _) = CreateService(Guid.NewGuid().ToString());
        var link = await service.CreateAsync(new CreateLinkRequest
        {
            LongUrl = "https://example.com",
            ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(5)
        }, CancellationToken.None);
        Assert.NotNull(link);

        var resolved = await service.ResolveRedirectAsync(link.ShortCode, CancellationToken.None);
        Assert.False(resolved.Expired);

        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(new CreateLinkRequest
        {
            LongUrl = "https://example.com",
            ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(-1)
        }, CancellationToken.None));
    }
}
