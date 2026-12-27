using System.Xml.Linq;
using Xunit;

namespace FufuLauncher.Tests;

public sealed class LocalEditionTests
{
    private static string Project
    {
        get
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, "FufuLauncher.sln")))
                dir = dir.Parent;
            return Path.Combine(dir?.FullName ?? throw new DirectoryNotFoundException(), "FufuLauncher");
        }
    }

    [Fact]
    public void TrayLaunchLabelIsAvailableInEveryLanguage()
    {
        var tray = File.ReadAllText(Path.Combine(Project, "Tray", "TrayContextMenu.xaml"));
        Assert.Contains("Key=TrayStartGame", tray);
        var resources = Directory.GetFiles(Path.Combine(Project, "Strings"), "Resources.resw", SearchOption.AllDirectories);
        Assert.NotEmpty(resources);
        foreach (var file in resources)
        {
            var entries = XDocument.Load(file).Descendants("data");
            var label = Assert.Single(entries, e => (string?)e.Attribute("name") == "TrayStartGame");
            Assert.False(string.IsNullOrWhiteSpace(label.Element("value")?.Value), file);
        }
    }

    [Fact]
    public void OnlyLocalNavigationRemains()
    {
        var window = XDocument.Load(Path.Combine(Project, "MainWindow.xaml"));
        var tags = window.Descendants().Where(e => e.Name.LocalName == "NavigationViewItem")
            .Select(e => ((string?)e.Attribute("Tag"))?.Split('.').Last()).ToArray();
        Assert.Equal(new[] { "MainViewModel", "PlayTimeStatistics", "PluginSettingsViewModel", "PluginViewModel", "SettingsViewModel" }, tags);
    }

    [Fact]
    public void RemoteModulesAreNotPackagedAsPages()
    {
        foreach (var name in new[] { "ControlPanelPage", "GameSettingsPage", "AccountPage", "OtherPage", "PluginStorePage", "HelpPage" })
            Assert.False(File.Exists(Path.Combine(Project, "Views", "Pages", name + ".xaml")));
    }

    [Fact]
    public void LaunchDiagnosticsDoNotInterpolateLoginArguments()
    {
        var dir = Path.Combine(Project, "Services", "Game");
        var files = Directory.GetFiles(dir, "GameLauncherService*.cs");
        Assert.NotEmpty(files);
        foreach (var file in files)
        {
            var source = File.ReadAllText(file);
            Assert.DoesNotMatch(@"(?is)\b(?:log|logBuilder)\.Append(?:Line)?\s*\([^;]*\{(?:args|arguments|authTicket|ticketResult)\b", source);
        }
    }
}
