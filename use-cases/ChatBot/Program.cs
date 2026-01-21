// ============================================================================
// Use Case: ChatBot with Memory
// ============================================================================
// Build a chatbot with persistent memory, persona management, user preferences,
// multi-turn context, and session consolidation.
//
// Run: dotnet run
// ============================================================================

using Trix;
using Trix.Models;

DotNetEnv.Env.Load();

Console.WriteLine("💬 ChatBot with Memory Demo\n");

using var client = TrixClient.FromEnvironment();

const string botId = "friendly-assistant";
const string userId = "user-alice-123";

// ============================================================================
// 1. Initialize Bot Persona (Core Memory)
// ============================================================================
Console.WriteLine("🎭 Setting up bot persona...\n");

// First create a session to associate core memory with
var session = await client.Agent.CreateSessionAsync(new CreateSessionRequest
{
    Name = $"chat-{userId}",
    Metadata = new Dictionary<string, object>
    {
        ["userId"] = userId,
        ["botId"] = botId,
        ["platform"] = "web",
        ["userAgent"] = "Mozilla/5.0"
    }
});

// UpdateCoreMemoryAsync takes (sessionId, List<CoreMemoryBlock>)
await client.Agent.UpdateCoreMemoryAsync(session.Id, new List<CoreMemoryBlock>
{
    new CoreMemoryBlock
    {
        Type = "persona",
        Content = "You are Aria, a friendly and helpful AI assistant. " +
                  "You have a warm personality, use casual language, and enjoy learning about users. " +
                  "You remember details from past conversations to provide personalized help."
    },
    new CoreMemoryBlock
    {
        Type = "instructions",
        Content = "Always greet returning users by name. Reference past conversations when relevant. " +
                  "Ask clarifying questions. Admit when you don't know something."
    },
    new CoreMemoryBlock
    {
        Type = "user_profile",
        Content = "New user. No preferences recorded yet."
    },
    new CoreMemoryBlock
    {
        Type = "conversation_style",
        Content = "Friendly, helpful, conversational. Use emojis occasionally."
    }
});

Console.WriteLine("  ✅ Persona: Aria - Friendly AI Assistant");
Console.WriteLine("  ✅ Core memory blocks initialized\n");

// ============================================================================
// 2. Start Chat Session
// ============================================================================
Console.WriteLine("🆕 Chat session started...\n");

Console.WriteLine($"  Session: {session.Id}\n");
Console.WriteLine(new string('─', 60));

// ============================================================================
// 3. Multi-Turn Conversation with Context Retrieval
// ============================================================================

async Task<string> Chat(string userMessage)
{
    // Store user message (Role doesn't exist - move to Metadata)
    await client.Agent.AddSessionMemoryAsync(session.Id, new AddSessionMemoryRequest
    {
        Content = userMessage,
        Metadata = new Dictionary<string, object> { ["role"] = "user" }
    });

    // Get context for generating response
    // GetContextAsync takes AgentContextRequest with: SessionId, Query, Limit, IncludeRelated
    // Returns: AgentContextResult with Memories and Relationships
    var context = await client.Agent.GetContextAsync(new AgentContextRequest
    {
        SessionId = session.Id,
        Query = userMessage,
        Limit = 5,
        IncludeRelated = true
    });

    // Simulate bot response based on context
    var response = GenerateBotResponse(userMessage, context);

    // Store bot response
    await client.Agent.AddSessionMemoryAsync(session.Id, new AddSessionMemoryRequest
    {
        Content = response,
        Metadata = new Dictionary<string, object> { ["role"] = "assistant" }
    });

    return response;
}

// Simulated conversation
var conversation = new[]
{
    "Hi there! I'm Alice.",
    "I love cooking Italian food, especially homemade pasta.",
    "Can you remember my favorite cuisine for next time?",
    "What's a good pasta recipe for beginners?",
    "Thanks! I'll try making carbonara this weekend."
};

foreach (var message in conversation)
{
    Console.WriteLine($"\n👤 Alice: {message}");
    var response = await Chat(message);
    Console.WriteLine($"🤖 Aria: {response}");
}

Console.WriteLine(new string('─', 60));

// ============================================================================
// 4. Store User Preferences as Long-Term Memory
// ============================================================================
Console.WriteLine("\n💾 Storing user preferences...\n");

var preferences = new[]
{
    "Alice loves cooking Italian food",
    "Alice enjoys making homemade pasta",
    "Alice is learning to cook - beginner level"
};

