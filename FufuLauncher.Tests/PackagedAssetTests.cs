using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using FufuLauncher.Services;
using Xunit;

namespace FufuLauncher.Tests;

[CollectionDefinition("Packaged assets", DisableParallelization = true)]
public sealed class AssetCollection { }

[Collection("Packaged assets")]
public class PackagedAssetTests
{
    [Fact]
    public async Task OriginalManifestPassesAndEmptyManifestReportsFormatError()
    {
        var file = Path.Combine(AppContext.BaseDirectory, "Assets", "Launcher", "hash.txt");
        var bytes = await File.ReadAllBytesAsync(file);
        var messages = new List<NotificationMessage>();
        WeakReferenceMessenger.Default.Register<NotificationMessage>(this, (_, msg) => messages.Add(msg));
        try
        {
            await HashValidationService.ValidateFilesAsync();
            Assert.Empty(messages);
            await File.WriteAllBytesAsync(file, new byte[] { 0xef, 0xbb, 0xbf });
            await HashValidationService.ValidateFilesAsync();
            Assert.Equal("HashCheck_FormatError", Assert.Single(messages).Message);
            messages.Clear();
            await File.WriteAllTextAsync(file, "\n" + new string('0', 128));
            await HashValidationService.ValidateFilesAsync();
            Assert.Equal("HashCheck_NotPassed", Assert.Single(messages).Title);
        }
        finally
        {
            WeakReferenceMessenger.Default.UnregisterAll(this);
            await File.WriteAllBytesAsync(file, bytes);
        }
    }

    [Fact]
    public void MainPluginDefaultsToEnabledWithoutLoadingCode()
    {
        var dir = new DirectoryInfo(Path.Combine(AppContext.BaseDirectory, "Plugins", "FuFuPlugin"));
        var file = Assert.Single(dir.GetFiles("FufuLauncher.UnlockerIsland*"));
        Assert.Equal("FufuLauncher.UnlockerIsland.dll", file.Name);
        Assert.Equal(file.FullName, LocalPluginInventory.FindBinary(dir)?.FullName);
        Assert.True(LocalPluginInventory.IsEnabledFile(file));
    }

    [Fact]
    public void DisabledPluginIsVisibleWithoutLoadingCode()
    {
        var dir = Directory.CreateTempSubdirectory("Astra-Inventory-");
        try
        {
            const string name = "FufuLauncher.UnlockerIsland.dll.disabled";
            File.WriteAllBytes(Path.Combine(dir.FullName, name), Array.Empty<byte>());
            var file = LocalPluginInventory.FindBinary(dir);
            Assert.NotNull(file);
            Assert.Equal(name, file.Name);
            Assert.False(LocalPluginInventory.IsEnabledFile(file));
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void ConfigAloneIsNotAnInstalledPlugin()
    {
        var dir = Directory.CreateTempSubdirectory("R3-Inventory-");
        try
        {
            File.WriteAllText(Path.Combine(dir.FullName, "config.ini"), "[General]");
            Assert.Null(LocalPluginInventory.FindBinary(dir));
            File.WriteAllText(Path.Combine(dir.FullName, "old.disabled"), "");
            File.WriteAllText(Path.Combine(dir.FullName, "current.DLL"), "");
            var active = LocalPluginInventory.FindBinary(dir);
            Assert.NotNull(active);
            Assert.True(LocalPluginInventory.IsEnabledFile(active));
        }
        finally { dir.Delete(true); }
    }
}
