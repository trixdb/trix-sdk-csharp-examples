// ============================================================================
// Trix SDK - Pipeline Presets (ADR-109a / ADR-111 / ADR-112)
// ============================================================================
// Walks through the 3-tier resolver for Trix pipeline presets. Every
// pipeline-aware endpoint (chat, search, memories, graph, hierarchy,
// consolidate, ...) consults:
//
//   caller > space > account > none (server fallback)
//
// when deciding which preset to apply.
//
// Uses built-in server presets (default, high-recall, high-precision)
// so no CRUD is required. To create a custom preset, use the CLI:
//   trix pipeline create --file=./my-preset.json
// or POST /v1/pipeline-presets.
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

Console.WriteLine("============================================================");
Console.WriteLine("PIPELINE PRESETS — 3-tier resolver");
Console.WriteLine("============================================================");

using var client = TrixClient.FromEnvironment();

// ----------------------------------------------------------------------------
// 1. Baseline — nothing set anywhere
// ----------------------------------------------------------------------------
Console.WriteLine("\n1. Baseline — no caller, no space, no account default...");
var baseline = await client.Agent.ResolvePipelineAsync();
Console.WriteLine($"   → name={baseline.Name ?? "null"} source={baseline.Source ?? "null"}");
// Expected: both null.

// ----------------------------------------------------------------------------
// 2. Account default
// ----------------------------------------------------------------------------
Console.WriteLine("\n2. Setting account default to 'default'...");
await client.Agent.SetDefaultPipelineAsync("default");
var accountDefault = await client.Agent.GetDefaultPipelineAsync();
Console.WriteLine($"   ✓ Account default = {accountDefault ?? "null"}");

var resolvedAccount = await client.Agent.ResolvePipelineAsync();
Console.WriteLine(
    $"   → resolve(): name={resolvedAccount.Name} source={resolvedAccount.Source}"
);
// Expected: name='default', source='account'.

// ----------------------------------------------------------------------------
// 3. Space default beats account
// ----------------------------------------------------------------------------
Console.WriteLine("\n3. Creating a space + setting its default to 'high-recall'...");
var space = await client.Spaces.CreateAsync(new CreateSpaceRequest
{
    Name = "pipeline-demo-space-csharp",
});
await client.Agent.SetSpaceDefaultPipelineAsync(space.Id, "high-recall");

var resolvedSpace = await client.Agent.ResolvePipelineAsync(spaceId: space.Id);
Console.WriteLine(
    $"   → resolve(space='{space.Id}'): name={resolvedSpace.Name} source={resolvedSpace.Source}"
);
// Expected: name='high-recall', source='space'.

// ----------------------------------------------------------------------------
// 4. Explicit caller beats every tier
// ----------------------------------------------------------------------------
Console.WriteLine("\n4. Explicit caller preset beats every tier...");
var resolvedCaller = await client.Agent.ResolvePipelineAsync(
    spaceId: space.Id,
    pipeline: "high-precision"
);
Console.WriteLine(
    $"   → resolve(space, pipeline='high-precision'): " +
    $"name={resolvedCaller.Name} source={resolvedCaller.Source}"
);
// Expected: name='high-precision', source='caller'.

// ----------------------------------------------------------------------------
// 5. Clean up (idempotent re-runs)
// ----------------------------------------------------------------------------
Console.WriteLine("\n5. Cleaning up...");
await client.Agent.ClearSpaceDefaultPipelineAsync(space.Id);
await client.Agent.ClearDefaultPipelineAsync();
await client.Spaces.DeleteAsync(space.Id);
Console.WriteLine("   ✓ Defaults cleared, demo space deleted");

Console.WriteLine("\nDone. Live search/chat responses carry the resolution in");
Console.WriteLine("the X-Pipeline-Name + X-Pipeline-Source response headers —");
Console.WriteLine("try `curl -I '$BASE/v1/search?q=hello'` to see them.");
