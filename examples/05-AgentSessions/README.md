# Agent Sessions

AI agent memory management with sessions, context retrieval, and memory consolidation.

## Concepts Covered

- **CreateSession** - Start a new agent session
- **AddSessionMemory** - Record conversation turns
- **GetContext** - Retrieve relevant context for responses
- **CoreMemory** - Persistent persona and user preferences
- **Consolidate** - Summarize session memories
- **EndSession** - Clean up and finalize session

## Core Memory Blocks

| Block | Purpose |
|-------|---------|
| `persona` | Agent's personality and behavior |
| `user_preferences` | Learned user preferences |
| `instructions` | System-level guidance |
| `conversation_style` | Tone and format preferences |

## Key Patterns

### Context Retrieval

```csharp
// AgentContextRequest has: SessionId, Query, Limit, IncludeRelated
var context = await client.Agent.GetContextAsync(new AgentContextRequest
{
    SessionId = sessionId,
    Query = "user's question",
    Limit = 5,
    IncludeRelated = true
});

// Returns AgentContextResult with Memories and Relationships
foreach (var memory in context.Memories)
{
    Console.WriteLine(memory.Content);
}
```

### Core Memory Update

```csharp
await client.Agent.UpdateCoreMemoryAsync(userId, new UpdateCoreMemoryRequest
{
    Blocks = new Dictionary<string, string>
    {
        ["user_preferences"] = "User prefers concise responses"
    }
});
```

## Run

```bash
dotnet run
```

