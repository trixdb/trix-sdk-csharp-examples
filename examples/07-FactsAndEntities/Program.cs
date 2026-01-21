// ============================================================================
// Trix SDK - Facts and Entities
// ============================================================================
// This example demonstrates structured knowledge management with facts,
// entities, extraction, verification, and resolution.
//
// Run: dotnet run
// ============================================================================

using Trix;
using Trix.Models;

DotNetEnv.Env.Load();

Console.WriteLine("📊 Trix SDK - Facts and Entities\n");

using var client = TrixClient.FromEnvironment();

// ============================================================================
// 1. Create Facts
// ============================================================================
Console.WriteLine("📝 Creating facts...");

var fact1 = await client.Facts.CreateAsync(new CreateFactRequest
{
    Subject = "Albert Einstein",
    Predicate = "was born in",
    Object = "Ulm, Germany",
    Confidence = 1.0,
    Source = new FactSource { Method = "Wikipedia" },
    Metadata = new Dictionary<string, object> { ["year"] = 1879 }
});
Console.WriteLine($"  ✅ Fact: {fact1.Subject} {fact1.Predicate} {fact1.Object}");

var fact2 = await client.Facts.CreateAsync(new CreateFactRequest
{
    Subject = "Albert Einstein",
    Predicate = "developed",
    Object = "Theory of Relativity",
    Confidence = 1.0,
    Source = new FactSource { Method = "Physics textbook" }
});
Console.WriteLine($"  ✅ Fact: {fact2.Subject} {fact2.Predicate} {fact2.Object}");

var fact3 = await client.Facts.CreateAsync(new CreateFactRequest
{
    Subject = "Theory of Relativity",
    Predicate = "was published in",
    Object = "1905",
    Confidence = 0.95
});
Console.WriteLine($"  ✅ Fact: {fact3.Subject} {fact3.Predicate} {fact3.Object}");

// ============================================================================
// 2. Query Facts
// ============================================================================
Console.WriteLine("\n🔍 Querying facts about Einstein...");

var queryResults = await client.Facts.QueryAsync("Albert Einstein", limit: 10);

Console.WriteLine($"  Found {queryResults.Count} facts:");
foreach (var fact in queryResults)
{
    Console.WriteLine($"    • {fact.Subject} {fact.Predicate} {fact.Object} (confidence: {fact.Confidence:F2})");
}

// ============================================================================
// 3. Extract Facts from Text
// ============================================================================
Console.WriteLine("\n🔬 Extracting facts from text...");

// First create a memory with the text content
var extractMemory = await client.Memories.CreateAsync(new CreateMemoryRequest
{
    Content = "Marie Curie was born in Warsaw, Poland in 1867. She discovered radium " +
              "and polonium. She won two Nobel Prizes in Physics and Chemistry."
});

// Then extract facts from the memory
var extractedFacts = await client.Facts.ExtractAsync(extractMemory.Id);

Console.WriteLine($"  Extracted {extractedFacts.Facts.Count} facts:");
foreach (var fact in extractedFacts.Facts)
{
    Console.WriteLine($"    • {fact.Subject} {fact.Predicate} {fact.Object}");
}

// ============================================================================
// 4. Verify a Fact
// ============================================================================
Console.WriteLine("\n✅ Verifying a fact...");

// Verify the Einstein birthplace fact we created earlier
var verification = await client.Facts.VerifyAsync(fact1.Id);

Console.WriteLine($"  Verifying: {fact1.Subject} {fact1.Predicate} {fact1.Object}");
Console.WriteLine($"  Verified: {verification.Verified}");
Console.WriteLine($"  Confidence: {verification.Confidence:F2}");
Console.WriteLine($"  Supporting memories: {verification.SupportingMemories?.Count ?? 0}");

// ============================================================================
// 5. Create Entities
// ============================================================================
Console.WriteLine("\n👤 Creating entities...");

var entity1 = await client.Entities.CreateAsync(new CreateEntityRequest
{
    Name = "Albert Einstein",
    Type = "person",
    Aliases = new List<string> { "Einstein", "A. Einstein" },
    Properties = new Dictionary<string, object>
    {
        ["birthYear"] = 1879,
        ["deathYear"] = 1955,
        ["nationality"] = "German-American",
        ["field"] = "Physics"
    }
});
Console.WriteLine($"  ✅ Entity: {entity1.Name} ({entity1.Type}) - {entity1.Id}");

var entity2 = await client.Entities.CreateAsync(new CreateEntityRequest
{
    Name = "Theory of Relativity",
    Type = "concept",
    Properties = new Dictionary<string, object>
    {
        ["field"] = "Physics",
        ["year"] = 1905
    }
});
Console.WriteLine($"  ✅ Entity: {entity2.Name} ({entity2.Type}) - {entity2.Id}");

// ============================================================================
// 6. Search Entities
// ============================================================================
Console.WriteLine("\n🔍 Searching entities...");

var entitySearch = await client.Entities.SearchAsync("Einstein physicist", limit: 5);

Console.WriteLine($"  Found {entitySearch.Count} entities:");
foreach (var entity in entitySearch)
{
    Console.WriteLine($"    • {entity.Name} ({entity.Type})");
}

// ============================================================================
// 7. Resolve Entity References
// ============================================================================
Console.WriteLine("\n🔗 Resolving entity reference...");

var resolved = await client.Entities.ResolveAsync("Einstein");

Console.WriteLine($"  Input: 'Einstein'");
Console.WriteLine($"  Resolved to: {resolved.Entity?.Name ?? "Unknown"}");
Console.WriteLine($"  Confidence: {resolved.Confidence:F2}");

// ============================================================================
// 8. Extract Entities from Text
// ============================================================================
Console.WriteLine("\n🔬 Extracting entities from text...");

// First create a memory with the text content
var entityExtractMemory = await client.Memories.CreateAsync(new CreateMemoryRequest
{
    Content = "Apple CEO Tim Cook announced new products in Cupertino, California."
});

// Then extract entities from the memory
var extractedEntities = await client.Entities.ExtractAsync(entityExtractMemory.Id);

Console.WriteLine($"  Extracted {extractedEntities.Entities.Count} entities:");
foreach (var entity in extractedEntities.Entities)
{
    Console.WriteLine($"    • {entity.Name} ({entity.Type})");
}

// ============================================================================
// Clean Up
// ============================================================================
Console.WriteLine("\n🗑️ Cleaning up...");

await client.Facts.DeleteAsync(fact1.Id);
await client.Facts.DeleteAsync(fact2.Id);
await client.Facts.DeleteAsync(fact3.Id);
await client.Entities.DeleteAsync(entity1.Id);
await client.Entities.DeleteAsync(entity2.Id);
await client.Memories.DeleteAsync(extractMemory.Id);
await client.Memories.DeleteAsync(entityExtractMemory.Id);
Console.WriteLine("  ✅ Facts, entities, and memories deleted");

Console.WriteLine("\n🎉 Facts and Entities Complete!");
Console.WriteLine("   You've learned: Create, Query, Extract, Verify facts");
Console.WriteLine("   and Create, Search, Resolve, Extract entities");
Console.WriteLine("\n📚 Next: Try 08-Clustering for automatic grouping!");

