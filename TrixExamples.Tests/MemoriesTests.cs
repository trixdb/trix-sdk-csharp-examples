// ============================================================================
// Tests for Memory Operations
// ============================================================================

using FluentAssertions;
using Trix.Exceptions;
using Trix.Models;
using Xunit;

namespace TrixExamples.Tests;

/// <summary>
/// Tests demonstrating memory CRUD operations with mocked responses.
/// </summary>
public class MemoriesTests : TrixTestBase
{
    [Fact]
    public async Task CreateMemory_ReturnsCreatedMemory()
    {
        // Arrange
        var expectedMemory = CreateMemory(
            id: "mem_123",
            content: "Test content",
            tags: new[] { "test", "example" });

        StubMemoryCreate(expectedMemory);

        // Act
        var result = await Client.Memories.CreateAsync(new CreateMemoryRequest
        {
            Content = "Test content",
            Type = MemoryType.Text,
            Tags = new List<string> { "test", "example" }
        });

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be("mem_123");
        result.Content.Should().Be("Test content");
        result.Tags.Should().Contain("test");
    }

    [Fact]
    public async Task GetMemory_ReturnsMemory()
    {
        // Arrange
        var memoryId = "mem_456";
        var expectedMemory = CreateMemory(id: memoryId, content: "Retrieved content");

        StubMemoryGet(memoryId, expectedMemory);

        // Act
        var result = await Client.Memories.GetAsync(memoryId);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(memoryId);
        result.Content.Should().Be("Retrieved content");
    }

    [Fact]
    public async Task GetMemory_WhenNotFound_ThrowsNotFoundException()
    {
        // Arrange
        var memoryId = "non_existent_id";
        StubNotFound($"/v1/memories/{memoryId}");

        // Act & Assert
        var act = () => Client.Memories.GetAsync(memoryId);
        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task ListMemories_ReturnsPagedResults()
    {
        // Arrange
        var memories = new[]
        {
            CreateMemory(id: "mem_1", content: "First"),
            CreateMemory(id: "mem_2", content: "Second"),
            CreateMemory(id: "mem_3", content: "Third")
        };

        StubMemoryList(memories, hasMore: true, nextCursor: "cursor_abc");

        // Act
        var result = await Client.Memories.ListAsync(new ListMemoriesRequest { Limit = 3 });

        // Assert
        result.Should().NotBeNull();
        result.Data.Should().HaveCount(3);
        result.Pagination?.HasMore.Should().BeTrue();
    }

    [Fact]
    public async Task DeleteMemory_Succeeds()
    {
        // Arrange
        var memoryId = "mem_to_delete";
        StubMemoryDelete(memoryId);

        // Act
        var act = () => Client.Memories.DeleteAsync(memoryId);

        // Assert
        await act.Should().NotThrowAsync();
    }

    [Fact]
    [Trait("Category", "Smoke")]
    public async Task MemoryCreateAndDelete_RoundTrip()
    {
        // Arrange
        var memoryId = "mem_roundtrip";
        var memory = CreateMemory(id: memoryId, content: "Round trip test");

        StubMemoryCreate(memory);
        StubMemoryGet(memoryId, memory);
        StubMemoryDelete(memoryId);

        // Act - Create
        var created = await Client.Memories.CreateAsync(new CreateMemoryRequest
        {
            Content = "Round trip test",
            Type = MemoryType.Text
        });

        // Act - Get
        var retrieved = await Client.Memories.GetAsync(created.Id);

        // Act - Delete
        await Client.Memories.DeleteAsync(created.Id);

        // Assert
        created.Id.Should().Be(memoryId);
        retrieved.Content.Should().Be("Round trip test");
    }
}

