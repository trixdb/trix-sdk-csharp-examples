// ============================================================================
// Trix SDK - Webhooks
// ============================================================================
// This example demonstrates webhook management for receiving real-time
// notifications about memory events.
//
// Run: dotnet run
// ============================================================================

using Trix;
using Trix.Models;

DotNetEnv.Env.Load();

Console.WriteLine("🔔 Trix SDK - Webhooks\n");

using var client = TrixClient.FromEnvironment();

// ============================================================================
// 1. Create a Webhook
// ============================================================================
Console.WriteLine("🆕 Creating webhook...");

var webhook = await client.Webhooks.CreateAsync(new CreateWebhookRequest
{
    Url = "https://example.com/webhooks/trix",
    Events = [WebhookEvents.MemoryCreated, WebhookEvents.MemoryUpdated, WebhookEvents.MemoryDeleted],
    // Never hardcode webhook secrets in real applications — use environment variables
    Secret = Environment.GetEnvironmentVariable("WEBHOOK_SECRET") ?? "demo-secret-replace-in-production",
    Metadata = new Dictionary<string, object>
    {
        ["description"] = "Notify on all memory changes",
        ["environment"] = "development",
        ["team"] = "backend"
    }
});

Console.WriteLine($"  ✅ Webhook created: {webhook.Id}");
Console.WriteLine($"  URL: {webhook.Url}");
Console.WriteLine($"  Events: {string.Join(", ", webhook.Events)}");
Console.WriteLine($"  Active: {webhook.Active}");

// ============================================================================
// 2. List Webhooks
// ============================================================================
Console.WriteLine("\n📋 Listing webhooks...");

var webhooks = await client.Webhooks.ListAsync(new ListWebhooksRequest { Limit = 10 });
Console.WriteLine($"  Found {webhooks.Data.Count} webhooks:");
foreach (var wh in webhooks.Data)
{
    Console.WriteLine($"    • {wh.Id}: {wh.Url} ({(wh.Active ? "active" : "inactive")})");
}

// ============================================================================
// 3. Get Webhook Details
// ============================================================================
Console.WriteLine("\n📋 Getting webhook details...");

var details = await client.Webhooks.GetAsync(webhook.Id);
Console.WriteLine($"  ID: {details.Id}");
Console.WriteLine($"  URL: {details.Url}");
Console.WriteLine($"  Description: {details.Metadata?.GetValueOrDefault("description")}");
Console.WriteLine($"  Events: {string.Join(", ", details.Events)}");
Console.WriteLine($"  Created: {details.CreatedAt:u}");

// ============================================================================
// 4. Test Webhook
// ============================================================================
Console.WriteLine("\n🧪 Testing webhook...");

var testResult = await client.Webhooks.TestAsync(webhook.Id);
Console.WriteLine($"  Test sent: {testResult.Success}");
Console.WriteLine($"  Status code: {testResult.StatusCode}");
if (!string.IsNullOrEmpty(testResult.Error))
{
    Console.WriteLine($"  Error: {testResult.Error}");
}

// ============================================================================
// 5. Get Delivery History
// ============================================================================
Console.WriteLine("\n📬 Getting delivery history...");

var deliveries = await client.Webhooks.GetDeliveriesAsync(webhook.Id, limit: 10);

Console.WriteLine($"  Found {deliveries.Data.Count} deliveries:");
foreach (var delivery in deliveries.Data)
{
    var statusIcon = delivery.Status == DeliveryStatus.Success ? "✅" : "❌";
    Console.WriteLine($"    {statusIcon} {delivery.Id}: {delivery.Event} - {delivery.StatusCode} ({delivery.CreatedAt:u})");
}

// ============================================================================
// 6. Retry Failed Delivery
// ============================================================================
if (deliveries.Data.Any(d => d.Status != DeliveryStatus.Success))
{
    Console.WriteLine("\n🔄 Retrying failed delivery...");

    var failedDelivery = deliveries.Data.First(d => d.Status != DeliveryStatus.Success);
    var retryResult = await client.Webhooks.RetryDeliveryAsync(webhook.Id, failedDelivery.Id);

    Console.WriteLine($"  Retry result: {(retryResult.Status == DeliveryStatus.Success ? "Success" : "Failed")}");
    Console.WriteLine($"  Status code: {retryResult.StatusCode}");
}

// ============================================================================
// 7. Update Webhook
// ============================================================================
Console.WriteLine("\n✏️ Updating webhook...");

var updated = await client.Webhooks.UpdateAsync(webhook.Id, new UpdateWebhookRequest
{
    Events = [WebhookEvents.MemoryCreated, WebhookEvents.MemoryUpdated],
    Metadata = new Dictionary<string, object>
    {
        ["description"] = "Updated: Only track creates and updates"
    }
});

Console.WriteLine($"  ✅ Webhook updated");
Console.WriteLine($"  New events: {string.Join(", ", updated.Events)}");

// ============================================================================
// 8. Disable/Enable Webhook
// ============================================================================
Console.WriteLine("\n⏸️ Disabling webhook...");

await client.Webhooks.UpdateAsync(webhook.Id, new UpdateWebhookRequest { Active = false });
var disabled = await client.Webhooks.GetAsync(webhook.Id);
Console.WriteLine($"  Active: {disabled.Active}");

Console.WriteLine("\n▶️ Enabling webhook...");

await client.Webhooks.UpdateAsync(webhook.Id, new UpdateWebhookRequest { Active = true });
var enabled = await client.Webhooks.GetAsync(webhook.Id);
Console.WriteLine($"  Active: {enabled.Active}");

// ============================================================================
// Clean Up
// ============================================================================
Console.WriteLine("\n🗑️ Cleaning up...");

await client.Webhooks.DeleteAsync(webhook.Id);
Console.WriteLine("  ✅ Webhook deleted");

Console.WriteLine("\n🎉 Webhooks Complete!");
Console.WriteLine("   You've learned: Create, List, Get, Test, GetDeliveries,");
Console.WriteLine("   RetryDelivery, Update, Disable, Enable, Delete webhooks");
Console.WriteLine("\n📚 Next: Try 10-AdvancedPatterns for production techniques!");

