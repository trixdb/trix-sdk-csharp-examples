# Memories Basics

Comprehensive memory operations including CRUD, bulk operations, pagination, pinning, and protection levels.

## Concepts Covered

- **Create** - Single memory creation with content, tags, and metadata
- **BulkCreate** - Efficient batch creation of multiple memories
- **List** - Paginated listing with cursor-based pagination
- **ListAll** - Automatic pagination with `IAsyncEnumerable`
- **Get** - Retrieve a single memory by ID
- **Update** - Modify memory content, tags, or metadata
- **Delete** - Remove memories
- **Pin** - Mark important memories to prevent decay
- **SetProtectionLevel** - Control memory visibility and retention

## Key Patterns

### IAsyncEnumerable for Pagination

```csharp
await foreach (var memory in client.Memories.ListAllAsync(request))
{
    // Process each memory as it arrives
    // Automatically fetches next page when needed
}
```

### Bulk Operations

```csharp
var bulkResult = await client.Memories.BulkCreateAsync(new BulkCreateMemoriesRequest
{
    Memories = [...] // Up to 100 memories per request
});
```

## Run

```bash
dotnet run
```

