# Request IDs & Typed Error Handling

Every API failure throws a `TrixException` (or a typed subclass). Surface its
three diagnostics — and always log the **RequestId**.

## The three diagnostics on every TrixException

| Property     | Meaning                                                        |
|--------------|----------------------------------------------------------------|
| `StatusCode` | HTTP status of the failed call (`404`, `422`, `429`, ...)      |
| `ErrorCode`  | The API's machine-readable error code, when present            |
| `RequestId`  | The failed call's `X-Request-Id` — **quote it in support tickets** |

## The typed hierarchy

`catch` precisely, or catch `TrixException` and branch:

| Exception                 | Status | Extra detail                          |
|---------------------------|--------|---------------------------------------|
| `NotFoundException`       | 404    | `ResourceType`, `ResourceId`          |
| `ValidationException`     | 422    | `Errors` (per-field messages)         |
| `AuthenticationException` | 401    | —                                     |
| `PermissionException`     | 403    | —                                     |
| `RateLimitException`      | 429    | `RetryAfterSeconds`, `ResetAt`        |
| `ServerException`         | 5xx    | —                                     |
| `TrixTimeoutException`    | —      | request exceeded the client timeout   |
| `NetworkException`        | —      | transport failure before a response   |

All of the above derive from `TrixException`, so a single
`catch (TrixException ex)` is a safe backstop:

```csharp
try
{
    await client.Memories.GetAsync(id);
}
catch (NotFoundException) { /* specific */ }
catch (TrixException ex)  { logger.LogError("Trix {RequestId}: {Message}", ex.RequestId, ex.Message); }
```

## Run

```bash
cd examples/15-RequestIdsAndErrors && dotnet run
```

Requires `TRIX_API_KEY`. The example fetches a non-existent id to trigger a real
`404`, then prints the diagnostics. For retry/backoff and circuit-breaker
patterns, see the [`recipes/`](../../recipes) folder and
[`10-AdvancedPatterns`](../10-AdvancedPatterns).
