global using HttpClient = FufuLauncher.LocalHttpClient;

namespace FufuLauncher;

// Reject before DNS, redirects, authentication or opening a socket.
// The original callers receive a transport error, never a synthetic success.
public sealed class LocalHttpClient : System.Net.Http.HttpClient
{
    public LocalHttpClient() : base(new OfflineHandler()) { }
    public LocalHttpClient(HttpMessageHandler handler, bool disposeHandler = true)
        : base(new OfflineHandler(handler, disposeHandler)) { }

    private sealed class OfflineHandler(HttpMessageHandler? unused = null, bool ownsHandler = false) : HttpMessageHandler
    {
        protected override HttpResponseMessage Send(HttpRequestMessage request, CancellationToken cancellationToken)
            => throw new HttpRequestException("此版本仅使用本地数据。");

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => Task.FromException<HttpResponseMessage>(new HttpRequestException("此版本仅使用本地数据。"));

        protected override void Dispose(bool disposing)
        {
            if (disposing && ownsHandler) unused?.Dispose();
            base.Dispose(disposing);
        }
    }
}
