// ============================================================================
// Test Base Class for Trix SDK Tests
// ============================================================================

using System.Net;
using System.Text.Json;
using Trix;
using Trix.Models;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;

namespace TrixExamples.Tests;

/// <summary>
/// Base class for Trix SDK tests providing WireMock server setup and common utilities.
/// </summary>
public abstract class TrixTestBase : IDisposable
{
    protected WireMockServer Server { get; }
    protected TrixClient Client { get; }

    protected TrixTestBase()
    {
        Server = WireMockServer.Start();
        Client = new TrixClient(new TrixClientOptions
        {
            ApiKey = "test-api-key-12345",
            BaseUrl = Server.Url!,
            AllowInsecure = true,  // Allow HTTP for testing with WireMock
            MaxRetries = 0  // Disable retries for faster, deterministic tests
        });
    }

    #region Memory Stubs

    protected void StubMemoryCreate(Memory response)
    {
        Server
            .Given(Request.Create()
                .WithPath("/v1/memories")
                .UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.Created)
                .WithHeader("Content-Type", "application/json")
                .WithBody(Serialize(response)));
    }

    protected void StubMemoryGet(string memoryId, Memory response)
    {
        Server
            .Given(Request.Create()
                .WithPath($"/v1/memories/{memoryId}")
                .UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithHeader("Content-Type", "application/json")
                .WithBody(Serialize(response)));
    }

    protected void StubMemoryList(IEnumerable<Memory> memories, bool hasMore = false, string? nextCursor = null)
    {
        Server
            .Given(Request.Create()
                .WithPath("/v1/memories")
                .UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithHeader("Content-Type", "application/json")
                .WithBody(Serialize(new
                {
                    data = memories,
                    pagination = new { hasMore, total = memories.Count(), page = 1, limit = 100 }
                })));
    }

    protected void StubMemoryDelete(string memoryId)
    {
        Server
            .Given(Request.Create()
                .WithPath($"/v1/memories/{memoryId}")
                .UsingDelete())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.NoContent));
    }

    #endregion

    #region Search Stubs

    /// <summary>
    /// Stubs the SearchAsync endpoint. SearchAsync returns List&lt;Memory&gt;.
    /// </summary>
    protected void StubSearch(IEnumerable<Memory> memories)
    {
        // SearchAsync uses GET /v1/search with query params and returns paginated response
        Server
            .Given(Request.Create()
                .WithPath("/v1/search")
                .UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithHeader("Content-Type", "application/json")
                .WithBody(Serialize(new { data = memories })));
    }

    /// <summary>
    /// Stubs the SimilarAsync endpoint. SimilarAsync returns SimilarityResult.
    /// </summary>
    protected void StubSimilar(string memoryId, SimilarityResult result)
    {
        Server
            .Given(Request.Create()
                .WithPath($"/v1/search/similar/{memoryId}")
                .UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithHeader("Content-Type", "application/json")
                .WithBody(Serialize(result)));
    }

    #endregion

    #region Error Stubs

    protected void StubNotFound(string path)
    {
        Server
            .Given(Request.Create()
                .WithPath(path))
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.NotFound)
                .WithHeader("Content-Type", "application/json")
                .WithBody(Serialize(new { error = "Resource not found" })));
    }

    protected void StubRateLimit(string path, int retryAfterSeconds = 60)
    {
        Server
            .Given(Request.Create()
                .WithPath(path))
            .RespondWith(Response.Create()
                .WithStatusCode((HttpStatusCode)429)
                .WithHeader("Content-Type", "application/json")
                .WithHeader("Retry-After", retryAfterSeconds.ToString())
                .WithBody(Serialize(new { error = "Rate limit exceeded" })));
    }

    protected void StubServerError(string path)
    {
        Server
            .Given(Request.Create()
                .WithPath(path))
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.InternalServerError)
                .WithHeader("Content-Type", "application/json")
                .WithBody(Serialize(new { error = "Internal server error" })));
    }

    #endregion

    #region Factories

    protected static Memory CreateMemory(
        string? id = null,
        string? content = null,
        MemoryType type = MemoryType.Text,
        string[]? tags = null)
    {
        return new Memory
        {
            Id = id ?? Guid.NewGuid().ToString(),
            Content = content ?? "Test memory content",
            Type = type,
            Tags = tags?.ToList() ?? new List<string> { "test" },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    protected static SimilarMemory CreateSimilarMemory(
        string? id = null,
        string? content = null,
        double similarity = 0.95)
    {
        return new SimilarMemory
        {
            Memory = CreateMemory(id: id, content: content),
            Similarity = similarity
        };
    }

    protected static SimilarityResult CreateSimilarityResult(
        string memoryId,
        IEnumerable<SimilarMemory> results)
    {
        return new SimilarityResult
        {
            MemoryId = memoryId,
            Results = results.ToList()
        };
    }

    #endregion

    protected static string Serialize<T>(T obj) => JsonSerializer.Serialize(obj, new JsonSerializerOptions
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    });

    public void Dispose()
    {
        Client.Dispose();
        Server.Stop();
        Server.Dispose();
        GC.SuppressFinalize(this);
    }
}

