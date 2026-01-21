// ============================================================================
// Tests for Search Operations
// ============================================================================

using FluentAssertions;
using Trix.Models;
using Xunit;

namespace TrixExamples.Tests;

/// <summary>
/// Tests demonstrating search functionality with mocked responses.
/// </summary>
public class SearchTests : TrixTestBase
{
    [Fact]
    public async Task Search_ReturnsMatchingResults()
    {
        // Arrange - SearchAsync returns List<Memory>
        var memories = new[]
        {
            CreateMemory(id: "mem_1", content: "Machine learning basics"),
            CreateMemory(id: "mem_2", content: "Deep learning intro"),
            CreateMemory(id: "mem_3", content: "AI fundamentals")
        };

        StubSearch(memories);

        // Act - SearchAsync takes query and optional SearchRequest
        var searchResults = await Client.Search.SearchAsync(
            "artificial intelligence",
            new SearchRequest { Query = "artificial intelligence", Limit = 3 }
        );

        // Assert
        searchResults.Should().NotBeNull();
        searchResults.Should().HaveCount(3);
    }

    [Fact]
    public async Task Search_WithThreshold_ReturnsResults()
    {
        // Arrange
        var memories = new[]
        {
            CreateMemory(content: "Related concept")
        };

        StubSearch(memories);

        // Act - SearchRequest has Query, Limit, Threshold, SpaceId, Tags, ClusterScale
        var searchResults = await Client.Search.SearchAsync(
            "similar topic",
            new SearchRequest
            {
                Query = "similar topic",
                Limit = 5,
                Threshold = 0.5
            }
        );

        // Assert
        searchResults.Should().NotBeEmpty();
    }

    [Fact]
    public async Task Search_WithEmptyQuery_ThrowsArgumentException()
    {
        // Act & Assert - SDK validates that query cannot be empty
        var act = async () => await Client.Search.SearchAsync(
            "",
            new SearchRequest { Query = "", Limit = 10 }
        );

        await act.Should().ThrowAsync<ArgumentException>()
            .WithParameterName("query");
    }

    [Fact]
    public async Task Search_WithTags_ReturnsFilteredResults()
    {
        // Arrange
        var memories = new[]
        {
            CreateMemory(id: "tagged_1", tags: ["test"]),
            CreateMemory(id: "tagged_2", tags: ["test"]),
            CreateMemory(id: "tagged_3", tags: ["test"])
        };

        StubSearch(memories);

        // Act
        var searchResults = await Client.Search.SearchAsync(
            "test query",
            new SearchRequest
            {
                Query = "test query",
                Limit = 10,
                Tags = new List<string> { "test" }
            }
        );

        // Assert
        var resultsList = searchResults.ToList();
        resultsList.Should().HaveCount(3);
    }

    [Fact]
    [Trait("Category", "Smoke")]
    public async Task Search_SmokeTest()
    {
        // Arrange
        var memories = new[]
        {
            CreateMemory(content: "Smoke test result")
        };

        StubSearch(memories);

        // Act
        var searchResults = await Client.Search.SearchAsync(
            "smoke test",
            new SearchRequest { Query = "smoke test", Limit = 1 }
        );

        // Assert
        searchResults.Should().NotBeEmpty();
        searchResults.First().Content.Should().Contain("Smoke test");
    }
}

