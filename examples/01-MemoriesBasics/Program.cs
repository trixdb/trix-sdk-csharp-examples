// ============================================================================
// Trix SDK - Memories Basics
// ============================================================================
// This example demonstrates comprehensive memory operations including CRUD,
// bulk operations, pagination, pinning, and protection levels.
//
// Run: dotnet run
// ============================================================================

using Trix;
using Trix.Models;

DotNetEnv.Env.Load();

Console.WriteLine("📚 Trix SDK - Memories Basics\n");

using var client = TrixClient.FromEnvironment();

// ============================================================================
// 1. Create Multiple Memories
// ============================================================================
Console.WriteLine("📝 Creating memories...");

var memories = new List<Memory>();
var topics = new[] { "Machine Learning", "Neural Networks", "Deep Learning" };

foreach (var topic in topics)
{
    var memory = await client.Memories.CreateAsync(new CreateMemoryRequest
    {
        Content = $"{topic} is a fundamental concept in modern AI systems.",
        Type = MemoryType.Text,
        Tags = ["ai", "basics", topic.ToLowerInvariant().Replace(" ", "-")]
    });
    memories.Add(memory);
    Console.WriteLine($"  ✅ Created: {memory.Id} - {topic}");
}

// ============================================================================
// 2. Create Additional Memories
// ============================================================================
Console.WriteLine("\n📦 Creating additional memories...");

var additionalMemories = new List<Memory>();
var additionalContents = new[]
{
    ("Python is widely used for AI and data science applications.", new[] { "programming", "python" }),
    ("TensorFlow and PyTorch are popular deep learning frameworks.", new[] { "frameworks", "deep-learning" })
};

foreach (var (content, tags) in additionalContents)
{
    var memory = await client.Memories.CreateAsync(new CreateMemoryRequest
    {
        Content = content,
        Type = MemoryType.Text,
        Tags = tags.ToList()
    });
    additionalMemories.Add(memory);
    Console.WriteLine($"  ✅ Created: {memory.Id}");
}

// ============================================================================
// 3. List Memories with Pagination
// ============================================================================
Console.WriteLine("\n📄 Listing memories with pagination...");

var page1 = await client.Memories.ListAsync(new ListMemoriesRequest { Limit = 2 });
Console.WriteLine($"  Page 1: {page1.Data.Count} items, HasMore: {page1.Pagination?.HasMore}");

// Using IAsyncEnumerable for automatic pagination
Console.WriteLine("\n🔄 Iterating all memories with IAsyncEnumerable...");
var count = 0;
await foreach (var mem in client.Memories.ListAllAsync(new ListMemoriesRequest { Limit = 2 }))
{
    count++;
    Console.WriteLine($"  [{count}] {mem.Id}: {Truncate(mem.Content, 30)}...");
    if (count >= 5) break; // Limit for demo
}

// ============================================================================
// 4. Pin Important Memories
// ============================================================================
Console.WriteLine("\n📌 Pinning a memory...");

var pinnedMemory = memories[0];
await client.Memories.PinAsync(pinnedMemory.Id);
Console.WriteLine($"  ✅ Pinned: {pinnedMemory.Id}");

// Verify pinned status
var verified = await client.Memories.GetAsync(pinnedMemory.Id);
Console.WriteLine($"  IsPinned: {verified.IsPinned}");

// ============================================================================
// 5. Set Protection Level
// ============================================================================
Console.WriteLine("\n🛡️ Setting protection level...");

await client.Memories.SetProtectionLevelAsync(
    memories[1].Id,
    ProtectionLevel.Soft
);
Console.WriteLine($"  ✅ Set {memories[1].Id} to Soft protection");

// ============================================================================
// 6. Update Memory
// ============================================================================
Console.WriteLine("\n✏️ Updating memory...");

var updated = await client.Memories.UpdateAsync(memories[2].Id, new UpdateMemoryRequest
{
    Content = "Deep Learning is a subset of ML using multi-layered neural networks.",
    Tags = ["ai", "deep-learning", "neural-networks", "updated"]
});
Console.WriteLine($"  ✅ Updated: {updated.Id}");
Console.WriteLine($"  New tags: {string.Join(", ", updated.Tags ?? [])}");

// ============================================================================
// 7. Clean Up
// ============================================================================
Console.WriteLine("\n🗑️ Cleaning up...");

foreach (var mem in memories)
{
    await client.Memories.DeleteAsync(mem.Id);
}
foreach (var mem in additionalMemories)
{
    await client.Memories.DeleteAsync(mem.Id);
}
Console.WriteLine("  ✅ All test memories deleted");

// ============================================================================
// Summary
// ============================================================================
Console.WriteLine("\n🎉 Memories Basics Complete!");
Console.WriteLine("   You've learned: Create, List, ListAll,");
Console.WriteLine("   Get, Update, Delete, Pin, and SetProtectionLevel");
Console.WriteLine("\n📚 Next: Try 02-SearchAndRetrieval for search operations!");

static string Truncate(string? value, int maxLength)
{
    var s = value ?? "";
    return s[..Math.Min(maxLength, s.Length)];
}
