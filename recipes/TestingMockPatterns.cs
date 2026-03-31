// ============================================================================
// Recipe: Testing & Mock Patterns
// ============================================================================
// Patterns for testing code that uses the Trix SDK with WireMock.
// ============================================================================

using System.Net;
using System.Text.Json;
using Trix;
using Trix.Models;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;

namespace TrixRecipes;

/// <summary>
/// Demonstrates testing patterns for Trix SDK using WireMock.
/// </summary>
public static class TestingMockPatterns
{
    /// <summary>
    /// Creates a WireMock server configured for Trix API mocking.
    /// </summary>
    public static WireMockServer CreateMockServer()
    {
        var server = WireMockServer.Start();
        return server;
    }

    /// <summary>
    /// Creates a TrixClient configured to use the mock server.
    /// </summary>
    public static TrixClient CreateTestClient(WireMockServer server)
    {
        return new TrixClient(new TrixClientOptions
        {
            ApiKey = "test-api-key",
            BaseUrl = server.Url!,
            AllowInsecure = true
        });
    }

    /// <summary>
    /// Stubs a successful memory creation response.
    /// </summary>
    public static void StubMemoryCreate(WireMockServer server, Memory memory)
    {
        server
            .Given(Request.Create()
                .WithPath("/v1/memories")
                .UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.Created)
                .WithHeader("Content-Type", "application/json")
                .WithBody(JsonSerializer.Serialize(memory)));
    }

    /// <summary>
    /// Stubs a memory get response.
    /// </summary>
    public static void StubMemoryGet(WireMockServer server, string memoryId, Memory memory)
    {
        server
            .Given(Request.Create()
                .WithPath($"/v1/memories/{memoryId}")
                .UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithHeader("Content-Type", "application/json")
                .WithBody(JsonSerializer.Serialize(memory)));
    }

    /// <summary>
    /// Stubs a 404 not found response.
    /// </summary>
    public static void StubNotFound(WireMockServer server, string path)
    {
        server
            .Given(Request.Create()
                .WithPath(path)
                .UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.NotFound)
                .WithHeader("Content-Type", "application/json")
                .WithBody(JsonSerializer.Serialize(new { error = "Not found" })));
    }

    /// <summary>
    /// Stubs a rate limit response.
    /// </summary>
    public static void StubRateLimit(WireMockServer server, int retryAfterSeconds = 60)
    {
        server
            .Given(Request.Create()
                .WithPath("/v1/*"))
            .RespondWith(Response.Create()
                .WithStatusCode((HttpStatusCode)429)
                .WithHeader("Content-Type", "application/json")
                .WithHeader("Retry-After", retryAfterSeconds.ToString())
                .WithBody(JsonSerializer.Serialize(new { error = "Rate limit exceeded" })));
    }

    /// <summary>
    /// Stubs search results. SearchAsync returns List&lt;Memory&gt;.
    /// </summary>
    public static void StubSearch(WireMockServer server, List<Memory> memories)
    {
        // SearchAsync uses GET /v1/search with query params and returns paginated response
        server
            .Given(Request.Create()
                .WithPath("/v1/search")
                .UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithHeader("Content-Type", "application/json")
                .WithBody(JsonSerializer.Serialize(new { data = memories })));
    }

    /// <summary>
    /// Stubs similar search results. SimilarAsync returns SimilarityResult.
    /// </summary>
    public static void StubSimilar(WireMockServer server, string memoryId, SimilarityResult result)
    {
        server
            .Given(Request.Create()
                .WithPath($"/v1/search/similar/{memoryId}")
                .UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithHeader("Content-Type", "application/json")
                .WithBody(JsonSerializer.Serialize(result)));
    }

    /// <summary>
    /// Creates a mock memory for testing.
    /// </summary>
    public static Memory CreateMockMemory(string? id = null, string? content = null)
    {
        return new Memory
        {
            Id = id ?? Guid.NewGuid().ToString(),
            Content = content ?? "Test memory content",
            Type = MemoryType.Text,
            Tags = ["test"],
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Verifies that a specific request was made to the mock server.
    /// </summary>
    public static void VerifyRequestMade(WireMockServer server, string method, string path)
    {
        var requests = server.LogEntries
            .Where(e => e.RequestMessage.Method == method
                     && e.RequestMessage.Path == path)
            .ToList();

        if (requests.Count == 0)
        {
            throw new Exception($"Expected {method} request to {path} but none was made");
        }
    }
}

/// <summary>
/// Example test class demonstrating usage.
/// </summary>
public class ExampleTests : IDisposable
{
    private readonly WireMockServer _server;
    private readonly TrixClient _client;

    public ExampleTests()
    {
        _server = TestingMockPatterns.CreateMockServer();
        _client = TestingMockPatterns.CreateTestClient(_server);
    }

    public async Task TestMemoryCreation()
    {
        // Arrange
        var expectedMemory = TestingMockPatterns.CreateMockMemory();
        TestingMockPatterns.StubMemoryCreate(_server, expectedMemory);

        // Act
        var result = await _client.Memories.CreateAsync(new CreateMemoryRequest
        {
            Content = "Test content",
            Type = MemoryType.Text
        });

        // Assert
        if (result.Id != expectedMemory.Id)
            throw new Exception("Memory ID mismatch");

        TestingMockPatterns.VerifyRequestMade(_server, "POST", "/v1/memories");
    }

    public void Dispose()
    {
        _client.Dispose();
        _server.Stop();
        _server.Dispose();
    }
}

