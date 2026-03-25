// ============================================================================
// Recipe: Error Handling
// ============================================================================
// Production-ready error handling patterns for the Trix SDK.
// ============================================================================

using System.Runtime.ExceptionServices;
using Trix;
using Trix.Exceptions;
using Trix.Models;

namespace TrixRecipes;

/// <summary>
/// Demonstrates comprehensive error handling patterns for the Trix SDK.
/// </summary>
public static class ErrorHandlingRecipes
{
    /// <summary>
    /// Basic try-catch pattern for SDK operations.
    /// </summary>
    public static async Task BasicErrorHandling(TrixClient client)
    {
        try
        {
            var memory = await client.Memories.GetAsync("non-existent-id");
        }
        catch (TrixNotFoundException ex)
        {
            // Handle 404 - resource not found
            Console.WriteLine($"Memory not found: {ex.ResourceId}");
        }
        catch (TrixAuthenticationException ex)
        {
            // Handle 401 - invalid or expired API key
            Console.WriteLine($"Authentication failed: {ex.Message}");
        }
        catch (TrixRateLimitException ex)
        {
            // Handle 429 - rate limited
            Console.WriteLine($"Rate limited. Retry after: {ex.RetryAfter}");
            await Task.Delay(ex.RetryAfter ?? TimeSpan.FromSeconds(60));
        }
        catch (TrixValidationException ex)
        {
            // Handle 400 - invalid request
            Console.WriteLine($"Validation error: {string.Join(", ", ex.Errors)}");
        }
        catch (TrixException ex)
        {
            // Handle other Trix API errors
            Console.WriteLine($"API error [{ex.StatusCode}]: {ex.Message}");
        }
    }

    /// <summary>
    /// Structured error handling with custom result type.
    /// </summary>
    public static async Task<Result<Memory>> SafeGetMemory(TrixClient client, string memoryId)
    {
        try
        {
            var memory = await client.Memories.GetAsync(memoryId);
            return Result<Memory>.Success(memory);
        }
        catch (TrixNotFoundException)
        {
            return Result<Memory>.Failure("Memory not found", ErrorCode.NotFound);
        }
        catch (TrixException ex)
        {
            return Result<Memory>.Failure(ex.Message, ErrorCode.ApiError);
        }
        catch (Exception ex)
        {
            return Result<Memory>.Failure(ex.Message, ErrorCode.Unknown);
        }
    }

    /// <summary>
    /// Retry with exponential backoff for transient failures.
    /// </summary>
    public static async Task<T> WithRetry<T>(
        Func<Task<T>> operation,
        int maxRetries = 3,
        TimeSpan? initialDelay = null)
    {
        var delay = initialDelay ?? TimeSpan.FromMilliseconds(100);
        Exception? lastException = null;

        for (var attempt = 1; attempt <= maxRetries; attempt++)
        {
            try
            {
                return await operation();
            }
            catch (TrixRateLimitException ex)
            {
                lastException = ex;
                var waitTime = ex.RetryAfter ?? delay;
                if (attempt < maxRetries)
                {
                    await Task.Delay(waitTime);
                    delay *= 2;
                }
            }
            catch (TrixException ex) when (IsTransient(ex))
            {
                lastException = ex;
                if (attempt < maxRetries)
                {
                    await Task.Delay(delay);
                    delay *= 2;
                }
            }
        }

        if (lastException is not null)
        {
            ExceptionDispatchInfo.Capture(lastException).Throw();
        }

        throw new InvalidOperationException("Retry failed with no recorded exception");
    }

    /// <summary>
    /// Determines if an exception is transient and can be retried.
    /// </summary>
    private static bool IsTransient(TrixException ex)
    {
        return ex.StatusCode is >= 500 and < 600 // Server errors
            || ex.StatusCode == 429              // Rate limited
            || ex.StatusCode == 408;             // Timeout
    }

    /// <summary>
    /// Graceful degradation pattern - return fallback on error.
    /// </summary>
    public static async Task<List<Memory>> SearchWithFallback(
        TrixClient client,
        string query,
        List<Memory>? fallbackResults = null)
    {
        try
        {
            var results = await client.Search.SearchAsync(query, new SearchRequest { Limit = 10 });
            return results.ToList();
        }
        catch (TrixRateLimitException)
        {
            // Transient: rate limited - return fallback results
            return fallbackResults ?? [];
        }
        catch (TrixException ex) when (IsTransient(ex))
        {
            // Transient: server error or timeout - return fallback results
            return fallbackResults ?? [];
        }
    }
}

// Supporting types
public record Result<T>(bool IsSuccess, T? Value, string? Error, ErrorCode Code)
{
    public static Result<T> Success(T value) => new(true, value, null, ErrorCode.None);
    public static Result<T> Failure(string error, ErrorCode code) => new(false, default, error, code);
}

public enum ErrorCode { None, NotFound, ApiError, ValidationError, RateLimited, Unknown }

