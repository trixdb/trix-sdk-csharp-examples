// ============================================================================
// Trix SDK - Request IDs & Typed Error Handling
// ============================================================================
// Every API failure throws a TrixException (or a typed subclass). Each one
// carries three diagnostics you should surface and log:
//
//   StatusCode  — the HTTP status (404, 422, 429, ...)
//   ErrorCode   — the API's machine-readable code, when present
//   RequestId   — the X-Request-Id of the failed call — quote it in support
//                 tickets so the failing request can be found in the logs
//
// The SDK maps status codes to typed subclasses so you can `catch` precisely:
// NotFoundException (404), ValidationException (422, with per-field Errors),
// AuthenticationException (401), PermissionException (403),
// RateLimitException (429, with RetryAfterSeconds), ServerException (5xx),
// TrixTimeoutException, and NetworkException.
//
// Prerequisites:
//   - .NET 8.0 or later
//   - A Trix API key (set TRIX_API_KEY environment variable)
//
// Run: dotnet run
// ============================================================================

using Trix;
using Trix.Exceptions;

DotNetEnv.Env.Load();

Console.WriteLine("🩺 Trix SDK - Request IDs & Typed Error Handling\n");

using var client = TrixClient.FromEnvironment();

// ============================================================================
// Trigger a real failure: fetch a memory id that does not exist (404)
// ============================================================================
try
{
    Console.WriteLine("🔬 GET a memory id that does not exist...");
    await client.Memories.GetAsync("mem_this_definitely_does_not_exist_0000");
    Console.WriteLine("  (unexpected: the fetch succeeded)");
}
catch (TrixException ex)
{
    // One catch for the whole family; HandleError branches on the subclass.
    HandleError(ex);
}

Console.WriteLine("\n🎉 Error Handling Complete!");
Console.WriteLine("   You've learned: the typed exception hierarchy and how to");
Console.WriteLine("   surface StatusCode / ErrorCode / RequestId for diagnostics.");
Console.WriteLine("\n📚 Next: revisit the recipes/ folder for retry & backoff patterns.");

// ============================================================================
// Helper: surface the common diagnostics, then branch on the typed subclass
// ============================================================================
static void HandleError(TrixException ex)
{
    var status = ex.StatusCode is { } code ? ((int)code).ToString() : "(none)";
    Console.WriteLine($"  Type      : {ex.GetType().Name}");
    Console.WriteLine($"  Message   : {ex.Message}");
    Console.WriteLine($"  Status    : {status}");
    Console.WriteLine($"  ErrorCode : {ex.ErrorCode ?? "(none)"}");
    Console.WriteLine($"  RequestId : {ex.RequestId ?? "(none)"}   ← quote this in support tickets");

    switch (ex)
    {
        case NotFoundException nf:
            Console.WriteLine($"  → Missing {nf.ResourceType ?? "resource"} '{nf.ResourceId ?? "?"}'.");
            break;
        case ValidationException { Errors: { Count: > 0 } errors }:
            foreach (var (field, messages) in errors)
            {
                Console.WriteLine($"  → {field}: {string.Join("; ", messages)}");
            }
            break;
        case RateLimitException rate:
            Console.WriteLine($"  → Back off {rate.RetryAfterSeconds?.ToString() ?? "?"}s " +
                              $"(resets {rate.ResetAt?.ToString() ?? "?"}).");
            break;
        case AuthenticationException:
            Console.WriteLine("  → Check that TRIX_API_KEY is set and valid.");
            break;
        default:
            Console.WriteLine("  → Unhandled category; log RequestId and investigate.");
            break;
    }
}