foreach (var pref in preferences)
{
    await client.Memories.CreateAsync(new CreateMemoryRequest
    {
        Content = pref,
        Type = MemoryType.Text,
        Tags = [userId, "preference", "cooking"],
        Metadata = new Dictionary<string, object>
        {
            ["userId"] = userId,
            ["type"] = "user_preference",
            ["source"] = session.Id
        }
    });
    Console.WriteLine($"  ✅ {pref}");
}

// ============================================================================
// 5. Update User Profile in Core Memory
// ============================================================================
Console.WriteLine("\n✏️ Updating user profile...\n");

// UpdateCoreMemoryAsync takes (sessionId, List<CoreMemoryBlock>)
await client.Agent.UpdateCoreMemoryAsync(session.Id, new List<CoreMemoryBlock>
{
    new CoreMemoryBlock
    {
        Type = "user_profile",
        Content = "Name: Alice. Interests: Cooking, Italian cuisine. " +
                  "Skill level: Beginner cook. Trying carbonara recipe."
    }
});

Console.WriteLine("  ✅ User profile updated with learned preferences");

// ============================================================================
// 6. End Session with Consolidation
// ============================================================================
Console.WriteLine("\n🏁 Ending session...\n");

// ConsolidateAsync takes (ConsolidateRequest?) - sessionId goes in the request
// Strategy options: Similarity, Temporal, Importance (not Summarize)
// No PreservePinned property exists
var consolidation = await client.Agent.ConsolidateAsync(new ConsolidateRequest
{
    SessionId = session.Id,
    Strategy = ConsolidationStrategy.Similarity
});

// ConsolidationResult has MemoriesConsolidated, not ProcessedCount
Console.WriteLine($"  Processed {consolidation.MemoriesConsolidated} session memories");

// EndSessionRequest has no Reason - move to Metadata
await client.Agent.EndSessionAsync(session.Id, new EndSessionRequest
{
    Consolidate = false,
    Metadata = new Dictionary<string, object> { ["reason"] = "Conversation completed" }
});

Console.WriteLine("  ✅ Session consolidated and ended");

// ============================================================================
// 7. Simulate New Session (Returning User)
// ============================================================================
Console.WriteLine("\n🔄 Simulating returning user...\n");

// CreateSessionRequest has no UserId - use Metadata
var newSession = await client.Agent.CreateSessionAsync(new CreateSessionRequest
{
    Name = $"returning-{userId}",
    Metadata = new Dictionary<string, object> { ["userId"] = userId }
});

var returningContext = await client.Agent.GetContextAsync(new AgentContextRequest
{
    SessionId = newSession.Id,
    Query = "What do I like?",
    Limit = 5,
    IncludeRelated = true
});

Console.WriteLine("  Retrieved for returning user:");
Console.WriteLine($"    • Relevant memories: {returningContext.Memories?.Count ?? 0}");
Console.WriteLine($"    • Related relationships: {returningContext.Relationships?.Count ?? 0}");

if (returningContext.Memories?.Count > 0)
{
    Console.WriteLine("\n  Remembered about Alice:");
    foreach (var mem in returningContext.Memories.Take(3))
    {
        Console.WriteLine($"    • {mem.Content}");
    }
}

await client.Agent.EndSessionAsync(newSession.Id, new EndSessionRequest
{
    Metadata = new Dictionary<string, object> { ["reason"] = "Demo end" }
});

Console.WriteLine("\n🎉 ChatBot demo complete!");
Console.WriteLine("   Key patterns: Persona/core memory, multi-turn context,");
Console.WriteLine("   user preferences, session consolidation, returning users");

// ============================================================================
// Helper: Generate simulated bot responses
// ============================================================================
static string GenerateBotResponse(string input, AgentContextResult context)
{
    if (input.Contains("Hi") || input.Contains("hello", StringComparison.OrdinalIgnoreCase))
        return "Hey there! 👋 I'm Aria, your friendly assistant. Nice to meet you! What's on your mind today?";

    if (input.Contains("Italian") || input.Contains("pasta"))
        return "Ooh, Italian food is amazing! 🍝 Homemade pasta is so rewarding. Do you have a favorite dish?";

    if (input.Contains("remember"))
        return "Absolutely! I've noted that you love Italian cuisine and cooking. I'll remember this for our future chats! 📝";

    if (input.Contains("recipe"))
        return "For beginners, I'd suggest starting with carbonara - it's creamy, delicious, and teaches great technique! Want some tips?";

    if (input.Contains("Thanks") || input.Contains("thank"))
        return "You're welcome! 😊 Good luck with the carbonara - let me know how it turns out! Have a great weekend!";

    return "That's interesting! Tell me more about that.";
}

