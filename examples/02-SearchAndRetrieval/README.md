# Search and Retrieval

Demonstrates the various search capabilities for finding and retrieving memories.

## Search Features

| Feature | Description | Best For |
|---------|-------------|----------|
| **Semantic Search** | Meaning-based search using embeddings | Finding conceptually similar content |
| **Threshold Filter** | Filter by minimum similarity score | High-quality matches only |
| **Tag Filter** | Filter by memory tags | Organizing and categorizing |
| **Similar Search** | Find memories similar to a given memory | Related content discovery |

## Concepts Covered

- **SearchAsync** - Query memories with semantic search
- **SimilarAsync** - Find memories similar to a given memory
- **EmbedAsync** - Generate embeddings for memories

## Key Patterns

### Semantic Search

```csharp
// SearchAsync returns List<Memory>
var results = await client.Search.SearchAsync(
    "artificial intelligence concepts",
    new SearchRequest
    {
        Query = "artificial intelligence concepts",
        Limit = 10,
        Threshold = 0.5  // Optional: minimum similarity
    }
);
```

### Find Similar

```csharp
// SimilarAsync returns SimilarityResult with .Results (List<SimilarMemory>)
// SimilarMemory has .Memory and .Similarity
var similar = await client.Search.SimilarAsync(
    memoryId,
    new SimilarRequest { Limit = 5 }
);

foreach (var result in similar.Results)
{
    Console.WriteLine($"{result.Memory.Content} - {result.Similarity:F3}");
}
```

### Generate Embeddings

```csharp
// EmbedAsync takes memory IDs and returns EmbedResult
var embeddings = await client.Search.EmbedAsync([memoryId]);
var firstEmbed = embeddings.Embeddings.First();
Console.WriteLine($"Dimensions: {firstEmbed.Embedding.Length}");
```

## Run

```bash
dotnet run
```

