// ============================================================================
// Trix SDK - Clustering
// ============================================================================
// This example demonstrates automatic memory clustering for organizing
// related content into groups.
//
// Run: dotnet run
// ============================================================================

using Trix;
using Trix.Models;

DotNetEnv.Env.Load();

Console.WriteLine("🗂️ Trix SDK - Clustering\n");

using var client = TrixClient.FromEnvironment();

// ============================================================================
// Setup: Create diverse memories
// ============================================================================
Console.WriteLine("📝 Creating test memories...");

var memoryContents = new[]
{
    // Tech cluster
    "Python is a high-level programming language known for its readability.",
    "JavaScript powers interactive web applications and Node.js servers.",
    "Rust provides memory safety without garbage collection.",
    // Science cluster
    "Photosynthesis converts sunlight into chemical energy in plants.",
    "DNA contains the genetic instructions for living organisms.",
    "Mitochondria are the powerhouses of the cell.",
    // Travel cluster
    "Paris is famous for the Eiffel Tower and world-class museums.",
    "Tokyo blends ancient temples with cutting-edge technology.",
    "New York City is known as the city that never sleeps."
};

var memoryIds = new List<string>();
foreach (var content in memoryContents)
{
    var mem = await client.Memories.CreateAsync(new CreateMemoryRequest
    {
        Content = content,
        Type = MemoryType.Text,
        Tags = ["cluster-demo"]
    });
    memoryIds.Add(mem.Id);
    Console.WriteLine($"  ✅ {Truncate(content, 50)}...");
}

// ============================================================================
// 1. Create a Cluster
// ============================================================================
Console.WriteLine("\n🆕 Creating a cluster...");

var cluster = await client.Clusters.CreateAsync(new CreateClusterRequest
{
    Name = "Programming Languages",
    Description = "Cluster for programming language related memories",
    Metadata = new Dictionary<string, object>
    {
        ["category"] = "technology",
        ["autoExpand"] = true
    }
});

Console.WriteLine($"  ✅ Cluster created: {cluster.Id}");
Console.WriteLine($"  Name: {cluster.Name}");

// ============================================================================
// 2. Add Memories to Cluster
// ============================================================================
Console.WriteLine("\n➕ Adding memories to cluster...");

// Add the programming-related memories (first 3)
for (var i = 0; i < 3; i++)
{
    await client.Clusters.AddMemoryAsync(cluster.Id, memoryIds[i]);
    Console.WriteLine($"  ✅ Added memory {i + 1}");
}

// ============================================================================
// 3. Get Cluster Details
// ============================================================================
Console.WriteLine("\n📋 Getting cluster details...");

var clusterDetails = await client.Clusters.GetAsync(cluster.Id);
Console.WriteLine($"  Cluster: {clusterDetails.Name}");
Console.WriteLine($"  Description: {clusterDetails.Description}");
Console.WriteLine($"  Memory count: {clusterDetails.MemoryIds?.Count ?? 0}");
Console.WriteLine($"  Created: {clusterDetails.CreatedAt:u}");

// ============================================================================
// 4. List All Clusters
// ============================================================================
Console.WriteLine("\n📄 Listing clusters...");

var allClusters = new List<Cluster>();
await foreach (var c in client.Clusters.ListAllAsync(new ListClustersRequest { Limit = 10 }))
{
    allClusters.Add(c);
    if (allClusters.Count >= 5) break;
}

Console.WriteLine($"  Found {allClusters.Count} clusters:");
foreach (var c in allClusters)
{
    Console.WriteLine($"    • {c.Name} ({c.MemoryIds?.Count ?? 0} memories)");
}

// ============================================================================
// 5. Expand Cluster
// ============================================================================
Console.WriteLine("\n🔍 Expanding cluster to find similar memories...");

var expanded = await client.Clusters.ExpandAsync(cluster.Id, limit: 5, threshold: 0.5);

Console.WriteLine($"  Found {expanded.NewMemories.Count} similar memories:");
foreach (var suggestion in expanded.NewMemories)
{
    Console.WriteLine($"    • Confidence: {suggestion.Confidence:F3} - {suggestion.MemoryId}");
}

// ============================================================================
// 6. Incremental Clustering
// ============================================================================
Console.WriteLine("\n🤖 Running incremental clustering...");

var incrementalResult = await client.Clusters.IncrementalClusteringAsync(new IncrementalClusterRequest
{
    Threshold = 0.6,
    MaxClusters = 5
});

Console.WriteLine($"  Created {incrementalResult.ClustersCreated} new clusters");
Console.WriteLine($"  Assigned {incrementalResult.MemoriesAssigned} memories");
if (incrementalResult.ClusterIds.Count > 0)
{
    Console.WriteLine($"  Affected cluster IDs: {string.Join(", ", incrementalResult.ClusterIds.Take(3))}");
}

// ============================================================================
// Clean Up
// ============================================================================
Console.WriteLine("\n🗑️ Cleaning up...");

await client.Clusters.DeleteAsync(cluster.Id);
foreach (var id in memoryIds)
{
    await client.Memories.DeleteAsync(id);
}
Console.WriteLine("  ✅ Cluster and memories deleted");

Console.WriteLine("\n🎉 Clustering Complete!");
Console.WriteLine("   You've learned: Create, Get, AddMemory, ListAll,");
Console.WriteLine("   Expand, and IncrementalClustering operations");
Console.WriteLine("\n📚 Next: Try 09-Webhooks for event notifications!");

static string Truncate(string? value, int maxLength)
{
    var s = value ?? "";
    return s[..Math.Min(maxLength, s.Length)];
}
