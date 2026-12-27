/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using System.Diagnostics;
using FufuLauncher.Helpers;
using FufuLauncher.Services.PluginMirror;

namespace FufuLauncher.ViewModels;

public partial class SettingsViewModel
{
    #region 更新与公告

    partial void OnIsPluginMirrorAccelerationEnabledChanged(bool value)
    {
        if (_isInitializing) return;
        _ = _localSettingsService.SaveSettingAsync(PluginMirrorDownloadService.SettingKey, value);
    }

    private static string GetVersionDescription()
    {
        return $"FufuLauncher - {AppVersionHelper.FullVersion}";
    }

    #endregion
}