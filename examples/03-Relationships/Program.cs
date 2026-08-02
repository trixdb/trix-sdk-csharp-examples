// ============================================================================
// Trix SDK - Relationships
// ============================================================================
// This example demonstrates how to create and manage relationships between
// memories, including directional connections and relationship strength.
//
// Run: dotnet run
// ============================================================================

using Trix;
using Trix.Models;

DotNetEnv.Env.Load();

Console.WriteLine("🔗 Trix SDK - Relationships\n");

using var client = TrixClient.FromEnvironment();

// ============================================================================
// Setup: Create a knowledge graph of related concepts
// ============================================================================
Console.WriteLine("📝 Creating concept memories...");

var concepts = new Dictionary<string, Memory>();

var conceptData = new[]
{
    ("ai", "Artificial Intelligence is the simulation of human intelligence."),
    ("ml", "Machine Learning is a subset of AI that learns from data."),
    ("dl", "Deep Learning uses multi-layered neural networks."),
    ("nn", "Neural Networks are computing systems inspired by the brain."),
    ("nlp", "Natural Language Processing enables computers to understand text.")
};

foreach (var (key, content) in conceptData)
{
    var mem = await client.Memories.CreateAsync(new CreateMemoryRequest
    {
        Content = content,
        Type = MemoryType.Text,
        Tags = ["concept", key]
    });
    concepts[key] = mem;
    Console.WriteLine($"  ✅ {key}: {mem.Id}");
}

// ============================================================================
// 1. Create Relationships
// ============================================================================
Console.WriteLine("\n🔗 Creating relationships...");

// AI -> ML (parent-child). The source memory is the URL path segment
// (ADR-145), so it's passed as the first argument, not in the request body.
var rel1 = await client.Relationships.CreateAsync(concepts["ai"].Id, new CreateRelationshipRequest
{
    TargetId = concepts["ml"].Id,
    RelationshipType = RelationshipTypes.Contains,
    Metadata = new Dictionary<string, object> { ["note"] = "ML is subset of AI" }
});
Console.WriteLine($"  ✅ AI -> ML: {rel1.Id}");

// ML -> DL
var rel2 = await client.Relationships.CreateAsync(concepts["ml"].Id, new CreateRelationshipRequest
{
    TargetId = concepts["dl"].Id,
    RelationshipType = RelationshipTypes.Contains
});
Console.WriteLine($"  ✅ ML -> DL: {rel2.Id}");

// DL -> NN (uses)
var rel3 = await client.Relationships.CreateAsync(concepts["dl"].Id, new CreateRelationshipRequest
{
    TargetId = concepts["nn"].Id,
    RelationshipType = RelationshipTypes.RelatedTo
});
Console.WriteLine($"  ✅ DL -> NN: {rel3.Id}");

// NLP -> ML (uses)
var rel4 = await client.Relationships.CreateAsync(concepts["nlp"].Id, new CreateRelationshipRequest
{
    TargetId = concepts["ml"].Id,
    RelationshipType = RelationshipTypes.RelatedTo
});
Console.WriteLine($"  ✅ NLP -> ML: {rel4.Id}");

// ============================================================================
// 2. Get Relationship Details
// ============================================================================
Console.WriteLine("\n📋 Getting relationship details...");

var relationship = await client.Relationships.GetAsync(rel1.Id);
Console.WriteLine($"  Relationship: {relationship.Id}");
Console.WriteLine($"  Source: {relationship.SourceId}");
Console.WriteLine($"  Target: {relationship.TargetId}");
Console.WriteLine($"  Type: {relationship.RelationshipType}");
Console.WriteLine($"  Weight: {relationship.Weight:F2}");

// ============================================================================
// 3. Get Incoming/Outgoing Relationships
// ============================================================================
Console.WriteLine("\n⬇️ Getting incoming relationships for ML...");

var incoming = await client.Relationships.GetIncomingAsync(concepts["ml"].Id);
Console.WriteLine($"  Found {incoming.Data.Count} incoming:");
foreach (var rel in incoming.Data)
{
    Console.WriteLine($"    • From: {rel.SourceId} (Type: {rel.RelationshipType})");
}

Console.WriteLine("\n⬆️ Getting outgoing relationships for ML...");

var outgoing = await client.Relationships.GetOutgoingAsync(concepts["ml"].Id);
Console.WriteLine($"  Found {outgoing.Data.Count} outgoing:");
foreach (var rel in outgoing.Data)
{
    Console.WriteLine($"    • To: {rel.TargetId} (Type: {rel.RelationshipType})");
}

// ============================================================================
// 4. Reinforce/Weaken Relationships
// ============================================================================
Console.WriteLine("\n💪 Reinforcing relationship strength...");

await client.Relationships.ReinforceAsync(rel1.Id);
var reinforced = await client.Relationships.GetAsync(rel1.Id);
Console.WriteLine($"  AI -> ML weight after reinforce: {reinforced.Weight:F2}");

Console.WriteLine("\n📉 Weakening relationship strength...");

await client.Relationships.WeakenAsync(rel1.Id);
var weakened = await client.Relationships.GetAsync(rel1.Id);
Console.WriteLine($"  AI -> ML weight after weaken: {weakened.Weight:F2}");

// ============================================================================
// Clean Up
// ============================================================================
Console.WriteLine("\n🗑️ Cleaning up...");

foreach (var mem in concepts.Values)
{
    await client.Memories.DeleteAsync(mem.Id);
}
Console.WriteLine("  ✅ All concepts and relationships deleted");

Console.WriteLine("\n🎉 Relationships Complete!");
Console.WriteLine("   You've learned: Create, Get, GetIncoming, GetOutgoing,");
Console.WriteLine("   Reinforce, and Weaken relationships");
Console.WriteLine("\n📚 Next: Try 04-SpacesMultitenancy for isolation!");

