/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using FufuLauncher.Activation;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Data.Repositories;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Services;
using FufuLauncher.Services.Background;
using FufuLauncher.ViewModels;
using FufuLauncher.Views;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml;

namespace FufuLauncher;

public partial class App
{
    #region Dependency Injection

    private static IHost CreateHost()
    {
        return Microsoft.Extensions.Hosting.Host.CreateDefaultBuilder()
            .UseContentRoot(AppContext.BaseDirectory)
            .ConfigureHostConfiguration(config =>
            {
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["hostBuilder:reloadConfigOnChange"] = "false"
                });
            })
            .ConfigureServices((context, services) =>
            {
                services.AddTransient<ActivationHandler<LaunchActivatedEventArgs>, DefaultActivationHandler>();

                services.AddSingleton<LocalSettingsRepository>();
                services.AddSingleton<MetadataRepository>();
                services.AddSingleton<AchievementRepository>();

                services.AddSingleton<ILocalSettingsService, LocalSettingsService>();
                services.AddSingleton<IThemeSelectorService, ThemeSelectorService>();
                services.AddSingleton<IAutoThemeColorService, AutoThemeColorService>();

                services.AddSingleton<IBackgroundRenderer, BackgroundRenderer>();

                services.AddSingleton<IActivationService, ActivationService>();
                services.AddSingleton<INavigationService, NavigationService>();
                services.AddSingleton<IFileService, FileService>();

                services.AddSingleton<MainViewModel>();
                services.AddTransient<MainPage>();




                services.AddSingleton<LaunchConfigurationViewModel>();
                services.AddSingleton<QuickFpsConfigurationViewModel>();
                services.AddTransient<SettingsViewModel>();
                services.AddTransient<SettingsPage>();

                services.AddTransient<NullToVisibilityConverter>();
                services.AddTransient<BoolToVisibilityConverter>();
                services.AddTransient<BoolToGlyphConverter>();
                services.AddTransient<IntToVisibilityConverter>();


                services.AddSingleton<IGameLauncherService, GameLauncherService>();
                services.AddSingleton<IGameConfigService, GameConfigService>();

                services.AddSingleton<GameSettingsViewModel>();
                services.AddSingleton<ILauncherService, LauncherService>();
                services.AddSingleton<IAutoClickerService, AutoClickerService>();
                services.AddSingleton<IScreenshotService, ScreenshotService>();
                services.AddSingleton<QuickFpsHotkeyService>();
                services.AddTransient<LanguageSelectionViewModel>();
                services.AddTransient<LanguageSelectionPage>();
                services.AddTransient<AgreementViewModel>();
                services.AddTransient<AgreementPage>();
                services.AddSingleton<IDevBuildDetectionService, DevBuildDetectionService>();
                services.AddSingleton<GamePlayTimeStore>();
                services.AddSingleton<ControlPanelViewModel>();
                services.AddSingleton<IUidLookupService, Services.UID.UidLookupService>();
                services.AddSingleton<Services.UID.BanCheckService>();

                services.AddSingleton<AccountManager>();
                services.AddSingleton<Services.Device.MobileDeviceService>();
                services.AddSingleton<Services.MiHoYo.MiHoYoDeviceStore>();


                services.AddLogging(builder =>
                {
                    builder.ClearProviders();

                    builder.AddDebug();
                    builder.SetMinimumLevel(LogLevel.Information);
                });
                services.AddSingleton<IFilePickerService, FilePickerService>();
                services.AddSingleton<INotificationService, NotificationService>();
                services.AddTransient<PluginViewModel>();
                services.AddTransient<PluginPage>();
                services.AddTransient<IPluginUpdateService, PluginUpdateService>();
                services.AddSingleton<PluginStoreService>();
                services.AddSingleton<LightweightPluginService>();
                services.AddSingleton<PluginGameVersionGuard>();
                services.AddSingleton<PluginConfigGuardService>();
                services.AddSingleton<PluginProvenanceStore>();
                services.AddSingleton<PluginAuditReporter>();
                services.AddSingleton<ConstraintService>();
                services.AddSingleton<LuaPluginInstaller>();
                services.AddSingleton<GameSessionService>();
                services.AddSingleton<Services.PluginMirror.MirrorSiteProvider>();
                services.AddSingleton<Services.PluginMirror.PluginMirrorDownloadService>();
                services.AddSingleton<PluginStoreViewModel>();

                services.AddSingleton<Services.GameServer.GameServerConfigurationService>();


                services.AddSingleton<DeveloperAuthorizationService>();
                services.AddSingleton<Services.CodeSigning.CodeSigningTrustService>();
                services.AddSingleton<Services.CodeSigning.ModTrustGate>();

                services.Configure<LocalSettingsOptions>(
                    context.Configuration.GetSection(nameof(LocalSettingsOptions)));
            })
            .Build();
    }

    #endregion
}