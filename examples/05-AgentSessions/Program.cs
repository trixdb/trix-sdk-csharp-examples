// ============================================================================
// Trix SDK - Agent Sessions
// ============================================================================
// This example demonstrates AI agent memory management including sessions,
// context retrieval, core memory blocks, and memory consolidation.
//
// Run: dotnet run
// ============================================================================

using Trix;
using Trix.Models;

DotNetEnv.Env.Load();

Console.WriteLine("🤖 Trix SDK - Agent Sessions\n");

using var client = TrixClient.FromEnvironment();

// ============================================================================
// 1. Create a New Agent Session
// ============================================================================
Console.WriteLine("🆕 Creating agent session...");

var session = await client.Agent.CreateSessionAsync(new CreateSessionRequest
{
    Name = "Restaurant Recommendation Session",
    Metadata = new Dictionary<string, object>
    {
        ["userId"] = "user-123",
        ["channel"] = "web",
        ["deviceType"] = "desktop",
        ["locale"] = "en-US"
    }
});

Console.WriteLine($"  ✅ Session created: {session.Id}");
Console.WriteLine($"  Name: {session.Name}");
Console.WriteLine($"  Started: {session.StartedAt:u}");

// ============================================================================
// 2. Add Session Memories (Conversation History)
// ============================================================================
Console.WriteLine("\n💬 Adding conversation memories...");

var exchanges = new[]
{
    ("user", "Hi, I'm looking for a good Italian restaurant nearby."),
    ("assistant", "I'd be happy to help! What's your location or neighborhood?"),
    ("user", "I'm in downtown San Francisco, near Union Square."),
    ("assistant", "Great! I recommend Cotogna on Pacific Ave - excellent pasta and wood-fired dishes.")
};

foreach (var (role, content) in exchanges)
{
    await client.Agent.AddSessionMemoryAsync(session.Id, new AddSessionMemoryRequest
    {
        Content = content,
        Metadata = new Dictionary<string, object>
        {
            ["role"] = role,
            ["timestamp"] = DateTime.UtcNow.ToString("o")
        }
    });
    Console.WriteLine($"  ✅ [{role}]: {Truncate(content, 40)}...");
}

// ============================================================================
// 3. Get Context for Next Response
// ============================================================================
Console.WriteLine("\n🧠 Retrieving context for response...");

// GetContextAsync takes AgentContextRequest with: SessionId, Query, Limit, IncludeRelated
// Returns: AgentContextResult with Memories and Relationships
var context = await client.Agent.GetContextAsync(new AgentContextRequest
{
    SessionId = session.Id,
    Query = "Italian restaurant recommendations San Francisco",
    Limit = 5,
    IncludeRelated = true
});

Console.WriteLine($"  Relevant memories: {context.Memories?.Count ?? 0}");
Console.WriteLine($"  Related relationships: {context.Relationships?.Count ?? 0}");

// ============================================================================
// 4. Manage Core Memory Blocks
// ============================================================================
Console.WriteLine("\n📦 Managing core memory...");

// Get current core memory
var coreMemory = await client.Agent.GetCoreMemoryAsync(session.Id);
Console.WriteLine($"  Current blocks: {coreMemory.Blocks?.Count ?? 0}");

// Update core memory with user preferences
await client.Agent.UpdateCoreMemoryAsync(session.Id, new List<CoreMemoryBlock>
{
    new CoreMemoryBlock { Type = "persona", Content = "A helpful restaurant recommendation assistant" },
    new CoreMemoryBlock { Type = "user_preferences", Content = "User prefers Italian cuisine. Located in San Francisco." },
    new CoreMemoryBlock { Type = "dietary_restrictions", Content = "None specified yet" },
    new CoreMemoryBlock { Type = "conversation_style", Content = "Friendly and concise" }
});
Console.WriteLine("  ✅ Core memory updated with user preferences");

// Verify update
var updatedCore = await client.Agent.GetCoreMemoryAsync(session.Id);
Console.WriteLine($"  Updated blocks: {updatedCore.Blocks?.Count ?? 0}");
foreach (var block in updatedCore.Blocks ?? new List<CoreMemoryBlock>())
{
    Console.WriteLine($"    • {block.Type}: {Truncate(block.Content, 40)}...");
}

// ============================================================================
// 5. Get Session Details
// ============================================================================
Console.WriteLine("\n📋 Getting session details...");

var sessionDetails = await client.Agent.GetSessionAsync(session.Id);
Console.WriteLine($"  Session ID: {sessionDetails.Session.Id}");
Console.WriteLine($"  Session Name: {sessionDetails.Session.Name}");
Console.WriteLine($"  Memory count: {sessionDetails.Session.MemoryCount}");
Console.WriteLine($"  Duration: {(DateTime.UtcNow - sessionDetails.Session.StartedAt).TotalSeconds:F0}s");

// ============================================================================
// 6. Consolidate Session Memories
// ============================================================================
Console.WriteLine("\n🔄 Consolidating session memories...");

var consolidation = await client.Agent.ConsolidateAsync(new ConsolidateRequest
{
    SessionId = session.Id,
    Strategy = ConsolidationStrategy.Similarity
});

Console.WriteLine($"  ✅ Consolidation complete");
Console.WriteLine($"  Memories consolidated: {consolidation.MemoriesConsolidated}");
Console.WriteLine($"  Clusters created: {consolidation.ClustersCreated}");

// ============================================================================
// 7. End Session
// ============================================================================
Console.WriteLine("\n🏁 Ending session...");

await client.Agent.EndSessionAsync(session.Id, new EndSessionRequest
{
    Consolidate = true,
    Metadata = new Dictionary<string, object>
    {
        ["reason"] = "User completed task"
    }
});
Console.WriteLine($"  ✅ Session ended");

Console.WriteLine("\n🎉 Agent Sessions Complete!");
Console.WriteLine("   You've learned: CreateSession, AddSessionMemory, GetContext,");
Console.WriteLine("   CoreMemory management, Consolidate, and EndSession");
Console.WriteLine("\n📚 Next: Try 06-KnowledgeGraph for graph traversal!");

static string Truncate(string? value, int maxLength)
{
    var s = value ?? "";
    return s[..Math.Min(maxLength, s.Length)];
}
