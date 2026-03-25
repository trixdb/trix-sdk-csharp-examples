// ============================================================================
// Trix SDK - Spaces & Multitenancy
// ============================================================================
// This example demonstrates how to use Spaces for data isolation between
// different tenants, projects, or contexts in your application.
//
// Run: dotnet run
// ============================================================================

using Trix;
using Trix.Models;

DotNetEnv.Env.Load();

Console.WriteLine("🏢 Trix SDK - Spaces & Multitenancy\n");

using var client = TrixClient.FromEnvironment();

// ============================================================================
// 1. Create Spaces for Different Tenants
// ============================================================================
Console.WriteLine("📦 Creating tenant spaces...");

var tenantA = await client.Spaces.CreateAsync(new CreateSpaceRequest
{
    Name = "tenant-a-workspace",
    Description = "Isolated workspace for Tenant A",
    Metadata = new Dictionary<string, object>
    {
        ["tenantId"] = "tenant-a",
        ["plan"] = "enterprise",
        ["createdBy"] = "admin"
    }
});
Console.WriteLine($"  ✅ Created: {tenantA.Name} ({tenantA.Id})");

var tenantB = await client.Spaces.CreateAsync(new CreateSpaceRequest
{
    Name = "tenant-b-workspace",
    Description = "Isolated workspace for Tenant B",
    Metadata = new Dictionary<string, object>
    {
        ["tenantId"] = "tenant-b",
        ["plan"] = "starter"
    }
});
Console.WriteLine($"  ✅ Created: {tenantB.Name} ({tenantB.Id})");

// ============================================================================
// 2. Create Memories in Different Spaces
// ============================================================================
Console.WriteLine("\n📝 Creating memories in tenant spaces...");

// Memories for Tenant A
var memA1 = await client.Memories.CreateAsync(new CreateMemoryRequest
{
    Content = "Tenant A's confidential business strategy document.",
    Type = MemoryType.Text,
    SpaceId = tenantA.Id,
    Tags = ["confidential", "strategy"]
});
Console.WriteLine($"  ✅ Tenant A memory: {memA1.Id}");

var memA2 = await client.Memories.CreateAsync(new CreateMemoryRequest
{
    Content = "Tenant A's quarterly financial report Q4 2024.",
    Type = MemoryType.Text,
    SpaceId = tenantA.Id,
    Tags = ["financial", "report"]
});
Console.WriteLine($"  ✅ Tenant A memory: {memA2.Id}");

// Memories for Tenant B
var memB1 = await client.Memories.CreateAsync(new CreateMemoryRequest
{
    Content = "Tenant B's product roadmap for 2025.",
    Type = MemoryType.Text,
    SpaceId = tenantB.Id,
    Tags = ["roadmap", "product"]
});
Console.WriteLine($"  ✅ Tenant B memory: {memB1.Id}");

// ============================================================================
// 3. Search Within Specific Spaces
// ============================================================================
Console.WriteLine("\n🔍 Searching within Tenant A's space...");

var searchA = await client.Search.SearchAsync(
    "business strategy",
    new SearchRequest { Query = "business strategy", SpaceId = tenantA.Id, Limit = 5 }
);
Console.WriteLine($"  Found {searchA.Count} results in Tenant A's space:");
foreach (var result in searchA)
{
    Console.WriteLine($"    • {Truncate(result.Content, 50)}...");
}

Console.WriteLine("\n🔍 Searching within Tenant B's space...");

var searchB = await client.Search.SearchAsync(
    "business strategy",
    new SearchRequest { Query = "business strategy", SpaceId = tenantB.Id, Limit = 5 }
);
Console.WriteLine($"  Found {searchB.Count} results in Tenant B's space");
Console.WriteLine("  (No results - data is isolated!)");

// ============================================================================
// 4. List and Get Spaces
// ============================================================================
Console.WriteLine("\n📋 Listing all spaces...");

var spaces = await client.Spaces.ListAsync(limit: 10);
Console.WriteLine($"  Total spaces: {spaces.Data.Count}");
foreach (var space in spaces.Data)
{
    Console.WriteLine($"    • {space.Name} ({space.Id})");
}

Console.WriteLine("\n📋 Getting space details...");
var spaceDetails = await client.Spaces.GetAsync(tenantA.Id);
Console.WriteLine($"  Name: {spaceDetails.Name}");
Console.WriteLine($"  Description: {spaceDetails.Description}");
Console.WriteLine($"  Created: {spaceDetails.CreatedAt:u}");

// ============================================================================
// 5. Update Space
// ============================================================================
Console.WriteLine("\n✏️ Updating Tenant A's space...");

var updatedSpace = await client.Spaces.UpdateAsync(tenantA.Id, new UpdateSpaceRequest
{
    Description = "Updated: Enterprise workspace for Tenant A",
    Metadata = new Dictionary<string, object>
    {
        ["tenantId"] = "tenant-a",
        ["plan"] = "enterprise",
        ["updatedAt"] = DateTime.UtcNow.ToString("o")
    }
});
Console.WriteLine($"  ✅ Updated description: {updatedSpace.Description}");

// ============================================================================
// Clean Up
// ============================================================================
Console.WriteLine("\n🗑️ Cleaning up...");

await client.Spaces.DeleteAsync(tenantA.Id);
await client.Spaces.DeleteAsync(tenantB.Id);
Console.WriteLine("  ✅ Spaces and their memories deleted");

Console.WriteLine("\n🎉 Spaces & Multitenancy Complete!");
Console.WriteLine("   You've learned: Create, List, Get, Update, Delete spaces,");
Console.WriteLine("   and how to isolate data between tenants");
Console.WriteLine("\n📚 Next: Try 05-AgentSessions for AI agent memory!");

static string Truncate(string? value, int maxLength)
{
    var s = value ?? "";
    return s[..Math.Min(maxLength, s.Length)];
}
