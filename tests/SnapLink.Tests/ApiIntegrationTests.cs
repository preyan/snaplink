using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace SnapLink.Tests;

public class ApiIntegrationTests : IClassFixture<SnapLinkWebApplicationFactory>
{
    private readonly HttpClient client;

    public ApiIntegrationTests(SnapLinkWebApplicationFactory factory)
    {
        client = factory.CreateClient(new Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
    }

    [Fact]
    public async Task HealthReturnsOkWithSecurityHeaders()
    {
        var response = await client.GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("nosniff", response.Headers.GetValues("X-Content-Type-Options").Single());
        Assert.Equal("DENY", response.Headers.GetValues("X-Frame-Options").Single());
        Assert.Equal("no-referrer", response.Headers.GetValues("Referrer-Policy").Single());
    }

    [Fact]
    public async Task CreateValidInvalidAndDuplicateAlias()
    {
        var valid = await client.PostAsJsonAsync("/api/links", new { longUrl = "https://example.com", customAlias = "apiunique" });
        Assert.Equal(HttpStatusCode.Created, valid.StatusCode);

        var invalid = await client.PostAsJsonAsync("/api/links", new { longUrl = "javascript:alert(1)" });
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);

        var duplicate = await client.PostAsJsonAsync("/api/links", new { longUrl = "https://example.org", customAlias = "apiunique" });
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
    }

    [Fact]
    public async Task ListRedirectStatsAndDeleteFlow()
    {
        var created = await client.PostAsJsonAsync("/api/links", new { longUrl = "https://example.com" });
        var createdJson = await created.Content.ReadFromJsonAsync<JsonElement>();
        var code = createdJson.GetProperty("shortCode").GetString()!;

        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/links")).StatusCode);
        var redirect = await client.GetAsync($"/{code}");
        Assert.Equal(HttpStatusCode.Redirect, redirect.StatusCode);
        Assert.Equal("https://example.com/", redirect.Headers.Location?.ToString());

        var stats = await client.GetAsync($"/api/links/{code}/stats");
        Assert.Equal(HttpStatusCode.OK, stats.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync($"/api/links/{code}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"/{code}")).StatusCode);
    }
}
