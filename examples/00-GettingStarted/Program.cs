// ============================================================================
// Trix SDK - Getting Started
// ============================================================================
// This example demonstrates the basics of connecting to Trix and performing
// your first operations with the SDK.
//
// Prerequisites:
//   - .NET 8.0 or later
//   - A Trix API key (set TRIX_API_KEY environment variable)
//
// Run: dotnet run
// ============================================================================

using Trix;
using Trix.Models;

// Load environment variables from .env file if present
DotNetEnv.Env.Load();

Console.WriteLine("🚀 Trix SDK - Getting Started\n");

// ============================================================================
// 1. Initialize the Client
// ============================================================================
// The TrixClient is the main entry point for all SDK operations.
// It manages authentication, connection pooling, and resource cleanup.

// Option A: From environment variable (recommended for production)
using var client = TrixClient.FromEnvironment();

// Option B: With explicit API key
// using var client = new TrixClient("your_api_key_here");

// Option C: With custom configuration
// using var client = new TrixClient(new TrixClientOptions
// {
//     ApiKey = "your_api_key",
//     BaseUrl = "https://api.trix.io",  // Custom endpoint
//     Timeout = TimeSpan.FromSeconds(60),
//     RetryPolicy = new RetryPolicy { MaxRetries = 3 }
// });

Console.WriteLine($"✅ Connected to Trix (SDK v{TrixClient.Version})\n");

// ============================================================================
// 2. Create Your First Memory
// ============================================================================
// Memories are the fundamental unit of data in Trix. They can contain
// text, markdown, URLs, audio, or images.

Console.WriteLine("📝 Creating your first memory...");

var memory = await client.Memories.CreateAsync(new CreateMemoryRequest
{
    Content = "Trix is a powerful memory management platform that helps " +
              "AI applications store, search, and retrieve contextual information.",
    Type = MemoryType.Text,
    Tags = ["getting-started", "first-memory"],
    Metadata = new Dictionary<string, object>
    {
        ["source"] = "example",
        ["version"] = 1
    }
});

Console.WriteLine($"✅ Memory created: {memory.Id}");
Console.WriteLine($"   Content: {Truncate(memory.Content, 50)}...");
Console.WriteLine($"   Created: {memory.CreatedAt:u}\n");

// ============================================================================
// 3. Retrieve the Memory
// ============================================================================
// You can fetch any memory by its ID.

Console.WriteLine("📖 Retrieving memory...");

var retrieved = await client.Memories.GetAsync(memory.Id);
Console.WriteLine($"✅ Retrieved: {retrieved.Id}");
Console.WriteLine($"   Tags: {string.Join(", ", retrieved.Tags ?? [])}\n");

// ============================================================================
// 4. Search for Memories
// ============================================================================
// Trix provides powerful semantic search capabilities.

Console.WriteLine("🔍 Searching for memories...");

var searchResults = await client.Search.SearchAsync(
    "memory management for AI",
    new SearchRequest { Query = "memory management for AI", Limit = 5 }
);

Console.WriteLine($"✅ Found {searchResults.Count} matching memories:");
foreach (var result in searchResults)
{
    Console.WriteLine($"   - {result.Id}: {Truncate(result.Content, 40)}...");
}
Console.WriteLine();

// ============================================================================
// 5. Update the Memory
// ============================================================================
// Memories can be updated with new content or metadata.

Console.WriteLine("✏️ Updating memory...");

var updated = await client.Memories.UpdateAsync(memory.Id, new UpdateMemoryRequest
{
    Tags = ["getting-started", "first-memory", "updated"],
    Metadata = new Dictionary<string, object>
    {
        ["source"] = "example",
        ["version"] = 2,
        ["updatedBy"] = "getting-started-example"
    }
});

Console.WriteLine($"✅ Memory updated");
Console.WriteLine($"   Tags: {string.Join(", ", updated.Tags ?? [])}\n");

// ============================================================================
// 6. Clean Up
// ============================================================================
// Delete the memory when done.

Console.WriteLine("🗑️ Cleaning up...");
await client.Memories.DeleteAsync(memory.Id);
Console.WriteLine($"✅ Memory {memory.Id} deleted\n");

// ============================================================================
// Summary
// ============================================================================
Console.WriteLine("🎉 Getting Started Complete!");
Console.WriteLine("   You've learned how to:");
Console.WriteLine("   ✓ Initialize the TrixClient");
Console.WriteLine("   ✓ Create memories with content, tags, and metadata");
Console.WriteLine("   ✓ Retrieve memories by ID");
Console.WriteLine("   ✓ Search for memories semantically");
Console.WriteLine("   ✓ Update and delete memories\n");
Console.WriteLine("📚 Next: Try the MemoriesBasics example for more operations!");

static string Truncate(string? value, int maxLength)
{
    var s = value ?? "";
    return s[..Math.Min(maxLength, s.Length)];
}
