using FufuLauncher.Contracts.Services;
using FufuLauncher.ViewModels;
using Xunit;

public class IslandSettingsTests
{
    [Fact]
    public async Task FirstUseWaitsForSettingsAndDoesNotWriteTheDefault()
    {
        var store = new Store();
        var island = new IslandSettings(store, () => { });
        Assert.False(island.IsEnabled);
        Assert.False(island.CanChange);
        await island.LoadAsync();
        Assert.True(island.CanChange);
        Assert.True(island.IsEnabled);
        Assert.Empty(store.Values);
    }

    [Fact]
    public async Task SwitchingOffStopsImmediatelyAndBothChoicesSurviveReload()
    {
        var store = new Store();
        int stops = 0;
        var island = new IslandSettings(store, () => stops++);
        await island.LoadAsync();
        island.IsEnabled = false;
        island.IsEnabled = false;
        Assert.Equal(1, stops);

        var reopened = new IslandSettings(store, () => stops++);
        await reopened.LoadAsync();
        Assert.False(reopened.IsEnabled);
        reopened.IsEnabled = true;
        var next = new IslandSettings(store, () => stops++);
        await next.LoadAsync();
        Assert.True(next.IsEnabled);
        Assert.Equal(1, stops);
    }

    [Fact]
    public async Task FailedWriteKeepsSessionChoiceAndShowsWarning()
    {
        var store = new Store { FailWrites = true };
        var island = new IslandSettings(store, () => { });
        await island.LoadAsync();
        island.IsEnabled = false;
        Assert.False(island.IsEnabled);
        Assert.True(island.CanChange);
        Assert.Contains("仅本次生效", island.Description);
        Assert.Empty(store.Values);
        store.FailWrites = false;
        island.IsEnabled = true;
        Assert.DoesNotContain("失败", island.Description);
    }

    private sealed class Store : ILocalSettingsService
    {
        public Dictionary<string, object?> Values { get; } = new();
        public bool FailWrites { get; set; }
        public Task<object?> ReadSettingAsync(string key) => Task.FromResult(Values.GetValueOrDefault(key));
        public Task<bool> TrySaveSettingAsync<T>(string key, T value)
        {
            if (!FailWrites) Values[key] = value;
            return Task.FromResult(!FailWrites);
        }
        public void StartBackgroundLoad() => throw new NotSupportedException();
        public Task SaveSettingAsync<T>(string key, T value) => throw new NotSupportedException();
        public Task RemoveSettingAsync(string key) => throw new NotSupportedException();
        public Task<bool> InvalidateAndReloadAsync() => throw new NotSupportedException();
    }
}
