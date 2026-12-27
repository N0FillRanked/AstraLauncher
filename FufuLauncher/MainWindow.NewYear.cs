using FufuLauncher.Controls;
using FufuLauncher.Helpers;
using FufuLauncher.Services;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace FufuLauncher;

public sealed partial class MainWindow
{
    private readonly NewYearSchedule _newYearSchedule;
    private readonly DispatcherTimer _newYearTimer = new();
    private bool _newYearWindowActive;

    private void OnNewYearActivation(object sender, WindowActivatedEventArgs args)
    {
        _newYearWindowActive = args.WindowActivationState != WindowActivationState.Deactivated;
        CheckNewYear();
    }

    private bool CanShowNewYear => !_isExit && _newYearWindowActive && _isMainUiLoaded &&
        RootGrid.IsLoaded && _intro is null && AppWindow.IsVisible &&
        AppWindow.Presenter is not OverlappedPresenter { State: OverlappedPresenterState.Minimized };

    private async void CheckNewYear()
    {
        _newYearTimer.Stop();
        if (!CanShowNewYear) return;
        try
        {
            var now = DateTimeOffset.Now;
            var midnight = new DateTimeOffset(now.Date.AddDays(1));
            _newYearTimer.Interval = midnight - now + TimeSpan.FromMilliseconds(100);
            _newYearTimer.Start();
            await _newYearSchedule.CheckAsync(now.LocalDateTime, holiday =>
            {
                if (!CanShowNewYear || DateTime.Today != now.Date) return false;
                var greeting = new NewYearGreeting();
                Canvas.SetZIndex(greeting, 900);
                RootGrid.Children.Add(greeting);
                greeting.Show(now.Year, holiday, settings.AnimationsEnabled);
                return true;
            });
        }
        catch (Exception ex)
        {
            DebugLog.Info("NewYear", $"Greeting unavailable: {ex.Message}");
        }
    }
}
