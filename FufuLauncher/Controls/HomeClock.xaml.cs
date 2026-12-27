using System.Globalization;
using FufuLauncher.Helpers;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Animation;

namespace FufuLauncher.Controls;

public sealed partial class HomeClock : UserControl
{
    private readonly DispatcherTimer _timer = new();

    private int _pressCount;
    private long _firstPress;
    private Storyboard Starlight => (Storyboard)Root.Resources["Starlight"];

    private void OnClockPressed(object sender, PointerRoutedEventArgs args)
    {
        if (!args.GetCurrentPoint(ClockFace).Properties.IsLeftButtonPressed ||
            Starlight.GetCurrentState() != ClockState.Stopped) return;

        var now = Environment.TickCount64;
        if (_pressCount == 0 || now - _firstPress > 2500)
        {
            _firstPress = now;
            _pressCount = 0;
        }
        if (++_pressCount < 5) return;
        _pressCount = 0;
        Starlight.Begin();
    }

    private void OnStarlightEnded(object? sender, object args) => Starlight.Stop();

    public HomeClock()
    {
        InitializeComponent();
        Starlight.Completed += OnStarlightEnded;
        _timer.Tick += (_, _) => Refresh();
    }

    private void OnLoaded(object sender, RoutedEventArgs args)
    {
        App.MainWindow.Activated += OnActivated;
        Refresh();
    }

    private void OnUnloaded(object sender, RoutedEventArgs args)
    {
        App.MainWindow.Activated -= OnActivated;
        _pressCount = 0;
        Starlight.Stop();
        _timer.Stop();
    }

    private void OnActivated(object sender, WindowActivatedEventArgs args)
    {
        if (args.WindowActivationState != WindowActivationState.Deactivated) Refresh();
    }

    private void Refresh()
    {
        _timer.Stop();
        var now = DateTime.Now;
        Display(now);
        // Align to the next local minute after navigation, sleep, or a clock change.
        _timer.Interval = TimeSpan.FromMinutes(1) - TimeSpan.FromTicks(now.Ticks % TimeSpan.TicksPerMinute);
        _timer.Start();
    }

    private void Display(DateTime now)
    {
        LocalTimeText.Text = now.ToString("HH:mm", CultureInfo.InvariantCulture);
        var greeting = now.Hour switch
        {
            >= 5 and < 11 => "HomeGreeting_Morning",
            >= 11 and < 14 => "HomeGreeting_Noon",
            >= 14 and < 18 => "HomeGreeting_Afternoon",
            _ => "HomeGreeting_Evening"
        };
        GreetingText.Text = greeting.GetLocalized();
        bool night = greeting == "HomeGreeting_Evening";
        Moon.Visibility = night ? Visibility.Visible : Visibility.Collapsed;
        Sun.Visibility = night ? Visibility.Collapsed : Visibility.Visible;
    }
}
