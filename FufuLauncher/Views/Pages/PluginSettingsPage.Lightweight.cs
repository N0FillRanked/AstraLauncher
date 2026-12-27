/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using FufuLauncher.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace FufuLauncher.Views;

public sealed partial class PluginSettingsPage
{
    private void SyncModeTabs()
    {
        StandardModeTabButton.IsChecked = !ViewModel.IsLightweightMode;
        LightweightModeTabButton.IsChecked = ViewModel.IsLightweightMode;
    }

    private async void OnLightweightModeTabClick(object sender, RoutedEventArgs e)
    {
        if (ViewModel.IsLightweightMode)
        {
            SyncModeTabs();
            return;
        }

        if (!await ConfirmModeSwitchAsync("LightweightMode_EnterTitle", "LightweightMode_EnterContent",
                "LightweightMode_EnterConfirm"))
        {
            SyncModeTabs();
            return;
        }

        if (!File.Exists(LightweightPluginService.LitePluginDllPath) &&
            LightweightPluginService.FindLitePluginDisabledPath() == null)
        {
            SyncModeTabs();
            ShowMissingLitePlugin();
            return;
        }

        var service = App.GetService<LightweightPluginService>();
        LightweightPluginService.DisableMainPluginIfPresent();
        await service.SetLightweightModeAsync(true);

        ApplyModeChange();
        WeakReferenceMessenger.Default.Send(new NotificationMessage(
            "Success".GetLocalized(),
            "LightweightMode_EnterSuccess".GetLocalized(),
            NotificationType.Success));
    }

    private async void OnStandardModeTabClick(object sender, RoutedEventArgs e)
    {
        if (!ViewModel.IsLightweightMode)
        {
            SyncModeTabs();
            return;
        }

        if (App.GetService<ConstraintService>().IsRestricted)
        {
            SyncModeTabs();
            await ShowConstraintBlockedDialogAsync(showModeSwitchExplanation: true);
            return;
        }

        if (!await ConfirmModeSwitchAsync("LightweightMode_ExitTitle", "LightweightMode_ExitContent",
                "LightweightMode_ExitConfirm"))
        {
            SyncModeTabs();
            return;
        }

        var service = App.GetService<LightweightPluginService>();
        await service.SetLightweightModeAsync(false);

        LightweightPluginService.DisableLitePluginIfPresent();
        bool mainPluginRestored = LightweightPluginService.TryEnableMainPlugin();

        ApplyModeChange();

        WeakReferenceMessenger.Default.Send(new NotificationMessage(
            "Success".GetLocalized(),
            mainPluginRestored
                ? "LightweightMode_ExitSuccess".GetLocalized()
                : "LightweightMode_ExitSuccessNoMain".GetLocalized(),
            mainPluginRestored ? NotificationType.Success : NotificationType.Warning));
    }

    private static void ShowMissingLitePlugin()
    {
        WeakReferenceMessenger.Default.Send(new NotificationMessage(
            "LightweightMode_LiteMissing_Title".GetLocalized(),
            "LightweightMode_LiteMissing_Content".GetLocalized(), NotificationType.Warning));
    }

    private void ApplyModeChange()
    {
        ViewModel.RefreshModeState();
        RestartMainPluginWatcher();
        SyncModeTabs();

        _hasShownMainPluginMissingWarning = false;
        ShowMainPluginMissingWarningIfNeeded();
    }

    private async Task<bool> ConfirmModeSwitchAsync(string titleKey, string contentKey, string primaryKey)
    {
        var dialog = new ContentDialog
        {
            Title = titleKey.GetLocalized(),
            Content = contentKey.GetLocalized(),
            PrimaryButtonText = primaryKey.GetLocalized(),
            CloseButtonText = "CancelBtn".GetLocalized(),
            DefaultButton = ContentDialogButton.Primary,
            XamlRoot = XamlRoot
        };

        return await dialog.ShowAsync() == ContentDialogResult.Primary;
    }
}
