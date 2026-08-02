// ============================================================================
// Tests for Error Handling
// ============================================================================

using FluentAssertions;
using Trix.Exceptions;
using Xunit;

namespace TrixExamples.Tests;

/// <summary>
/// Tests demonstrating proper error handling for various failure scenarios.
/// </summary>
public class ErrorHandlingTests : TrixTestBase
{
    [Fact]
    public async Task GetMemory_WhenNotFound_ThrowsTrixNotFoundException()
    {
        // Arrange
        var memoryId = "non_existent";
        StubNotFound($"/v1/memories/{memoryId}");

        // Act
        var act = () => Client.Memories.GetAsync(memoryId);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .Where(ex => ex.StatusCode == System.Net.HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Operation_WhenRateLimited_ThrowsTrixRateLimitException()
    {
        // Arrange
        StubRateLimit("/v1/memories", retryAfterSeconds: 30);

        // Act
        var act = () => Client.Memories.ListAsync(new Trix.Models.ListMemoriesRequest());

        // Assert
        await act.Should().ThrowAsync<RateLimitException>()
            .Where(ex => ex.RetryAfterSeconds != null);
    }

    [Fact]
    public async Task Operation_WhenServerError_ThrowsTrixException()
    {
        // Arrange
        StubServerError("/v1/memories");

        // Act
        var act = () => Client.Memories.ListAsync(new Trix.Models.ListMemoriesRequest());

        // Assert
        await act.Should().ThrowAsync<TrixException>()
            .Where(ex => (int?)ex.StatusCode >= 500);
    }

    [Fact]
    public async Task GetMemory_NotFound_ExceptionContainsDetails()
    {
        // Arrange
        var memoryId = "missing_memory";
        StubNotFound($"/v1/memories/{memoryId}");

        // Act
        NotFoundException? caughtException = null;
        try
        {
            await Client.Memories.GetAsync(memoryId);
        }
        catch (NotFoundException ex)
        {
            caughtException = ex;
        }

        // Assert
        caughtException.Should().NotBeNull();
        caughtException!.Message.Should().NotBeNullOrEmpty();
        caughtException.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task RateLimitException_ContainsRetryAfter()
    {
        // Arrange - SDK adds /v1/ prefix internally, so mock uses /v1/search.
        // The server advertises 120s, but the SDK clamps Retry-After to a 60s
        // ceiling (HttpPipeline.MaxRetryAfterSeconds) to bound client-side backoff.
        StubRateLimit("/v1/search", retryAfterSeconds: 120);

        // Act
        RateLimitException? caughtException = null;
        try
        {
            await Client.Search.SearchAsync("test", new Trix.Models.SearchRequest { Query = "test" });
        }
        catch (RateLimitException ex)
        {
            caughtException = ex;
        }

        // Assert - value is surfaced from the header, clamped to the 60s ceiling
        caughtException.Should().NotBeNull();
        caughtException!.RetryAfterSeconds.Should().NotBeNull();
        caughtException.RetryAfterSeconds!.Value.Should().Be(60);
    }

    [Fact]
    [Trait("Category", "Smoke")]
    public async Task ErrorHandling_SmokeTest()
    {
        // Arrange
        StubNotFound("/v1/memories/smoke_test_missing");

        // Act & Assert - Should handle error gracefully
        var act = async () =>
        {
            try
            {
                await Client.Memories.GetAsync("smoke_test_missing");
            }
            catch (NotFoundException)
            {
                // Expected - error handled
                return;
            }
            throw new Exception("Expected NotFoundException was not thrown");
        };

        await act.Should().NotThrowAsync();
    }
}

