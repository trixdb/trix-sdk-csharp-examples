// ============================================================================
// Recipe: Retry Strategies
// ============================================================================
// Advanced retry patterns for resilient Trix SDK operations.
// ============================================================================

using System.Net;
using Trix;
using Trix.Exceptions;
using Trix.Models;

namespace TrixRecipes;

/// <summary>
/// Implements various retry strategies for SDK operations.
/// </summary>
public static class RetryStrategies
{
    /// <summary>
    /// Simple fixed delay retry.
    /// </summary>
    public static async Task<T> FixedDelayRetry<T>(
        Func<Task<T>> operation,
        int maxRetries = 3,
        TimeSpan? delay = null)
    {
        var waitTime = delay ?? TimeSpan.FromSeconds(1);

        for (var attempt = 1; attempt <= maxRetries; attempt++)
        {
            try
            {
                return await operation();
            }
            catch (TrixException) when (attempt < maxRetries)
            {
                await Task.Delay(waitTime);
            }
        }

        return await operation(); // Final attempt
    }

    /// <summary>
    /// Exponential backoff with jitter (recommended for production).
    /// </summary>
    public static async Task<T> ExponentialBackoffWithJitter<T>(
        Func<Task<T>> operation,
        int maxRetries = 5,
        TimeSpan? initialDelay = null,
        TimeSpan? maxDelay = null)
    {
        var baseDelay = initialDelay ?? TimeSpan.FromMilliseconds(100);
        var ceiling = maxDelay ?? TimeSpan.FromSeconds(30);
        var random = new Random();

        for (var attempt = 0; attempt < maxRetries; attempt++)
        {
            try
            {
                return await operation();
            }
            catch (TrixException ex) when (IsRetryable(ex) && attempt < maxRetries - 1)
            {
                // Calculate exponential backoff: baseDelay * 2^attempt
                var exponentialDelay = TimeSpan.FromMilliseconds(
                    baseDelay.TotalMilliseconds * Math.Pow(2, attempt));

                // Cap at maximum delay
                var cappedDelay = exponentialDelay > ceiling ? ceiling : exponentialDelay;

                // Add jitter: random value between 0-100% of the delay
                var jitter = cappedDelay.TotalMilliseconds * random.NextDouble();
                var finalDelay = TimeSpan.FromMilliseconds(cappedDelay.TotalMilliseconds + jitter);

                await Task.Delay(finalDelay);
            }
        }

        return await operation();
    }

    /// <summary>
    /// Retry with specific handling for rate limits.
    /// </summary>
    public static async Task<T> RateLimitAwareRetry<T>(
        Func<Task<T>> operation,
        int maxRetries = 5)
    {
        for (var attempt = 0; attempt < maxRetries; attempt++)
        {
            try
            {
                return await operation();
            }
            catch (RateLimitException ex) when (attempt < maxRetries - 1)
            {
                // Use server-provided retry-after, or default to exponential backoff
                var delaySecs = ex.RetryAfterSeconds ?? (int)Math.Pow(2, attempt);
                Console.WriteLine($"Rate limited. Waiting {delaySecs}s before retry...");
                await Task.Delay(TimeSpan.FromSeconds(delaySecs));
            }
            catch (TrixException ex) when (IsRetryable(ex) && attempt < maxRetries - 1)
            {
                await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt)));
            }
        }

        return await operation();
    }

    /// <summary>
    /// Circuit breaker pattern to prevent cascading failures.
    /// </summary>
    public class CircuitBreaker
    {
        private readonly int _failureThreshold;
        private readonly TimeSpan _resetTimeout;
        private int _failureCount;
        private DateTime _lastFailureTime = DateTime.MinValue;
        private CircuitState _state = CircuitState.Closed;

        public CircuitBreaker(int failureThreshold = 5, TimeSpan? resetTimeout = null)
        {
            _failureThreshold = failureThreshold;
            _resetTimeout = resetTimeout ?? TimeSpan.FromMinutes(1);
        }

        public async Task<T> Execute<T>(Func<Task<T>> operation)
        {
            if (_state == CircuitState.Open)
            {
                if (DateTime.UtcNow - _lastFailureTime > _resetTimeout)
                {
                    _state = CircuitState.HalfOpen;
                }
                else
                {
                    throw new CircuitBreakerOpenException();
                }
            }

            try
            {
                var result = await operation();
                OnSuccess();
                return result;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                OnFailure();
                throw;
            }
        }

        private void OnSuccess()
        {
            _failureCount = 0;
            _state = CircuitState.Closed;
        }

        private void OnFailure()
        {
            _failureCount++;
            _lastFailureTime = DateTime.UtcNow;

            if (_failureCount >= _failureThreshold)
            {
                _state = CircuitState.Open;
            }
        }

        public CircuitState State => _state;
    }

    public enum CircuitState { Closed, Open, HalfOpen }

    public class CircuitBreakerOpenException : Exception
    {
        public CircuitBreakerOpenException()
            : base("Circuit breaker is open. Service temporarily unavailable.") { }
    }

    /// <summary>
    /// Determines if an exception should trigger a retry.
    /// </summary>
    private static bool IsRetryable(TrixException ex)
    {
        return (int?)ex.StatusCode >= 500 && (int?)ex.StatusCode < 600  // Server errors
            || ex.StatusCode == (HttpStatusCode)429                   // Rate limited
            || ex.StatusCode == (HttpStatusCode)408                   // Request timeout
            || (int?)ex.StatusCode == 0;                              // Network error
    }
}

