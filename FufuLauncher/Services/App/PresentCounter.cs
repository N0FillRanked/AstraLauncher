using Microsoft.Diagnostics.Tracing.Session;
using FufuLauncher.Helpers;

namespace FufuLauncher.Services;

// Count DXGI submissions from the foreground game, never the overlay's own refresh rate.
internal sealed class PresentCounter : IDisposable
{
    private static readonly Guid Dxgi = new("CA11C036-0102-4A2D-A6AD-F03CFED5D3C9");
    private readonly CancellationTokenSource _stop = new();
    private readonly PresentWindow _window = new();

    public PresentCounter(int pid)
    {
        var token = _stop.Token;
        var worker = new Thread(() => Collect(pid, token)) { Name = "Astra DXGI", IsBackground = true };
        worker.Start();
    }

    private void Collect(int pid, CancellationToken token)
    {
        try
        {
            if (token.IsCancellationRequested) return;
            using var session = new TraceEventSession($"AstraIsland-{Environment.ProcessId}-{Guid.NewGuid():N}");
            session.EnableProvider(Dxgi, options: new TraceEventProviderOptions
            {
                ProcessIDFilter = new[] { pid },
                EventIDsToEnable = new[] { 42 }
            });
            var source = session.Source;
            source.Dynamic.All += data =>
            {
                if (data.ProcessID != pid || data.ProviderGuid != Dxgi || (int)data.ID != 42) return;
                var flags = data.PayloadByName("Flags");
                if (flags != null && (Convert.ToUInt32(flags) & 1) != 0) return; // DXGI_PRESENT_TEST
                _window.Record(Convert.ToUInt64(data.PayloadByName("pIDXGISwapChain")), data.TimeStampRelativeMSec);
            };
            using var registration = token.Register(() => session.Stop(noThrow: true));
            if (!token.IsCancellationRequested) source.Process();
        }
        catch (Exception ex)
        {
            if (!token.IsCancellationRequested) DebugLog.Info("Island", $"FPS unavailable: {ex.Message}");
        }
    }

    public int? Sample() => _window.Sample();

    public void Dispose()
    {
        _stop.Cancel();
        _stop.Dispose();
    }
}

internal sealed class PresentWindow
{
    private readonly Queue<(ulong Chain, double Time)> _frames = new();
    private long _lastReceived;

    internal void Record(ulong chain, double timestamp)
    {
        lock (_frames)
        {
            _lastReceived = Environment.TickCount64;
            while (_frames.Count > 0 && _frames.Peek().Time < timestamp - 1000) _frames.Dequeue();
            _frames.Enqueue((chain, timestamp));
        }
    }

    internal int? Sample()
    {
        lock (_frames)
        {
            if (_frames.Count < 2 || Environment.TickCount64 - _lastReceived > 2500) return null;
            // Multiple swap chains can present in one process. Use the busiest one.
            var main = _frames.GroupBy(f => f.Chain).MaxBy(group => group.Count())!;
            var duration = main.Last().Time - main.First().Time;
            if (duration < 200) return null;
            return (int)Math.Round(1000 * (main.Count() - 1) / duration);
        }
    }
}
