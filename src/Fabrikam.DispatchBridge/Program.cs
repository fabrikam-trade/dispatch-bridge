using Contoso.Platform;

// Bridges order dispatch events from Trade to the WMS export share.
// Predates notifications-api. Nobody has confirmed what still consumes the
// export; see the README before touching anything.

var peer = Environment.GetEnvironmentVariable("DISPATCH_PEER") ?? "wms-export.fabrikam.example:8443";
var interval = TimeSpan.FromSeconds(
    int.TryParse(Environment.GetEnvironmentVariable("DISPATCH_POLL_SECONDS"), out var s) ? s : 15);

using var platform = new PlatformClient("dispatch-bridge");

Console.WriteLine($"dispatch-bridge {platform.DescribeService()} -> {peer}");

while (true)
{
    // TODO: replace with the queue client once the WMS retirement lands (2021 Q4).
    try
    {
        await platform.GetAsync($"http://{peer}/export/pending");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"poll failed: {ex.Message}");
    }
    await Task.Delay(interval);
}
