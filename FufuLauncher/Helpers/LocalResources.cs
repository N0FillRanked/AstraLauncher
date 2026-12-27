using System.Text;

namespace FufuLauncher.Helpers;

internal static class LocalResources
{
    internal static async Task<string> ReadAgreementAsync(string appRoot, bool chinese)
    {
        var preferred = chinese ? "CN" : "EN";
        foreach (var language in new[] { preferred, chinese ? "EN" : "CN" })
        {
            var path = Path.Combine(appRoot, "Agreements", language + "-UserAgreement.txt");
            if (!IsLocalFile(appRoot, path)) continue;
            var text = await File.ReadAllTextAsync(path, Encoding.UTF8);
            if (!string.IsNullOrWhiteSpace(text)) return text.ReplaceLineEndings("\n").Trim();
        }
        return string.Empty;
    }

    internal static Uri? HelpImage(string appRoot, string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        if (Uri.TryCreate(value, UriKind.Absolute, out var uri))
        {
            if (uri.Scheme == "ms-appx" && uri.Host.Length == 0) return uri;
            if (!uri.IsFile || uri.IsUnc || uri.Host.Length != 0) return null;
            value = uri.LocalPath;
        }

        var path = Path.GetFullPath(value, appRoot);
        return IsLocalFile(appRoot, path) ? new Uri(path) : null;
    }

    private static bool IsLocalFile(string root, string path)
    {
        var prefix = Path.TrimEndingDirectorySeparator(Path.GetFullPath(root)) + Path.DirectorySeparatorChar;
        if (!path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) || new Uri(path).IsUnc)
            return false;
        if (new DriveInfo(Path.GetPathRoot(path)!).DriveType is not (DriveType.Fixed or DriveType.Removable))
            return false;

        // Reject links and junctions before descending into their targets.
        var current = Path.GetPathRoot(path)!;
        foreach (var part in path[current.Length..].Split(Path.DirectorySeparatorChar))
        {
            current = Path.Combine(current, part);
            if (!Path.Exists(current) || File.GetAttributes(current).HasFlag(FileAttributes.ReparsePoint))
                return false;
        }
        return File.Exists(path);
    }
}
