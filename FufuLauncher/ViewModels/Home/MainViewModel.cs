/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Activation;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Messages;
using FufuLauncher.Models;
using FufuLauncher.Services;
using FufuLauncher.Services.Background;
using Microsoft.UI.Dispatching;
using FufuLauncher.Helpers;

namespace FufuLauncher.ViewModels
{
    public partial class MainViewModel : ObservableRecipient
    {
        #region 服务字段

        private readonly IBackgroundRenderer _backgroundRenderer;
        private readonly IDevBuildDetectionService _devBuildDetectionService;
        private readonly ILocalSettingsService _localSettingsService;
        private readonly IGameLauncherService _gameLauncherService;
        private readonly INotificationService _notificationService;
        private readonly GameSessionService _gameSessionService;
        private readonly DispatcherQueue _dispatcherQueue;
        public IslandSettings Island { get; }

        #endregion

        #region 构造函数与消息订阅

        public MainViewModel(
            IBackgroundRenderer backgroundRenderer,
            IDevBuildDetectionService devBuildDetectionService,
            ILocalSettingsService localSettingsService,
            IGameLauncherService gameLauncherService,
            ILauncherService launcherService,
            INavigationService navigationService,
            INotificationService notificationService,
            GameSessionService gameSessionService)
        {
            _backgroundRenderer = backgroundRenderer;
            _devBuildDetectionService = devBuildDetectionService;
            _localSettingsService = localSettingsService;
            _gameLauncherService = gameLauncherService;
            _notificationService = notificationService;
            _gameSessionService = gameSessionService;
            _dispatcherQueue = App.MainWindow.DispatcherQueue;

            WeakReferenceMessenger.Default.Register<FufuLauncher.Messages.TextStyleChangedMessage>(this, async (r, m) =>
            {
                await LoadTextStylesAsync();
            });

            LoadBackgroundCommand = new AsyncRelayCommand(LoadBackgroundAsync);
            TogglePanelCommand = new RelayCommand(() => IsPanelExpanded = !IsPanelExpanded);
            ToggleInfoCardCommand = new RelayCommand(ToggleInfoCard);
            ToggleBackgroundTypeCommand = new RelayCommand(ToggleBackgroundType);
            LaunchGameCommand =
                new AsyncRelayCommand(() => LaunchGameAsync(false), AsyncRelayCommandOptions.AllowConcurrentExecutions);
            HomeGameCommand =
                new AsyncRelayCommand(() => LaunchGameAsync(true), AsyncRelayCommandOptions.AllowConcurrentExecutions);
            OpenScreenshotFolderCommand = new AsyncRelayCommand(OpenScreenshotFolderAsync);

            OpenPresetManagerCommand = new AsyncRelayCommand(OpenPresetManagerAsync);
            QuickSwitchPresetCommand = new RelayCommand<PresetModel>(QuickSwitchPreset);
            SelectInjectionModuleCommand = new RelayCommand<InjectionModuleInfo>(SelectInjectionModule);

            InitializeInjectionModules();

            WeakReferenceMessenger.Default.Register<GamePathChangedMessage>(this, (r, m) =>
            {
                _dispatcherQueue?.TryEnqueue(() =>
                {
                    UpdateLaunchButtonState();
                });
            });

            Island = new IslandSettings(_localSettingsService, FpsOverlayService.Instance.StopOverlay);
            _ = Island.LoadAsync();
            _gameMonitoringCts = new CancellationTokenSource();
            _ = StartGameMonitoringLoopAsync(_gameMonitoringCts.Token);

            WeakReferenceMessenger.Default.Register<PanelOpacityChangedMessage>(this, (r, m) =>
            {
                _dispatcherQueue.TryEnqueue(() =>
                {
                    _panelOpacityValue = m.Value;
                    UpdatePanelBackgroundBrush();
                });
            });
        }

        #endregion

        #region 生命周期

        public async Task InitializeAsync()
        {
            await LoadTextStylesAsync();
            await LoadUserPreferencesAsync();
            await SwitchToStaticBackgroundOnVersionChangeAsync();
            await LoadCustomBackgroundPathAsync();

            var loadBackgroundTask = LoadBackgroundAsync();
            var getInjectionTask = _gameLauncherService.GetUseInjectionAsync();

            var loadPinnedPresetsTask = LoadPinnedPresetsAsync();

            await Task.WhenAll(
                loadBackgroundTask,
                getInjectionTask,
                loadPinnedPresetsTask
            );

            UseInjection = getInjectionTask.Result;
            await LoadInjectionModuleAsync();

            try
            {
                var savedOpacity = await _localSettingsService.ReadSettingAsync("PanelBackgroundOpacity");
                if (savedOpacity != null)
                {
                    _panelOpacityValue = Convert.ToDouble(savedOpacity);
                }
            }
            catch
            {
            }

            UpdatePanelBackgroundBrush();
            UpdateLaunchButtonState();
        }

        public async Task OnPageReturnedAsync()
        {
            DebugLog.Info("MainViewModel", "[MainViewModel] Page returned, refreshing server config...");

            _cachedProcessNames = null;
            await LoadUserPreferencesAsync();

            var refreshGameTask = ForceRefreshGameStateAsync();
            var loadPinnedPresetsTask = LoadPinnedPresetsAsync();

            await Task.WhenAll(refreshGameTask, loadPinnedPresetsTask);
        }



        public void Cleanup()
        {
            FpsOverlayService.Instance.StopOverlay();
            try
            {
                _gameMonitoringCts?.Cancel();
                _gameMonitoringCts?.Dispose();
            }
            catch
            {
            }

            if (BackgroundVideoPlayer != null)
            {
                try
                {
                    BackgroundVideoPlayer.Pause();
                    BackgroundVideoPlayer = null;
                }
                catch
                {
                }
            }

            WeakReferenceMessenger.Default.UnregisterAll(this);
        }

        #endregion

        #region UI 线程调度

        private Task UpdateUI(Action uiAction)
        {
            if (_dispatcherQueue == null)
            {
                uiAction();
                return Task.CompletedTask;
            }

            return _dispatcherQueue.EnqueueAsync(() => uiAction());
        }

        #endregion
    }
}
