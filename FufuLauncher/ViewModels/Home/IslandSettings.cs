using CommunityToolkit.Mvvm.ComponentModel;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;

namespace FufuLauncher.ViewModels;

public sealed class IslandSettings(ILocalSettingsService settings, Action stopOverlay) : ObservableObject
{
    private const string Key = "IslandEnabled";
    private const string Hint = "在游戏顶部显示时间和帧率";
    private bool _enabled;
    private bool _canChange;
    private string _description = Hint;

    public bool CanChange
    {
        get => _canChange;
        private set => SetProperty(ref _canChange, value);
    }

    public string Description
    {
        get => _description;
        private set => SetProperty(ref _description, value);
    }

    public bool IsEnabled
    {
        get => _enabled;
        set
        {
            if (!CanChange || !SetProperty(ref _enabled, value)) return;
            if (!value) stopOverlay();
            _ = SaveAsync(value);
        }
    }

    internal async Task LoadAsync()
    {
        try
        {
            // Keep the previous default for installations without a preference.
            var enabled = await settings.ReadSettingAsync(Key) is not false;
            SetProperty(ref _enabled, enabled, nameof(IsEnabled));
        }
        catch (Exception ex)
        {
            DebugLog.Info("Island", ex.Message);
            Description = "读取设置失败，暂时关闭";
        }
        finally { CanChange = true; }
    }

    private async Task SaveAsync(bool enabled)
    {
        CanChange = false;
        var saved = false;
        try { saved = await settings.TrySaveSettingAsync(Key, enabled); }
        catch (Exception ex) { DebugLog.Info("Island", ex.Message); }
        finally
        {
            Description = saved ? Hint : "保存失败，仅本次生效";
            CanChange = true;
        }
    }
}
