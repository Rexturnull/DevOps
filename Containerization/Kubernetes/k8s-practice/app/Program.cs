using System.Text;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient("probe", c => c.Timeout = TimeSpan.FromSeconds(5));
var app = builder.Build();

// Values are injected by the Pod spec (MESSAGE) and by ConfigMap / Secret (USERNAME / PASSWORD)
string Info(HttpContext ctx)
{
    var ip = ctx.Connection.LocalIpAddress;
    if (ip is { IsIPv4MappedToIPv6: true }) ip = ip.MapToIPv4();

    var sb = new StringBuilder();
    sb.AppendLine($"Server: {ip}:{ctx.Connection.LocalPort} ({ctx.Request.Host.Host})");
    sb.AppendLine($"Message: {Environment.GetEnvironmentVariable("MESSAGE")}");
    sb.AppendLine($"Username: {Environment.GetEnvironmentVariable("USERNAME")}");
    sb.AppendLine($"Password: {Environment.GetEnvironmentVariable("PASSWORD")}");
    return sb.ToString();
}

// ?url= makes this pod call another address to test in-cluster connectivity (demo only: fetches any URL)
app.MapGet("/", async (HttpContext ctx, string? url, IHttpClientFactory httpClientFactory) =>
{
    var text = new StringBuilder(Info(ctx));

    if (!string.IsNullOrWhiteSpace(url))
    {
        text.AppendLine().AppendLine();
        text.AppendLine($"Response from {url}...").AppendLine();
        try
        {
            var response = await httpClientFactory.CreateClient("probe").GetAsync(url);
            text.Append(await response.Content.ReadAsStringAsync());
        }
        catch (Exception ex)
        {
            text.AppendLine($"Failed to reach {url}: {ex.Message}");
        }
    }

    return Results.Text(text.ToString(), "text/plain; charset=utf-8");
});

app.Run();
