// ============================================================================
// Trix SDK - Idempotency, Custom Headers & a Custom HTTP Handler
// ============================================================================
// Two TrixClientOptions knobs let you shape every outgoing request:
//
//   CustomHeaders  — extra headers attached to all requests (e.g. tenant tags)
//   HttpHandler    — your own HttpMessageHandler, so you can observe or extend
//                    the pipeline (logging, tracing, a corporate proxy, ...)
//
// Here a DelegatingHandler "taps" each request to reveal what the SDK adds for
// you. The headline is idempotency: every *mutating* request (POST/PUT/PATCH/
// DELETE) gets one stable Idempotency-Key that the SDK reuses across its whole
// retry sequence, so a write that commits then 5xx's/times out is never
// duplicated. Reads (GET) carry no key — they are safe to repeat.
//
// Prerequisites:
//   - .NET 8.0 or later
//   - A Trix API key (set TRIX_API_KEY environment variable)
//
// Run: dotnet run
// ============================================================================

using Trix;
using Trix.Models;

DotNetEnv.Env.Load();

Console.WriteLine("🧾 Trix SDK - Idempotency, Custom Headers & Handler\n");

var apiKey = Environment.GetEnvironmentVariable("TRIX_API_KEY")
    ?? throw new InvalidOperationException("TRIX_API_KEY environment variable is not set.");

// A DelegatingHandler wrapping the SDK's default transport. It prints selected
// headers on the way out, then forwards to its inner handler.
using var handler = new HeaderTapHandler();

var options = new TrixClientOptions
{
    ApiKey = apiKey,
    HttpHandler = handler,
    CustomHeaders = new() { ["X-Trix-Example"] = "idempotency-and-headers" },
};

// Optional custom endpoint (e.g. a local dev server over http:// or localhost).
var baseUrl = Environment.GetEnvironmentVariable("TRIX_BASE_URL");
if (!string.IsNullOrEmpty(baseUrl))
{
    options.BaseUrl = baseUrl;
    options.AllowInsecure =
        !baseUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
        || new Uri(baseUrl).IsLoopback;
}

using var client = new TrixClient(options);

// ============================================================================
// 1. A read (GET) — correlation id, but NO Idempotency-Key
// ============================================================================
Console.WriteLine("📥 GET /v1/memories (list) — a read, safe to repeat:");
_ = await client.Memories.ListAsync(new ListMemoriesRequest { Limit = 1 });

// ============================================================================
// 2. A write (POST) — the SDK attaches a stable Idempotency-Key
// ============================================================================
Console.WriteLine("\n📤 POST /v1/memories (create) — mutating, so a key appears:");
var mem = await client.Memories.CreateAsync(new CreateMemoryRequest
{
    Content = "Idempotency and custom-header demo.",
    Tags = ["idempotency-demo"],
});

// ============================================================================
// 3. The SDK guards security-managed headers
// ============================================================================
// CustomHeaders is validated: you cannot override Authorization, Host, and the
// other transport-critical headers the SDK manages.
Console.WriteLine("\n🛡️  CustomHeaders cannot override protected headers:");
try
{
    new TrixClientOptions
    {
        ApiKey = "demo",
        CustomHeaders = new() { ["Authorization"] = "Bearer nope" },
    }.Validate();
}
catch (ArgumentException ex)
{
    Console.WriteLine($"  ✅ Rejected: {ex.Message}");
}

// ============================================================================
// Clean up
// ============================================================================
Console.WriteLine("\n🗑️  Cleaning up (DELETE — another mutating call, its own key):");
await client.Memories.DeleteAsync(mem.Id);
Console.WriteLine("  ✅ Demo memory deleted");

Console.WriteLine("\n🎉 Idempotency & Headers Complete!");
Console.WriteLine("   You've learned: CustomHeaders, a DelegatingHandler via");
Console.WriteLine("   HttpHandler, and the automatic per-write Idempotency-Key.");
Console.WriteLine("\n📚 Next: Try 15-RequestIdsAndErrors for typed error handling!");

// ============================================================================
// Helper: a DelegatingHandler that prints SDK-managed request headers
// ============================================================================
sealed class HeaderTapHandler : DelegatingHandler
{
    private static readonly string[] Tapped =
        ["Idempotency-Key", "X-Correlation-Id", "X-SDK-Version", "X-Trix-Example"];

    public HeaderTapHandler() : base(new SocketsHttpHandler()) { }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Console.WriteLine($"  → {request.Method} {request.RequestUri?.PathAndQuery}");
        foreach (var name in Tapped)
        {
            var value = request.Headers.TryGetValues(name, out var values)
                ? string.Join(",", values)
                : "(absent)";
            Console.WriteLine($"      {name,-16}: {value}");
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
