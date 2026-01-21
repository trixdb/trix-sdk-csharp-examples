# Getting Started with Trix SDK

This example demonstrates the basics of using the Trix SDK for .NET.

## Goal

Learn how to:
- Initialize the TrixClient
- Create your first memory
- Retrieve memories by ID
- Search for memories semantically
- Update and delete memories

## Prerequisites

- .NET 8.0 or later
- A Trix API key

## Setup

1. Copy the `.env.example` file to `.env` in the repository root:
   ```bash
   cp ../../.env.example .env
   ```

2. Add your API key to `.env`:
   ```
   TRIX_API_KEY=your_api_key_here
   ```

## Run the Example

```bash
dotnet run
```

## Key Concepts

### TrixClient

The `TrixClient` is the main entry point for all SDK operations:

```csharp
// From environment (recommended)
using var client = TrixClient.FromEnvironment();

// With explicit API key
using var client = new TrixClient("your_api_key");
```

Always use `using` to ensure proper disposal.

### Memories

Memories are the fundamental data unit in Trix:

```csharp
var memory = await client.Memories.CreateAsync(new CreateMemoryRequest
{
    Content = "Your content here",
    Type = MemoryType.Text,
    Tags = ["tag1", "tag2"],
    Metadata = new Dictionary<string, object> { ["key"] = "value" }
});
```

### Search

Trix provides semantic search:

```csharp
var results = await client.Search.SearchAsync("your query");
```

## Next Steps

- [01-MemoriesBasics](../01-MemoriesBasics) - More memory operations
- [02-SearchAndRetrieval](../02-SearchAndRetrieval) - Advanced search

