using System.Diagnostics;
using Microsoft.Graphics.Canvas;
using Microsoft.Graphics.Canvas.UI;
using Microsoft.Graphics.Canvas.UI.Xaml;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Windows.System;
using Windows.UI;

namespace FufuLauncher.Controls;

/// <summary>One overlay per window, removed after the reveal or the first skip gesture.</summary>
internal sealed class AstraIntro : IDisposable
{
    private readonly Grid _host;
    private readonly CanvasControl _surface = new();
    private readonly Grid _cover = new()
    {
        Background = new SolidColorBrush(Color.FromArgb(255, 12, 8, 29))
    };
    private readonly DispatcherTimer _timeout = new() { Interval = TimeSpan.FromSeconds(3) };
    private readonly Stopwatch _clock = new();
    private readonly Action _reveal;
    private readonly Action _finished;
    private AstraIntroScene? _scene;
    private bool _disposed;
    public bool IsCovering { get; private set; } = true;

    public AstraIntro(Grid host, Action reveal, Action finished)
    {
        _host = host;
        _reveal = reveal;
        _finished = finished;
        Canvas.SetZIndex(_cover, 1500);
        _cover.Children.Add(_surface);
    }

    public void Show()
    {
        _surface.CreateResources += CreateResources;
        _surface.Draw += Draw;
        _cover.PointerPressed += Skip;
        _host.PreviewKeyDown += KeyDown;
        _host.Unloaded += Unloaded;
        _timeout.Tick += Timeout;
        _timeout.Start();
        _host.Children.Add(_cover);
        CompositionTarget.Rendering += Render;
    }

    private void CreateResources(CanvasControl sender, CanvasCreateResourcesEventArgs args)
    {
        try
        {
            _scene?.Dispose();
            _scene = new AstraIntroScene(sender);
        }
        catch (Exception ex)
        {
            StopAfterDraw(ex);
        }
    }

    private void Draw(CanvasControl sender, CanvasDrawEventArgs args)
    {
        if (_disposed || _scene == null) return;
        try
        {
            if (!_clock.IsRunning) _clock.Start();
            _scene.Draw(args.DrawingSession, (float)sender.ActualWidth, (float)sender.ActualHeight,
                (float)_clock.Elapsed.TotalSeconds);
        }
        catch (Exception ex)
        {
            StopAfterDraw(ex);
        }
    }

    private void StopAfterDraw(Exception ex)
    {
        Debug.WriteLine(ex);
        // Removing the surface during a Win2D callback would invalidate its drawing session.
        _surface.DispatcherQueue.TryEnqueue(Dispose);
    }

    private void Render(object? sender, object args)
    {
        if (_disposed) return;
        try
        {
            float t = (float)_clock.Elapsed.TotalSeconds;
            if (t >= AstraIntroScene.Duration)
            {
                Dispose();
                return;
            }
            if (IsCovering && t >= AstraIntroScene.RevealAt)
            {
                IsCovering = false;
                _reveal();
            }
            _cover.Opacity = AstraIntroScene.OpacityAt(t);
            _surface.Invalidate();
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
            Dispose();
        }
    }

    private void KeyDown(object sender, KeyRoutedEventArgs args)
    {
        if (args.Key != VirtualKey.Escape) return;
        args.Handled = true;
        Dispose();
    }

    private void Skip(object sender, PointerRoutedEventArgs args)
    {
        args.Handled = true;
        Dispose();
    }

    private void Timeout(object? sender, object args) => Dispose();
    private void Unloaded(object sender, RoutedEventArgs args) => Dispose();

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        IsCovering = false;
        CompositionTarget.Rendering -= Render;
        _timeout.Stop();
        _timeout.Tick -= Timeout;
        _host.PreviewKeyDown -= KeyDown;
        _host.Unloaded -= Unloaded;
        _cover.PointerPressed -= Skip;
        _surface.Draw -= Draw;
        _surface.CreateResources -= CreateResources;
        _host.Children.Remove(_cover);
        _finished();
        _scene?.Dispose();
        _surface.RemoveFromVisualTree();
    }
}
