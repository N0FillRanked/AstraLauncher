namespace FufuLauncher.Helpers;

internal static class LocalPluginInventory
{
    // Read file names only. Never load a plugin to collect inventory.
    internal static bool IsEnabledFile(FileInfo file) =>
        file.Name.EndsWith(".dll", StringComparison.OrdinalIgnoreCase);

    internal static FileInfo? FindBinary(DirectoryInfo directory)
    {
        var files = directory.GetFiles().OrderBy(f => f.Name, StringComparer.OrdinalIgnoreCase).ToArray();
        return files.FirstOrDefault(IsEnabledFile)
            ?? files.FirstOrDefault(f => f.Name.EndsWith(".dll.disabled", StringComparison.OrdinalIgnoreCase))
            ?? files.FirstOrDefault(f => f.Name.EndsWith(".disabled", StringComparison.OrdinalIgnoreCase));
    }
}
