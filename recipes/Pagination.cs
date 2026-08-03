// ============================================================================
// Recipe: Pagination Patterns
// ============================================================================
// Efficient pagination strategies for handling large datasets with Trix SDK.
// ============================================================================

using System.Runtime.CompilerServices;
using Trix;
using Trix.Models;

namespace TrixRecipes;

/// <summary>
/// Demonstrates various pagination patterns for the Trix SDK.
/// </summary>
public static class PaginationRecipes
{
    /// <summary>
    /// Basic page-based pagination with manual control.
    /// </summary>
    public static async Task ManualPagination(TrixClient client)
    {
        var currentPage = 1;
        var totalProcessed = 0;

        bool hasMore;
        do
        {
            var page = await client.Memories.ListAsync(new ListMemoriesRequest
            {
                Limit = 100,
                Page = currentPage
            });

            foreach (var memory in page.Data)
            {
                // Process each memory
                totalProcessed++;
            }

            hasMore = page.Pagination?.HasMore ?? false;
            currentPage = (page.Pagination?.Page ?? currentPage) + 1;
            Console.WriteLine($"Processed page, total: {totalProcessed}");

        } while (hasMore);
    }

    /// <summary>
    /// Using IAsyncEnumerable for automatic pagination (recommended).
    /// </summary>
    public static async Task StreamingPagination(TrixClient client)
    {
        var count = 0;

        await foreach (var memory in client.Memories.ListAllAsync(new ListMemoriesRequest
        {
            Limit = 50, // Page size for internal batching
            Tags = ["important"]
        }))
        {
            // Process each memory as it arrives
            count++;

            // Can break early if needed - pagination stops automatically
            if (count >= 500)
                break;
        }

        Console.WriteLine($"Processed {count} memories");
    }

    /// <summary>
    /// Parallel processing with pagination for high throughput.
    /// </summary>
    public static async Task ParallelPaginatedProcessing(
        TrixClient client,
        Func<Memory, Task> processor,
        int maxConcurrency = 10)
    {
        using var semaphore = new SemaphoreSlim(maxConcurrency);
        var tasks = new List<Task>();

        await foreach (var memory in client.Memories.ListAllAsync(new ListMemoriesRequest { Limit = 100 }))
        {
            await semaphore.WaitAsync();

            tasks.Add(Task.Run(async () =>
            {
                try
                {
                    await processor(memory);
                }
                finally
                {
                    semaphore.Release();
                }
            }));
        }

        await Task.WhenAll(tasks);
    }

    /// <summary>
    /// Batched pagination for bulk operations.
    /// </summary>
    public static async IAsyncEnumerable<List<Memory>> BatchedPagination(
        TrixClient client,
        int batchSize,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var batch = new List<Memory>(batchSize);

        await foreach (var memory in client.Memories.ListAllAsync(new ListMemoriesRequest { Limit = 100 })
            .WithCancellation(cancellationToken))
        {
            batch.Add(memory);

            if (batch.Count >= batchSize)
            {
                yield return batch;
                batch = new List<Memory>(batchSize);
            }
        }

        // Yield remaining items
        if (batch.Count > 0)
        {
            yield return batch;
        }
    }

    /// <summary>
    /// Filtered pagination with early termination.
    /// </summary>
    public static async Task<List<Memory>> FilteredPagination(
        TrixClient client,
        Func<Memory, bool> filter,
        int maxResults = 100)
    {
        var results = new List<Memory>();

        await foreach (var memory in client.Memories.ListAllAsync(new ListMemoriesRequest { Limit = 50 }))
        {
            if (filter(memory))
            {
                results.Add(memory);

                if (results.Count >= maxResults)
                    break;
            }
        }

        return results;
    }

    /// <summary>
    /// Paginate with progress reporting.
    /// </summary>
    public static async Task PaginateWithProgress(
        TrixClient client,
        IProgress<int>? progress = null)
    {
        var count = 0;

        await foreach (var memory in client.Memories.ListAllAsync(new ListMemoriesRequest { Limit = 100 }))
        {
            count++;
            if (count % 100 == 0)
            {
                progress?.Report(count);
            }
        }

        progress?.Report(count);
    }

    /// <summary>
    /// Collect all items with configurable timeout.
    /// </summary>
    public static async Task<List<Memory>> CollectAllWithTimeout(
        TrixClient client,
        TimeSpan timeout)
    {
        using var cts = new CancellationTokenSource(timeout);
        var memories = new List<Memory>();

        try
        {
            await foreach (var memory in client.Memories.ListAllAsync(new ListMemoriesRequest { Limit = 100 })
                .WithCancellation(cts.Token))
            {
                memories.Add(memory);
            }
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine($"Timeout reached. Collected {memories.Count} memories.");
        }

        return memories;
    }
}

