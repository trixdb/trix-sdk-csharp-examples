// ============================================================================
// Use Case: AI Agent Memory
// ============================================================================
// Implement long-term memory for an AI agent with session management,
// context retrieval, and memory consolidation.
//
// Run: dotnet run
// ============================================================================

using Trix;
using Trix.Models;

DotNetEnv.Env.Load();

Console.WriteLine("🤖 AI Agent Memory Demo\n");

using var client = TrixClient.FromEnvironment();

const string userId = "agent-user-001";
const string agentId = "support-agent";

// ============================================================================
// Start a New Session
// ============================================================================
Console.WriteLine("💬 Starting support session...\n");

var session = await client.Agent.CreateSessionAsync(new CreateSessionRequest
{
    Name = $"Support session for {userId}",
    Metadata = new Dictionary<string, object>
    {
        ["userId"] = userId,
        ["agentId"] = agentId,
        ["channel"] = "web-chat",
        ["ticketId"] = "SUPPORT-12345"
    }
});

Console.WriteLine($"  Session ID: {session.Id}");

// ============================================================================
// Initialize Agent Core Memory
// ============================================================================
Console.WriteLine("\n🧠 Initializing agent core memory...\n");

await client.Agent.UpdateCoreMemoryAsync(session.Id, new List<CoreMemoryBlock>
{
    new CoreMemoryBlock
    {
        Type = "persona",
        Content = "You are a helpful customer support agent for TechCorp. " +
                  "You are friendly, professional, and knowledgeable about our products."
    },
    new CoreMemoryBlock
    {
        Type = "company_info",
        Content = "TechCorp sells software products including CloudSync Pro ($99/mo), " +
                  "DataVault Enterprise ($299/mo), and API Gateway ($49/mo)."
    },
    new CoreMemoryBlock
    {
        Type = "policies",
        Content = "Refunds within 30 days. Premium support for Enterprise tier. " +
                  "Free trial: 14 days for all products."
    },
    new CoreMemoryBlock
    {
        Type = "user_context",
        Content = "New user, no previous interaction history."
    }
});

Console.WriteLine("  ✅ Core memory initialized with persona and company knowledge");

// ============================================================================
// Simulate Conversation
// ============================================================================
Console.WriteLine("\n📝 Recording conversation...\n");

var conversation = new[]
{
    ("user", "Hi, I'm interested in your CloudSync Pro product. What features does it include?"),
    ("assistant", "CloudSync Pro includes unlimited cloud storage sync, real-time collaboration, version history, and priority support. It's $99/month with a 14-day free trial."),
    ("user", "Can I integrate it with my existing Dropbox?"),
    ("assistant", "Yes! CloudSync Pro supports integration with Dropbox, Google Drive, OneDrive, and Box. You can sync across all platforms seamlessly."),
    ("user", "What about enterprise features? We have a team of 50 people."),
    ("assistant", "For teams of 50+, I'd recommend DataVault Enterprise at $299/month. It includes admin controls, SSO, audit logs, and dedicated support.")
};

foreach (var (role, content) in conversation)
{
    await client.Agent.AddSessionMemoryAsync(session.Id, new AddSessionMemoryRequest
    {
        Content = content,
        Metadata = new Dictionary<string, object> { ["role"] = role }
    });
    Console.WriteLine($"  [{role}]: {Truncate(content, 60)}...");
}

// ============================================================================
// Store Important Facts as Long-Term Memory
// ============================================================================
Console.WriteLine("\n💾 Storing key insights as long-term memory...\n");

var insights = new[]
{
    ("User is evaluating CloudSync Pro for team use", new[] { "intent", "evaluation" }),
    ("User has team of 50 people - enterprise prospect", new[] { "qualification", "enterprise" }),
    ("User currently uses Dropbox - integration important", new[] { "integration", "migration" })
};

foreach (var (insight, tags) in insights)
{
    await client.Memories.CreateAsync(new CreateMemoryRequest
    {
        Content = insight,
        Type = MemoryType.Text,
        Tags = [userId, agentId, .. tags],
        Metadata = new Dictionary<string, object>
        {
            ["userId"] = userId,
            ["sessionId"] = session.Id,
            ["type"] = "insight"
        }
    });
    Console.WriteLine($"  ✅ {insight}");
}

// ============================================================================
// Get Context for Next Response
// ============================================================================
Console.WriteLine("\n🔍 Retrieving context for next response...\n");

// GetContextAsync takes AgentContextRequest with: SessionId, Query, Limit, IncludeRelated
// Returns: AgentContextResult with Memories and Relationships
var context = await client.Agent.GetContextAsync(new AgentContextRequest
{
    SessionId = session.Id,
    Query = "team pricing enterprise features",
    Limit = 5,
    IncludeRelated = true
});

Console.WriteLine("  Context retrieved:");
Console.WriteLine($"    • Relevant memories: {context.Memories?.Count ?? 0}");
Console.WriteLine($"    • Related relationships: {context.Relationships?.Count ?? 0}");

// ============================================================================
// Update User Context in Core Memory
// ============================================================================
Console.WriteLine("\n✏️ Updating user context...\n");

await client.Agent.UpdateCoreMemoryAsync(session.Id, new List<CoreMemoryBlock>
{
    new CoreMemoryBlock
    {
        Type = "user_context",
        Content = "Enterprise prospect with 50-person team. Currently uses Dropbox. " +
                  "Interested in CloudSync Pro but may need DataVault Enterprise. " +
                  "Key concern: integration with existing tools."
    }
});

Console.WriteLine("  ✅ User context updated based on conversation insights");

// ============================================================================
// End Session with Consolidation
// ============================================================================
Console.WriteLine("\n🏁 Ending session with memory consolidation...\n");

var consolidation = await client.Agent.ConsolidateAsync(new ConsolidateRequest
{
    SessionId = session.Id,
    Strategy = ConsolidationStrategy.Similarity
});

Console.WriteLine($"  Consolidation: {consolidation.MemoriesConsolidated} memories consolidated");

await client.Agent.EndSessionAsync(session.Id, new EndSessionRequest
{
    Consolidate = false, // Already consolidated
    Metadata = new Dictionary<string, object> { ["reason"] = "Session completed" }
});

Console.WriteLine("  ✅ Session ended");

// ============================================================================
// Verify Long-Term Memory for Future Sessions
// ============================================================================
Console.WriteLine("\n🔮 Verifying stored memories for future...\n");

// SearchAsync takes: query (string) and optional SearchRequest
// SearchRequest has: Query, Limit, ClusterScale, SpaceId, Tags, Threshold
var storedMemories = await client.Search.SearchAsync(
    $"user:{userId}",
    new SearchRequest { Query = $"user:{userId}", Limit = 5 }
);

Console.WriteLine($"  Found {storedMemories.Count} memories for user:");
foreach (var mem in storedMemories)
{
    Console.WriteLine($"    • {Truncate(mem.Content, 50)}...");
}

Console.WriteLine("\n🎉 AI Agent Memory demo complete!");
Console.WriteLine("   Key patterns: Core memory, session management,");
Console.WriteLine("   context retrieval, and memory consolidation");

static string Truncate(string? value, int maxLength)
{
    var s = value ?? "";
    return s[..Math.Min(maxLength, s.Length)];
}
