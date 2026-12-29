using System.Net;
using System.Text;
using System.Text.Json;

namespace ATranslate.E2ETests;

internal enum StubMode
{
    Echo,
    Refuse,
    Delay,
}

/// <summary>Stands in for Google, so that results do not depend on the network.</summary>
internal sealed class StubServer : IDisposable
{
    public const string Prefix = "vi:";

    private readonly HttpListener _listener = new();

    public StubServer()
    {
        var port = FreePort();
        Url = $"http://localhost:{port}/t";
        _listener.Prefixes.Add($"http://localhost:{port}/");
        _listener.Start();
        _ = ServeAsync();
    }

    public string Url { get; }

    public StubMode Mode { get; set; }

    /// <summary>Longer than the 10 seconds the app waits.</summary>
    public static TimeSpan DelayTime { get; } = TimeSpan.FromSeconds(13);

    public static int FreePort()
    {
        var socket = new System.Net.Sockets.TcpListener(IPAddress.Loopback, 0);
        socket.Start();
        var port = ((IPEndPoint)socket.LocalEndpoint).Port;
        socket.Stop();
        return port;
    }

    public void Dispose() => _listener.Close();

    private async Task ServeAsync()
    {
        while (_listener.IsListening)
        {
            HttpListenerContext context;
            try
            {
                context = await _listener.GetContextAsync();
            }
            catch (Exception e) when (e is HttpListenerException or ObjectDisposedException)
            {
                return;
            }

            _ = AnswerAsync(context);
        }
    }

    private async Task AnswerAsync(HttpListenerContext context)
    {
        using var reader = new StreamReader(context.Request.InputStream, Encoding.UTF8);
        var form = await reader.ReadToEndAsync();
        var text = WebUtility.UrlDecode(form["q=".Length..]);
        var mode = Mode;
        if (mode == StubMode.Delay)
        {
            await Task.Delay(DelayTime);
        }

        context.Response.StatusCode = (int)(mode == StubMode.Refuse ? HttpStatusCode.TooManyRequests : HttpStatusCode.OK);
        context.Response.ContentType = "application/json; charset=utf-8";
        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new[] { Prefix + text }));
        await context.Response.OutputStream.WriteAsync(body);
        context.Response.Close();
    }
}
