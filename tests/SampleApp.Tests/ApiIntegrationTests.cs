using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using DotNet10.SampleApp.Web.Models;

namespace DotNet10.SampleApp.Tests;

public sealed class ApiIntegrationTests : IClassFixture<SampleAppFactory>
{
    private readonly HttpClient _client;
    private readonly SampleAppFactory _factory;

    public ApiIntegrationTests(SampleAppFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetCatalog_ReturnsSeededItems()
    {
        var items = await _client.GetFromJsonAsync<List<CatalogItem>>("/api/catalog");

        Assert.NotNull(items);
        Assert.NotEmpty(items);
        Assert.Contains(items, item => item.Name == "Catalog API");
    }

    [Fact]
    public async Task CreateCatalogItem_ReturnsCreated()
    {
        var response = await _client.PostAsJsonAsync("/api/catalog", new CreateCatalogItemInputModel
        {
            Name = "Integration Verified",
            Description = "Created through the API integration test pipeline.",
            Category = "Testing",
            Price = 88m,
            IsActive = true
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<CatalogItem>();
        Assert.NotNull(created);
        Assert.Equal("Integration Verified", created.Name);
    }

    [Fact]
    public async Task HealthEndpoint_ReturnsOk()
    {
        var response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task DemoLogin_AsAdmin_AllowsOperationsAccess()
    {
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = true
        });

        var loginResponse = await client.GetAsync("/account/demologin?userName=admin");
        var operationsResponse = await client.GetAsync("/operations");

        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, operationsResponse.StatusCode);
        Assert.Contains("Queue background work", await operationsResponse.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task MetricsEndpoint_ReturnsOperationalPayload()
    {
        var response = await _client.GetAsync("/metrics");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadAsStringAsync();
        Assert.Contains("processedJobs", payload);
        Assert.Contains("recentDiagnostics", payload);
    }

    [Fact]
    public async Task ApiRequests_IncludeCorrelationAndTimingHeaders()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/catalog");
        request.Headers.Add("X-Correlation-ID", "test-correlation-123");

        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(response.Headers.Contains("X-Correlation-ID"));
        Assert.True(response.Headers.Contains("X-Request-Duration-ms"));
        Assert.Equal("test-correlation-123", response.Headers.GetValues("X-Correlation-ID").Single());
    }

    [Fact]
    public async Task DiagnosticsEndpoint_ReturnsRecentEvents()
    {
        await _client.GetAsync("/api/catalog");

        var response = await _client.GetAsync("/api/diagnostics");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadAsStringAsync();
        Assert.Contains("HTTP", payload);
        Assert.Contains("/api/catalog", payload);
    }
}
