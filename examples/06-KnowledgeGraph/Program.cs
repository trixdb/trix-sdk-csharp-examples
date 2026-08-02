// ============================================================================
// Trix SDK - Knowledge Graph
// ============================================================================
// This example demonstrates graph operations including traversal, path finding,
// neighbor discovery, and context expansion.
//
// Run: dotnet run
// ============================================================================

using Trix;
using Trix.Models;

DotNetEnv.Env.Load();

Console.WriteLine("🕸️ Trix SDK - Knowledge Graph\n");

using var client = TrixClient.FromEnvironment();

// ============================================================================
// Setup: Build a knowledge graph
// ============================================================================
Console.WriteLine("📝 Building knowledge graph...");

var nodes = new Dictionary<string, Memory>();
var nodeData = new[]
{
    ("company", "Acme Corp is a technology company founded in 2010."),
    ("ceo", "Jane Smith is the CEO of Acme Corp since 2018."),
    ("cto", "John Doe is the CTO, leading the engineering team."),
    ("product", "AcmeAI is the flagship product for enterprise automation."),
    ("investor", "VentureX invested $50M in Series B funding."),
    ("partner", "CloudHost provides infrastructure services to Acme.")
};

foreach (var (key, content) in nodeData)
{
    var mem = await client.Memories.CreateAsync(new CreateMemoryRequest
    {
        Content = content,
        Type = MemoryType.Text,
        Tags = ["graph-demo", key]
    });
    nodes[key] = mem;
    Console.WriteLine($"  ✅ {key}: {mem.Id}");
}

// Create relationships
Console.WriteLine("\n🔗 Creating relationships...");
var relationships = new[]
{
    ("company", "ceo", RelationshipTypes.Contains),
    ("company", "cto", RelationshipTypes.Contains),
    ("company", "product", RelationshipTypes.Contains),
    ("ceo", "cto", RelationshipTypes.RelatedTo),
    ("investor", "company", RelationshipTypes.RelatedTo),
    ("partner", "company", RelationshipTypes.RelatedTo),
    ("cto", "product", RelationshipTypes.RelatedTo)
};

foreach (var (source, target, type) in relationships)
{
    // Source memory is the URL path segment (ADR-145), passed as the first argument.
    await client.Relationships.CreateAsync(nodes[source].Id, new CreateRelationshipRequest
    {
        TargetId = nodes[target].Id,
        RelationshipType = type
    });
    Console.WriteLine($"  ✅ {source} -> {target}");
}

// ============================================================================
// 1. Get Neighbors
// ============================================================================
Console.WriteLine("\n🏘️ Getting neighbors of 'company'...");

// NeighborsAsync accepts: nodeId, direction, limit, depth, types
var neighbors = await client.Graph.NeighborsAsync(
    nodes["company"].Id,
    direction: TraversalDirection.Both,
    limit: 10,
    depth: 1
);

Console.WriteLine($"  Found {neighbors.Neighbors.Count} neighbors:");
foreach (var neighbor in neighbors.Neighbors)
{
    var neighborData = neighbor.Node.Data;
    var content = neighborData?.GetValueOrDefault("content")?.ToString() ?? neighbor.Node.Id;
    Console.WriteLine($"    • {neighbor.Node.Id}: {Truncate(content, 40)}...");
}

// ============================================================================
// 2. Traverse the Graph
// ============================================================================
Console.WriteLine("\n🚶 Traversing graph from 'company'...");

// TraverseRequest uses: StartNodeIds (JSON: start_ids), MaxDepth (JSON: depth),
// Direction, Limit (JSON: max_nodes), MinWeight, IncludeContent
var traversal = await client.Graph.TraverseAsync(new TraverseRequest
{
    StartNodeIds = [nodes["company"].Id],
    MaxDepth = 2,
    Direction = TraversalDirection.Outgoing,
    IncludeContent = true
});

Console.WriteLine($"  Visited {traversal.Nodes.Count} nodes:");
foreach (var node in traversal.Nodes)
{
    var content = node.Data?.GetValueOrDefault("content")?.ToString() ?? node.Id;
    Console.WriteLine($"    [Depth {node.Depth}] {Truncate(content, 40)}...");
}

// ============================================================================
// 3. Find Shortest Path
// ============================================================================
Console.WriteLine("\n📍 Finding shortest path from 'investor' to 'product'...");

// ShortestPathAsync accepts direct parameters: sourceId, targetId, relationshipTypes, maxDepth
// SDK uses snake_case internally: source_id, target_id, max_depth
var path = await client.Graph.ShortestPathAsync(
    sourceId: nodes["investor"].Id,
    targetId: nodes["product"].Id,
    maxDepth: 5
);

Console.WriteLine($"  Path found: {path.Found}, Distance: {path.Distance}");
if (path.Path != null)
{
    Console.WriteLine("  Path:");
    for (var i = 0; i < path.Path.Count; i++)
    {
        var step = path.Path[i];
        var content = step.Node.Data?.GetValueOrDefault("content")?.ToString() ?? step.Node.Id;
        var arrow = i < path.Path.Count - 1 ? " ->" : "";
        Console.WriteLine($"    [{i + 1}] {Truncate(content, 35)}...{arrow}");
    }
}

// ============================================================================
// 4. Expand Context
// ============================================================================
Console.WriteLine("\n🔍 Expanding context around 'cto'...");

// ExpandAsync uses ExpandGraphRequest with: SeedMemoryIds, MaxHops, MinWeight,
// RelationshipTypes, Direction, IncludeContent, ApplyHybridScoring
var expanded = await client.Graph.ExpandAsync(new ExpandGraphRequest
{
    SeedMemoryIds = [nodes["cto"].Id],
    MaxHops = 2,
    IncludeContent = true
});

Console.WriteLine($"  Expanded to {expanded.ExpandedMemories.Count} related nodes:");
foreach (var memory in expanded.ExpandedMemories)
{
    Console.WriteLine($"    • {Truncate(memory.Content, 45)}...");
}

// ============================================================================
// 5. Get Graph Context for Query
// ============================================================================
Console.WriteLine("\n🧠 Getting graph context for query...");

// GetContextRequest uses Query (required), Depth, SemanticLimit, SemanticThreshold,
// RelationshipTypes, MaxNodes
var graphContext = await client.Graph.GetContextAsync(new GetContextRequest
{
    Query = "Who leads the engineering team at Acme?",
    Depth = 2,
    SemanticLimit = 5,
    MaxNodes = 10
});

Console.WriteLine($"  Central memory: {Truncate(graphContext.Central.Content, 50)}...");
Console.WriteLine($"  Related memories: {graphContext.Related.Count}");
foreach (var memory in graphContext.Related.Take(5))
{
    Console.WriteLine($"    • {Truncate(memory.Content, 45)}...");
}

// ============================================================================
// Clean Up
// ============================================================================
Console.WriteLine("\n🗑️ Cleaning up...");
foreach (var node in nodes.Values)
{
    await client.Memories.DeleteAsync(node.Id);
}
Console.WriteLine("  ✅ Graph nodes deleted");

Console.WriteLine("\n🎉 Knowledge Graph Complete!");
Console.WriteLine("   You've learned: Neighbors, Traverse, ShortestPath,");
Console.WriteLine("   Expand, and GetContext operations");
Console.WriteLine("\n📚 Next: Try 07-FactsAndEntities for structured data!");

static string Truncate(string? value, int maxLength)
{
    var s = value ?? "";
    return s[..Math.Min(maxLength, s.Length)];
}
