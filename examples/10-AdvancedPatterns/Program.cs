// ============================================================================
// Trix SDK - Advanced Patterns
// ============================================================================
// This example demonstrates production-ready patterns including concurrent
// operations, batch processing, caching strategies, and error handling.
//
// Run: dotnet run
// ============================================================================

using System.Collections.Concurrent;
using Trix;
using Trix.Models;

DotNetEnv.Env.Load();

Console.WriteLine("⚡ Trix SDK - Advanced Patterns\n");

using var client = TrixClient.FromEnvironment();

// ============================================================================
// 1. Concurrent Memory Creation with SemaphoreSlim
// ============================================================================
Console.WriteLine("🚀 Concurrent memory creation (rate-limited)...");

using var semaphore = new SemaphoreSlim(5); // Max 5 concurrent requests
var contents = Enumerable.Range(1, 20).Select(i => $"Concurrent memory #{i}").ToList();
var createdIds = new ConcurrentBag<string>();

var createTasks = contents.Select(async content =>
{
    await semaphore.WaitAsync();
    try
    {
        var mem = await client.Memories.CreateAsync(new CreateMemoryRequest
        {
            Content = content,
            Type = MemoryType.Text,
            Tags = ["concurrent", "advanced"]
        });
        createdIds.Add(mem.Id);
    }
    finally
    {
        semaphore.Release();
    }
});

await Task.WhenAll(createTasks);
Console.WriteLine($"  ✅ Created {createdIds.Count} memories concurrently");

// ============================================================================
// 2. Batch Processing with Chunking
// ============================================================================
Console.WriteLine("\n📦 Batch processing with chunking...");

async Task ProcessInBatches<T>(IEnumerable<T> items, int batchSize, Func<T, Task> processor)
{
    var batches = items.Chunk(batchSize);
    var batchNum = 0;

    foreach (var batch in batches)
    {
        batchNum++;
        await Task.WhenAll(batch.Select(processor));
        Console.WriteLine($"    Processed batch {batchNum} ({batch.Length} items)");
    }
}

// Update all memories in batches
var updateCount = 0;
await ProcessInBatches(createdIds, 5, async id =>
{
    await client.Memories.UpdateAsync(id, new UpdateMemoryRequest
    {
        Tags = ["concurrent", "advanced", "batch-processed"]
    });
    Interlocked.Increment(ref updateCount);
});
Console.WriteLine($"  ✅ Updated {updateCount} memories in batches");

// ============================================================================
// 3. Parallel Search with Result Aggregation
// ============================================================================
Console.WriteLine("\n🔍 Parallel search with aggregation...");

var queries = new[] { "memory", "concurrent", "batch", "processing" };
// SearchAsync returns List<Memory> - no score property available
var allResults = new ConcurrentBag<Memory>();

await Parallel.ForEachAsync(queries, new ParallelOptions { MaxDegreeOfParallelism = 4 },
    async (query, ct) =>
    {
        var results = await client.Search.SearchAsync(query, new SearchRequest { Query = query, Limit = 3 }, ct);
        foreach (var result in results)
        {
            allResults.Add(result);
        }
    });

// Deduplicate and rank by match frequency (how many queries matched this memory)
var aggregated = allResults
    .GroupBy(r => r.Id)
    .Select(g => new { Id = g.Key, Content = g.First().Content, MatchCount = g.Count() })
    .OrderByDescending(r => r.MatchCount)
    .Take(5)
    .ToList();

Console.WriteLine($"  Aggregated top {aggregated.Count} results from {queries.Length} queries:");
foreach (var result in aggregated)
{
    var snippet = result.Content?.Length > 50 ? result.Content[..50] + "..." : result.Content;
    Console.WriteLine($"    • {result.Id}: Matched {result.MatchCount} queries - {snippet}");
}

// ============================================================================
// 4. Retry Pattern with Exponential Backoff
// ============================================================================
Console.WriteLine("\n🔄 Demonstrating retry pattern...");

async Task<T> WithRetry<T>(Func<Task<T>> operation, int maxRetries = 3)
{
    var delay = TimeSpan.FromMilliseconds(100);

    for (var attempt = 1; attempt <= maxRetries; attempt++)
    {
        try
        {
            return await operation();
        }
        catch (Exception ex) when (attempt < maxRetries)
        {
            Console.WriteLine($"    Attempt {attempt} failed: {ex.Message}. Retrying in {delay.TotalMilliseconds}ms...");
            await Task.Delay(delay);
            delay *= 2; // Exponential backoff
        }
    }

    return await operation(); // Final attempt, let exception propagate
}

var retrieved = await WithRetry(() => client.Memories.GetAsync(createdIds.First()));
Console.WriteLine($"  ✅ Retrieved with retry: {retrieved.Id}");

// ============================================================================
// 5. Circuit Breaker Pattern
// ============================================================================
Console.WriteLine("\n⚡ Circuit breaker demonstration...");

var circuitBreaker = new SimpleCircuitBreaker(failureThreshold: 3, resetTimeout: TimeSpan.FromSeconds(30));

async Task<Memory> GetWithCircuitBreaker(string id)
{
    if (!circuitBreaker.CanExecute())
    {
        throw new InvalidOperationException("Circuit breaker is open");
    }

    try
    {
        var result = await client.Memories.GetAsync(id);
        circuitBreaker.RecordSuccess();
        return result;
    }
    catch
    {
        circuitBreaker.RecordFailure();
        throw;
    }
}

var cbResult = await GetWithCircuitBreaker(createdIds.First());
Console.WriteLine($"  ✅ Circuit breaker state: {circuitBreaker.State}");
Console.WriteLine($"  Retrieved: {cbResult.Id}");

// ============================================================================
// 6. Efficient Iteration with IAsyncEnumerable
// ============================================================================
Console.WriteLine("\n📄 Efficient pagination with IAsyncEnumerable...");

var processedCount = 0;
await foreach (var mem in client.Memories.ListAllAsync(new ListMemoriesRequest
{
    Tags = ["advanced"],
    Limit = 5
}))
{
    processedCount++;
    // Process each memory as it arrives
    if (processedCount >= 10) break; // Stop after 10 items
}
Console.WriteLine($"  ✅ Processed {processedCount} memories with streaming pagination");

// ============================================================================
// Clean Up
// ============================================================================
Console.WriteLine("\n🗑️ Cleaning up...");
await ProcessInBatches(createdIds, 10, async id =>
{
    await client.Memories.DeleteAsync(id);
});
Console.WriteLine("  ✅ All test memories deleted");

Console.WriteLine("\n🎉 Advanced Patterns Complete!");
Console.WriteLine("   You've learned: Concurrent operations, batch processing,");
Console.WriteLine("   parallel search, retry patterns, and circuit breakers");

// ============================================================================
// Helper: Simple Circuit Breaker
// ============================================================================
class SimpleCircuitBreaker
{
    private int _failureCount;
    private DateTime _lastFailure = DateTime.MinValue;
    private readonly int _failureThreshold;
    private readonly TimeSpan _resetTimeout;

    public SimpleCircuitBreaker(int failureThreshold, TimeSpan resetTimeout)
    {
        _failureThreshold = failureThreshold;
        _resetTimeout = resetTimeout;
    }

    public string State => _failureCount >= _failureThreshold &&
                           DateTime.UtcNow - _lastFailure < _resetTimeout
        ? "Open" : "Closed";

    public bool CanExecute() => State == "Closed";

    public void RecordSuccess() => _failureCount = 0;

    public void RecordFailure()
    {
        _failureCount++;
        _lastFailure = DateTime.UtcNow;
    }
}

