/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/
using System.Diagnostics;
using System.Runtime.InteropServices;
using FufuLauncher.Helpers;
using Forms = System.Windows.Forms;

namespace FufuLauncher.Services;

internal sealed class FpsOverlayService
{
    public static FpsOverlayService Instance { get; } = new();
    private readonly object _gate = new();
    private IslandWindow? _active;

    public void TrackForeground(IReadOnlyList<string> processNames)
    {
        try
        {
            int pid = IslandWindow.ForegroundPid();
            if (pid <= 0 || pid == Environment.ProcessId) { StopOverlay(); return; }
            lock (_gate)
            {
                if (_active?.Pid == pid) return;
                StopOverlay();
                using var candidate = Process.GetProcessById(pid);
                if (!processNames.Contains(candidate.ProcessName, StringComparer.OrdinalIgnoreCase)) return;
                var window = new IslandWindow(pid);
                var thread = new Thread(() => Run(window)) { IsBackground = true, Name = "Astra Island" };
                thread.SetApartmentState(ApartmentState.STA);
                thread.Start();
                _active = window;
            }
        }
        catch (ArgumentException) { } // Window closed between the foreground query and PID lookup.
        catch (Exception ex) { DebugLog.Info("Island", ex.Message); }
    }

    private void Run(IslandWindow window)
    {
        try { window.Run(); }
        catch (Exception ex) { DebugLog.Info("Island", ex.Message); }
        finally
        {
            lock (_gate)
                if (_active == window) _active = null;
        }
    }

    public void StopOverlay()
    {
        lock (_gate)
        {
            _active?.RequestStop();
            _active = null;
        }
    }
}

internal sealed class IslandWindow(int pid) : Forms.NativeWindow
{
    public int Pid { get; } = pid;
    private volatile bool _stopping;
    private readonly Stopwatch _motion = new();
    private float _progress;
    private long _nextSample;
    private int? _fps;
    private const int Layered = 0x80000, Transparent = 0x20, NoActivate = 0x08000000,
        ToolWindow = 0x80, Topmost = 8, Popup = unchecked((int)0x80000000);
    private const int WmMouseActivate = 0x21, WmNcHitTest = 0x84;

    public void RequestStop() => _stopping = true;

    internal static int ForegroundPid()
    {
        GetWindowThreadProcessId(GetForegroundWindow(), out int id);
        return id;
    }

    protected override void WndProc(ref Forms.Message message)
    {
        if (message.Msg == WmNcHitTest) { message.Result = -1; return; } // HTTRANSPARENT
        if (message.Msg == WmMouseActivate) { message.Result = 3; return; } // MA_NOACTIVATE
        base.WndProc(ref message);
    }

    public void Run()
    {
        if (_stopping) return;
        using var timer = new Forms.Timer { Interval = 15 };
        using var counter = new PresentCounter(Pid);
        bool animate = Forms.SystemInformation.IsMenuAnimationEnabled &&
            new Windows.UI.ViewManagement.UISettings().AnimationsEnabled;
        CreateHandle(new Forms.CreateParams
        {
            Caption = "Astra Launcher", Style = Popup,
            ExStyle = Layered | Transparent | NoActivate | ToolWindow | Topmost
        });
        try
        {
            _motion.Start();
            timer.Tick += (_, _) =>
            {
                try
                {
                    if (!Tick(counter, animate)) Forms.Application.ExitThread();
                    else timer.Interval = _progress >= 1 && !_stopping ? 125 : 15;
                }
                catch (Exception ex)
                {
                    DebugLog.Info("Island", ex.Message);
                    Forms.Application.ExitThread();
                }
            };
            timer.Start();
            Forms.Application.Run();
        }
        finally
        {
            timer.Stop();
            DestroyHandle();
        }
    }

