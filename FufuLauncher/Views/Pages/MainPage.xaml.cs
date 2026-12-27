/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using System.ComponentModel;
using System.Diagnostics;
using FufuLauncher.Contracts.Services;
using FufuLauncher.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Navigation;
using FufuLauncher.Helpers;

namespace FufuLauncher.Views;

public sealed partial class MainPage : Page
{
    private void ChooseLocalGameFolder(object sender, RoutedEventArgs e)
        => (App.MainWindow as MainWindow)?.NavigateToGameSettingsPage();

    private bool _isInitialized;

    public MainViewModel ViewModel
    {
        get;
    }

    public MainPage()
    {
        ViewModel = App.GetService<MainViewModel>();
        DataContext = ViewModel;
        InitializeComponent();

        ViewModel.PropertyChanged += ViewModel_PropertyChanged;

        Loaded += (_, _) =>
        {
            LaunchButtonOverlayBorder.Opacity = ViewModel.IsGameRunning ? 0.0 : 1.0;
        };

    }

    #region 页面生命周期

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        if (_isInitialized)
        {
            _ = ViewModel.OnPageReturnedAsync();
        }
    }

    internal void PlayEntrance()
    {
        EntranceStoryboard.Stop();
        RootLayoutGrid.Opacity = 1;
        if (_launchMotion.AnimationEnabled)
            EntranceStoryboard.Begin();
    }

    private async void Page_Loaded(object sender, RoutedEventArgs e)
    {
        // A skipped intro must expose a fully visible, immediately usable page.
        RootLayoutGrid.Opacity = 1;
        if (App.MainWindow is not MainWindow { IntroCoversHome: true })
            PlayEntrance();

        if (!_isInitialized)
        {
            var localSettings = App.GetService<ILocalSettingsService>();
            var accepted = await localSettings.ReadSettingAsync("UserAgreementAccepted");
            if (accepted == null || !Convert.ToBoolean(accepted)) return;
            await ViewModel.InitializeAsync();
            _isInitialized = true;
        }
    }

    private void ViewModel_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainViewModel.IsGameRunning))
        {
            AnimateLaunchButtonOverlay(ViewModel.IsGameRunning ? 0.0 : 1.0);
        }
    }

    private static DoubleAnimation CreateDoubleAnimation(DependencyObject target, string property, double to,
        Duration duration, EasingFunctionBase easing)
    {
        var animation = new DoubleAnimation
        {
            To = to,
            Duration = duration,
            EasingFunction = easing,
            EnableDependentAnimation = true
        };

        Storyboard.SetTarget(animation, target);
        Storyboard.SetTargetProperty(animation, property);
        return animation;
    }

    #endregion
}
