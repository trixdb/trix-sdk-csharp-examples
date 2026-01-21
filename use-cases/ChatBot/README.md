# ChatBot with Memory

Build a conversational AI with persistent memory, persona management, and user preferences.

## Features Demonstrated

- **Persona Management** - Core memory blocks for bot personality
- **Session Memory** - Multi-turn conversation tracking
- **User Preferences** - Learning and remembering user details
- **Context Retrieval** - Getting relevant context for responses
- **Memory Consolidation** - Summarizing sessions for long-term storage
- **Returning Users** - Recognizing and remembering returning users

## Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                      ChatBot                                │
├─────────────────────────────────────────────────────────────┤
│  Core Memory                                                │
│  ├── persona: Bot personality and behavior                  │
│  ├── instructions: System guidelines                        │
│  ├── user_profile: Learned user info                        │
│  └── conversation_style: Tone preferences                   │
├─────────────────────────────────────────────────────────────┤
│  Session Memory                                             │
│  └── Current conversation turns                             │
├─────────────────────────────────────────────────────────────┤
│  Long-Term Memory                                           │
│  └── User preferences, facts, past interactions             │
└─────────────────────────────────────────────────────────────┘
```

## Key Patterns

### Multi-Turn Context

```csharp
// AgentContextRequest has: SessionId, Query, Limit, IncludeRelated
var context = await client.Agent.GetContextAsync(new AgentContextRequest
{
    SessionId = sessionId,
    Query = userMessage,
    Limit = 5,
    IncludeRelated = true   // Include related memories and relationships
});

// Access retrieved context
foreach (var memory in context.Memories)
{
    // Use memory.Content for LLM context
}
```

### Storing User Preferences

```csharp
await client.Memories.CreateAsync(new CreateMemoryRequest
{
    Content = "User prefers Italian cuisine",
    Tags = [userId, "preference", "food"],
    Metadata = new Dictionary<string, object>
    {
        ["userId"] = userId,
        ["type"] = "user_preference"
    }
});
```

### Session Consolidation

```csharp
var consolidation = await client.Agent.ConsolidateAsync(sessionId, new ConsolidateRequest
{
    Strategy = ConsolidationStrategy.Summarize,
    PreservePinned = true
});
```

## Run

```bash
dotnet run
```

## Integration Tips

1. **Call GetContext before generating responses** - Always retrieve relevant context
2. **Update core memory sparingly** - Only for significant learnings
3. **Use tags consistently** - Enable efficient filtering by user/topic
4. **Consolidate on session end** - Prevent memory bloat
5. **Pin important memories** - Ensure critical info isn't lost

