using Xunit;
public class TransportTests
{
    private sealed class Probe : HttpMessageHandler
    {
        public int Count;
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Count++;
            return Task.FromResult(new HttpResponseMessage());
        }
    }

    [Fact]
    public async Task RequestsFailBeforeTheTransportIsUsed()
    {
        var probe = new Probe();
        using System.Net.Http.HttpClient client = new HttpClient(probe);
        const string url = "https://example.invalid/";
        await Assert.ThrowsAsync<HttpRequestException>(() => client.GetStringAsync(url));
        await Assert.ThrowsAsync<HttpRequestException>(() => client.PostAsync(url, null));
        await Assert.ThrowsAsync<HttpRequestException>(() => client.GetStreamAsync(url));
        Assert.Throws<HttpRequestException>(() => client.Send(new(HttpMethod.Get, url)));
        Assert.Equal(0, probe.Count);
    }
}