    private System.Drawing.Rectangle _client;
    private float _scale;
    private bool Tick(PresentCounter counter, bool animate)
    {
        var game = GetForegroundWindow();
        GetWindowThreadProcessId(game, out int current);
        bool moved = false;
        if (!_stopping && current == Pid && game != 0 && !IsIconic(game) && GetClientRect(game, out var area))
        {
            System.Drawing.Point start = default;
            if (!ClientToScreen(game, ref start) || area.Right < 200 || area.Bottom < 90) return false;
            var bounds = new System.Drawing.Rectangle(start.X, start.Y, area.Right, area.Bottom);
            float scale = Math.Min(Math.Max(1, GetDpiForWindow(game) / 96f), (area.Right - 16) / 300f);
            moved = _client != bounds || scale != _scale;
            _client = bounds;
            _scale = scale;
        }
        else _stopping = true;

        float elapsed = (float)_motion.Elapsed.TotalMilliseconds;
        _motion.Restart();
        float oldProgress = _progress;
        _progress = animate ? Math.Clamp(_progress + (_stopping ? -elapsed / 180 : elapsed / 310), 0, 1)
                            : (_stopping ? 0 : 1);
        if (_progress <= 0 || _client.IsEmpty) return false;
        long now = Environment.TickCount64;
        bool sample = now >= _nextSample;
        if (sample)
        {
            _fps = counter.Sample();
            _nextSample = now + 1000;
        }
        if (!moved && !sample && oldProgress == _progress) return true;
        float open = 1 - MathF.Pow(1 - _progress, 3);
        using var bitmap = IslandPainter.Draw(_scale, open, DateTime.Now, _fps);
        var origin = new System.Drawing.Point(_client.Left + (_client.Width - bitmap.Width) / 2,
            _client.Top + (int)Math.Round(_scale * (10 - 20 * (1 - open))));
        Publish(bitmap, origin, (byte)(open * 255));
        if (oldProgress == 0) ShowWindow(Handle, 4); // SW_SHOWNOACTIVATE
        return true;
    }

    private void Publish(System.Drawing.Bitmap bitmap, System.Drawing.Point origin, byte opacity)
    {
        nint dc = CreateCompatibleDC(0);
        if (dc == 0) throw new System.ComponentModel.Win32Exception();
        nint image = 0, previous = 0;
        try
        {
            image = bitmap.GetHbitmap(System.Drawing.Color.FromArgb(0));
            previous = SelectObject(dc, image);
            var size = bitmap.Size;
            System.Drawing.Point source = default;
            var blend = new Blend { Alpha = opacity, Format = 1 };
            if (!UpdateLayeredWindow(Handle, 0, ref origin, ref size, dc, ref source, 0, ref blend, 2))
                throw new System.ComponentModel.Win32Exception();
        }
        finally
        {
            if (previous != 0) SelectObject(dc, previous);
            if (image != 0) DeleteObject(image);
            DeleteDC(dc);
        }
    }

    [StructLayout(LayoutKind.Sequential)] private struct Rect { public int Left, Top, Right, Bottom; }
    [StructLayout(LayoutKind.Sequential)] private struct Blend { public byte Op, Flags, Alpha, Format; }
    [DllImport("user32.dll")] private static extern nint GetForegroundWindow();
    [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(nint window, out int pid);
    [DllImport("user32.dll")] private static extern bool GetClientRect(nint window, out Rect area);
    [DllImport("user32.dll")] private static extern bool ClientToScreen(nint window, ref System.Drawing.Point point);
    [DllImport("user32.dll")] private static extern bool IsIconic(nint window);
    [DllImport("user32.dll")] private static extern uint GetDpiForWindow(nint window);
    [DllImport("user32.dll")] private static extern bool ShowWindow(nint window, int command);
    [DllImport("user32.dll", SetLastError = true)] private static extern bool UpdateLayeredWindow(nint window,
        nint destination, ref System.Drawing.Point origin, ref System.Drawing.Size size, nint dc,
        ref System.Drawing.Point source, uint colorKey, ref Blend blend, uint flags);
    [DllImport("gdi32.dll", SetLastError = true)] private static extern nint CreateCompatibleDC(nint dc);
    [DllImport("gdi32.dll")] private static extern bool DeleteDC(nint dc);
    [DllImport("gdi32.dll")] private static extern nint SelectObject(nint dc, nint image);
    [DllImport("gdi32.dll")] private static extern bool DeleteObject(nint image);
}
