// ============================================================================
// Trix SDK - Search and Retrieval
// ============================================================================
// This example demonstrates the various search capabilities including
// semantic, hybrid, and full-text search, plus similarity and embeddings.
//
// Run: dotnet run
// ============================================================================

using Trix;
using Trix.Models;

DotNetEnv.Env.Load();

Console.WriteLine("🔍 Trix SDK - Search and Retrieval\n");

using var client = TrixClient.FromEnvironment();

// ============================================================================
// Setup: Create test memories
// ============================================================================
Console.WriteLine("📝 Creating test memories...");

var testMemories = new[]
{
    "The Eiffel Tower in Paris is 330 meters tall and was built in 1889.",
    "Machine learning algorithms can identify patterns in large datasets.",
    "The Great Wall of China stretches over 21,000 kilometers.",
    "Neural networks are inspired by biological brain structures.",
    "The Amazon rainforest produces about 20% of the world's oxygen.",
    "Deep learning models require significant computational resources."
};

var createdIds = new List<string>();
foreach (var content in testMemories)
{
    var mem = await client.Memories.CreateAsync(new CreateMemoryRequest
    {
        Content = content,
        Type = MemoryType.Text,
        Tags = ["search-demo"]
    });
    createdIds.Add(mem.Id);
}
Console.WriteLine($"  ✅ Created {createdIds.Count} test memories\n");

// ============================================================================
// 1. Semantic Search
// ============================================================================
Console.WriteLine("🧠 Semantic Search (meaning-based)...");

// SearchAsync takes: query (string) and optional SearchRequest
// SearchRequest has: Query, Limit, ClusterScale, SpaceId, Tags, Threshold
// Returns: List<Memory>
var semanticResults = await client.Search.SearchAsync(
    "artificial intelligence and computing",
    new SearchRequest
    {
        Query = "artificial intelligence and computing",
        Limit = 3
    }
);

Console.WriteLine($"  Query: 'artificial intelligence and computing'");
Console.WriteLine($"  Found {semanticResults.Count} results:");
foreach (var memory in semanticResults)
{
    Console.WriteLine($"    • {Truncate(memory.Content, 50)}...");
}

// ============================================================================
// 2. Search with Threshold
// ============================================================================
Console.WriteLine("\n📝 Search with Threshold...");

var thresholdResults = await client.Search.SearchAsync(
    "neural networks",
    new SearchRequest
    {
        Query = "neural networks",
        Limit = 3,
        Threshold = 0.5
    }
);

Console.WriteLine($"  Query: 'neural networks' (threshold: 0.5)");
Console.WriteLine($"  Found {thresholdResults.Count} results:");
foreach (var memory in thresholdResults)
{
    Console.WriteLine($"    • {Truncate(memory.Content, 50)}...");
}

// ============================================================================
// 3. Search with Tags Filter
// ============================================================================
Console.WriteLine("\n🏷️ Search with Tags Filter...");

var taggedResults = await client.Search.SearchAsync(
    "machine learning patterns",
    new SearchRequest
    {
        Query = "machine learning patterns",
        Limit = 3,
        Tags = ["search-demo"]
    }
);

Console.WriteLine($"  Query: 'machine learning patterns' (tags: search-demo)");
Console.WriteLine($"  Found {taggedResults.Count} results:");
foreach (var memory in taggedResults)
{
    Console.WriteLine($"    • {Truncate(memory.Content, 50)}...");
}

// ============================================================================
// 4. Find Similar Memories
// ============================================================================
Console.WriteLine("\n🔗 Finding similar memories...");

// SimilarAsync takes: memoryId and optional SimilarRequest
// Returns: SimilarityResult with .Results (List<SimilarMemory>)
// SimilarMemory has: .Memory and .Similarity
var similarResults = await client.Search.SimilarAsync(
    createdIds[1], // ML memory
    new SimilarRequest { Limit = 3 }
);

Console.WriteLine($"  Similar to: '{testMemories[1][..40]}...'");
Console.WriteLine($"  Found {similarResults.Results.Count} similar:");
foreach (var result in similarResults.Results)
{
    var content = result.Memory.Content;
    Console.WriteLine($"    • Similarity: {result.Similarity:F3} - {Truncate(content, 50)}...");
}

// ============================================================================
// 5. Generate Embeddings
// ============================================================================
Console.WriteLine("\n🧬 Generating embeddings...");

// EmbedAsync takes: memoryIds (IEnumerable<string>)
// Returns: EmbedResult with .Embeddings (List<MemoryEmbedding>)
// MemoryEmbedding has: .MemoryId and .Embedding (double[])
var embedResult = await client.Search.EmbedAsync([createdIds[0]]);
var firstEmbedding = embedResult.Embeddings.FirstOrDefault();

if (firstEmbedding != null)
{
    Console.WriteLine($"  Memory ID: {firstEmbedding.MemoryId}");
    Console.WriteLine($"  Embedding dimensions: {firstEmbedding.Embedding.Length}");
    Console.WriteLine($"  First 5 values: [{string.Join(", ", firstEmbedding.Embedding.Take(5).Select(v => v.ToString("F4")))}...]");
}

// ============================================================================
// Clean Up
// ============================================================================
Console.WriteLine("\n🗑️ Cleaning up...");
foreach (var id in createdIds)
{
    await client.Memories.DeleteAsync(id);
}
Console.WriteLine("  ✅ Test memories deleted");

Console.WriteLine("\n🎉 Search and Retrieval Complete!");
Console.WriteLine("   You've learned: Semantic search, threshold filtering,");
Console.WriteLine("   tag filtering, similar memories, and embeddings");
Console.WriteLine("\n📚 Next: Try 03-Relationships for memory connections!");

static string Truncate(string? value, int maxLength)
{
    var s = value ?? "";
    return s[..Math.Min(maxLength, s.Length)];
}
