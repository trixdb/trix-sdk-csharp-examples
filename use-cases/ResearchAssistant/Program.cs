// ============================================================================
// Use Case: Research Assistant
// ============================================================================
// Build a research assistant that ingests papers, extracts facts and entities,
// builds a knowledge graph, and answers research questions.
//
// Run: dotnet run
// ============================================================================

using Trix;
using Trix.Models;

DotNetEnv.Env.Load();

Console.WriteLine("🔬 Research Assistant Demo\n");

using var client = TrixClient.FromEnvironment();

// ============================================================================
// Create Research Project Space
// ============================================================================
var project = await client.Spaces.CreateAsync(new CreateSpaceRequest
{
    Name = "climate-research-2024",
    Description = "Research on climate change impacts",
    Metadata = new Dictionary<string, object>
    {
        ["researcher"] = "Dr. Jane Smith",
        ["field"] = "Environmental Science"
    }
});

Console.WriteLine($"✅ Created research project: {project.Name}\n");

// ============================================================================
// Ingest Research Papers (Simulated)
// ============================================================================
Console.WriteLine("📄 Ingesting research papers...\n");

var papers = new[]
{
    ("Global Temperature Trends 2020-2024",
     "Analysis shows global average temperature increased by 0.5°C from 2020 to 2024. " +
     "The Arctic region experienced warming 3x faster than the global average. " +
     "Ocean heat content reached record levels in 2023.",
     new[] { "temperature", "arctic", "ocean" }),

    ("Impact of Deforestation on Carbon Cycles",
     "Tropical deforestation releases approximately 4.8 billion tons of CO2 annually. " +
     "The Amazon rainforest is approaching a tipping point where it may become a carbon source. " +
     "Reforestation efforts have offset only 10% of emissions.",
     new[] { "deforestation", "carbon", "amazon" }),

    ("Renewable Energy Transition Progress",
     "Solar capacity grew 25% year-over-year, reaching 1.5 TW globally. " +
     "Wind energy now provides 8% of global electricity. " +
     "Battery storage costs declined 15% enabling grid-scale deployment.",
     new[] { "solar", "wind", "battery" })
};

var paperMemories = new List<Memory>();
foreach (var (title, content, tags) in papers)
{
    var mem = await client.Memories.CreateAsync(new CreateMemoryRequest
    {
        Content = $"# {title}\n\n{content}",
        Type = MemoryType.Markdown,
        SpaceId = project.Id,
        Tags = ["paper", ..tags],
        Metadata = new Dictionary<string, object>
        {
            ["title"] = title,
            ["type"] = "research-paper"
        }
    });
    paperMemories.Add(mem);
    Console.WriteLine($"  ✅ {title}");
}

// ============================================================================
// Extract Facts from Papers
// ============================================================================
Console.WriteLine("\n📊 Extracting facts...\n");

var allFacts = new List<ExtractedFact>();
foreach (var paper in paperMemories)
{
    var extracted = await client.Facts.ExtractAsync(paper.Id);

    foreach (var fact in extracted.Facts.Take(3))
    {
        Console.WriteLine($"  • {fact.Subject} {fact.Predicate} {fact.Object}");
        allFacts.Add(fact);
    }
}

// ============================================================================
// Extract and Link Entities
// ============================================================================
Console.WriteLine("\n👥 Extracting entities...\n");

var entityNames = new HashSet<string>();
foreach (var paper in paperMemories)
{
    var extracted = await client.Entities.ExtractAsync(paper.Id);

    foreach (var entity in extracted.Entities)
    {
        if (entityNames.Add(entity.Name))
        {
            Console.WriteLine($"  • {entity.Name} ({entity.Type})");
        }
    }
}

// ============================================================================
// Build Knowledge Graph Relationships
// ============================================================================
Console.WriteLine("\n🕸️ Building knowledge graph...\n");

// Link papers that share common topics
for (var i = 0; i < paperMemories.Count; i++)
{
    for (var j = i + 1; j < paperMemories.Count; j++)
    {
        await client.Relationships.CreateAsync(new CreateRelationshipRequest
        {
            SourceId = paperMemories[i].Id,
            TargetId = paperMemories[j].Id,
            RelationshipType = RelationshipTypes.RelatedTo,
            Metadata = new Dictionary<string, object> { ["reason"] = "Topic overlap" }
        });
    }
}
Console.WriteLine($"  ✅ Created {paperMemories.Count * (paperMemories.Count - 1) / 2} paper relationships");

// ============================================================================
// Research Question Answering
// ============================================================================
Console.WriteLine("\n❓ Answering research questions...\n");

var questions = new[]
{
    "What is the current state of global warming?",
    "How does deforestation affect climate change?",
    "What progress has been made in renewable energy?"
};

foreach (var question in questions)
{
    Console.WriteLine($"Q: {question}");

    var results = await client.Search.SearchAsync(question, new SearchRequest
    {
        Query = question,
        SpaceId = project.Id,
        Limit = 2
    });

    Console.WriteLine("  Relevant sources:");
    foreach (var result in results)
    {
        var title = result.Metadata?.GetValueOrDefault("title")?.ToString() ?? "Unknown";
        Console.WriteLine($"    • {title}");
    }
    Console.WriteLine();
}

// ============================================================================
// Explore Related Research
// ============================================================================
Console.WriteLine("🔍 Exploring research connections...\n");

// GetContextRequest uses Query (required), Depth, SemanticLimit, SemanticThreshold,
// RelationshipTypes, MaxNodes
var graphContext = await client.Graph.GetContextAsync(new GetContextRequest
{
    Query = "climate change impacts and solutions",
    Depth = 2,
    SemanticLimit = 5,
    MaxNodes = 10
});

Console.WriteLine($"  Found {graphContext.Related.Count} connected research items");

// ============================================================================
// Clean Up
// ============================================================================
Console.WriteLine("\n🗑️ Cleaning up...");
await client.Spaces.DeleteAsync(project.Id);
Console.WriteLine("  ✅ Research project deleted");

Console.WriteLine("\n🎉 Research Assistant demo complete!");
Console.WriteLine("   Key patterns: Fact extraction, entity recognition,");
Console.WriteLine("   knowledge graphs, and semantic search");

