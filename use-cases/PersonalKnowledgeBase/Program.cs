// ============================================================================
// Use Case: Personal Knowledge Base
// ============================================================================
// Build a personal knowledge management system that stores notes, links
// relationships between concepts, and enables intelligent retrieval.
//
// Run: dotnet run
// ============================================================================

using Trix;
using Trix.Models;

DotNetEnv.Env.Load();

Console.WriteLine("📚 Personal Knowledge Base Demo\n");

using var client = TrixClient.FromEnvironment();

// Create a dedicated space for the knowledge base
var space = await client.Spaces.CreateAsync(new CreateSpaceRequest
{
    Name = "my-knowledge-base",
    Description = "Personal notes and learnings"
});

Console.WriteLine($"✅ Created knowledge space: {space.Id}\n");

// ============================================================================
// Add Knowledge Notes
// ============================================================================
Console.WriteLine("📝 Adding knowledge notes...\n");

var notes = new (string title, string content, string[] tags)[]
{
    ("Distributed Systems", "Distributed systems are networks of computers that coordinate to achieve a common goal. Key concepts include consistency, availability, and partition tolerance (CAP theorem).", new[] { "cs", "architecture" }),
    ("CAP Theorem", "The CAP theorem states that a distributed system can only provide two of three guarantees: Consistency, Availability, and Partition tolerance.", new[] { "cs", "theory" }),
    ("Event Sourcing", "Event sourcing stores state changes as a sequence of events. This enables temporal queries, audit logs, and rebuilding state from history.", new[] { "architecture", "patterns" }),
    ("CQRS Pattern", "Command Query Responsibility Segregation separates read and write operations. Often combined with event sourcing for scalable systems.", new[] { "architecture", "patterns" }),
    ("Domain-Driven Design", "DDD focuses on modeling software to match the business domain. Key concepts: bounded contexts, aggregates, entities, value objects.", new[] { "design", "patterns" })
};

var noteMemories = new Dictionary<string, Memory>();
foreach (var (title, content, tags) in notes)
{
    var memory = await client.Memories.CreateAsync(new CreateMemoryRequest
    {
        Content = $"# {title}\n\n{content}",
        Type = MemoryType.Markdown,
        SpaceId = space.Id,
        Tags = tags.ToList(),
        Metadata = new Dictionary<string, object> { ["title"] = title, ["type"] = "note" }
    });
    noteMemories[title] = memory;
    Console.WriteLine($"  ✅ {title}");
}

// ============================================================================
// Create Relationships Between Concepts
// ============================================================================
Console.WriteLine("\n🔗 Linking related concepts...\n");

var links = new[]
{
    ("CAP Theorem", "Distributed Systems", "is part of"),
    ("Event Sourcing", "CQRS Pattern", "pairs with"),
    ("Domain-Driven Design", "Event Sourcing", "enables")
};

foreach (var (source, target, note) in links)
{
    await client.Relationships.CreateAsync(new CreateRelationshipRequest
    {
        SourceId = noteMemories[source].Id,
        TargetId = noteMemories[target].Id,
        RelationshipType = RelationshipTypes.RelatedTo,
        Metadata = new Dictionary<string, object> { ["relationship"] = note }
    });
    Console.WriteLine($"  ✅ {source} -> {target} ({note})");
}

// ============================================================================
// Query the Knowledge Base
// ============================================================================
Console.WriteLine("\n🔍 Querying knowledge base...\n");

var query = "How do I design scalable systems?";
Console.WriteLine($"Query: \"{query}\"\n");

var results = await client.Search.SearchAsync(query, new SearchRequest
{
    Query = query,
    SpaceId = space.Id,
    Limit = 3
});

Console.WriteLine("Top relevant notes:");
foreach (var result in results)
{
    var title = result.Metadata?.GetValueOrDefault("title")?.ToString() ?? "Untitled";
    Console.WriteLine($"  • {title}");
}

// ============================================================================
// Explore Related Knowledge
// ============================================================================
Console.WriteLine("\n🕸️ Exploring related concepts...\n");

var startNote = noteMemories["Event Sourcing"];
// NeighborsAsync accepts: nodeId, direction, limit, depth, types
var related = await client.Graph.NeighborsAsync(
    startNote.Id,
    direction: TraversalDirection.Both,
    limit: 5,
    depth: 2
);

Console.WriteLine($"Concepts related to 'Event Sourcing':");
foreach (var neighbor in related.Neighbors)
{
    var nodeData = neighbor.Node.Data;
    var content = nodeData?.GetValueOrDefault("content")?.ToString() ?? neighbor.Node.Id;
    var title = nodeData?.GetValueOrDefault("title")?.ToString() ?? Truncate(content, 30);
    Console.WriteLine($"  • {title}");
}

// ============================================================================
// Tag-Based Browsing
// ============================================================================
Console.WriteLine("\n🏷️ Browse by tag: 'patterns'\n");

await foreach (var mem in client.Memories.ListAllAsync(new ListMemoriesRequest
{
    SpaceId = space.Id,
    Tags = new List<string> { "patterns" },
    Limit = 10
}))
{
    var title = mem.Metadata?.GetValueOrDefault("title")?.ToString() ?? "Untitled";
    Console.WriteLine($"  • {title}");
}

// ============================================================================
// Clean Up
// ============================================================================
Console.WriteLine("\n🗑️ Cleaning up...");
await client.Spaces.DeleteAsync(space.Id);
Console.WriteLine("  ✅ Knowledge base deleted");

Console.WriteLine("\n🎉 Personal Knowledge Base demo complete!");
Console.WriteLine("   Key patterns: Semantic search, relationship graphs,");
Console.WriteLine("   tag organization, and space isolation");

static string Truncate(string? value, int maxLength)
{
    var s = value ?? "";
    return s[..Math.Min(maxLength, s.Length)];
}
