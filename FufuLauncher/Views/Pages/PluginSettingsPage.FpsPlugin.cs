/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Messages;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Services;

namespace FufuLauncher.Views;

public sealed partial class PluginSettingsPage
{
    private bool _hasShownFpsWarning = false;

    private async Task CheckAndShowFpsWarningAsync()
    {
        if (ViewModel.SelectedPluginIndex == 1 && !_hasShownFpsWarning && XamlRoot != null)
        {
            _hasShownFpsWarning = true;

            var localSettings = App.GetService<FufuLauncher.Contracts.Services.ILocalSettingsService>();
            if (localSettings != null)
            {
                var hasDismissedObj = await localSettings.ReadSettingAsync("HasDismissedFpsWarning");
                bool hasDismissed = hasDismissedObj != null && Convert.ToBoolean(hasDismissedObj);

                if (hasDismissed)
                {
                    return;
                }

                var dialog = new ContentDialog
                {
                    Title = "Fps_CompatWarning_Title".GetLocalized(),
                    Content = "Fps_CompatWarning_Content".GetLocalized(),
                    PrimaryButtonText = "GotItBtn".GetLocalized(),
                    DefaultButton = ContentDialogButton.Primary,
                    XamlRoot = XamlRoot
                };

                var checkBox = new CheckBox
                {
                    Content = "Fps_CompatWarning_DontShow".GetLocalized(),
                    Margin = new Thickness(0, 16, 0, 0)
                };

                var stackPanel = new StackPanel();
                stackPanel.Children.Add(new TextBlock
                {
                    Text = dialog.Content.ToString(),
                    TextWrapping = TextWrapping.Wrap
                });
                stackPanel.Children.Add(checkBox);

                dialog.Content = stackPanel;

                await dialog.ShowAsync();

                if (checkBox.IsChecked == true)
                {
                    await localSettings.SaveSettingAsync("HasDismissedFpsWarning", true);
                }
            }
        }
    }
}
