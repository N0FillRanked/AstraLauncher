/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using FufuLauncher.Helpers;

namespace FufuLauncher.Constants
{
    public static class ApiEndpoints
    {
        public static string PluginProxyUrl =>
            $"https://cdn.fufu.skin/dll/FuFuPlugin.zip?v={AppVersionHelper.NumericVersion}";

        public const string PluginRawUrl =
            "https://github.com/CodeCubist/FufuLauncher--Plugins/blob/main/FuFuPlugin.zip?raw=true";

        public const string PluginConfigIniUrl = "https://fufu.skin/config.ini";

        public const string PluginConfigIniFallbackUrl = "https://fu1.fun/config.ini";

        public const string HypCnApi = "https://hyp-api.mihoyo.com/hyp/hyp-connect/api";

        public const string SophonCnApi = "https://downloader-api.mihoyo.com/downloader/sophon_chunk/api";

        public const string HypOsApi = "https://sg-hyp-api.hoyoverse.com/hyp/hyp-connect/api";

        public const string SophonOsApi = "https://sg-downloader-api.hoyoverse.com/downloader/sophon_chunk/api";

        public const string GithubBanAppealUrl =
            "https://github.com/FufuLauncher/FufuLauncher/issues/new?template=ban_appeal.yml";

        public const string PluginStoreBaseUrl = "https://fu1.fun";

        public const string PluginStoreApiPrefix = "/api/v1/plugins";

        public const string PluginStoreListUrl = PluginStoreBaseUrl + PluginStoreApiPrefix + "/list";

        public const string PluginStoreDetailUrl = PluginStoreBaseUrl + PluginStoreApiPrefix + "/detail";

        public const string PluginStoreCategoriesUrl = PluginStoreBaseUrl + PluginStoreApiPrefix + "/categories";

        public const string PluginStoreStatsUrl = PluginStoreBaseUrl + PluginStoreApiPrefix + "/stats";

        public const string PluginStoreLeaderboardUrl = PluginStoreBaseUrl + PluginStoreApiPrefix + "/leaderboard";

        public const string PluginStoreDownloadTokenUrl = PluginStoreBaseUrl + PluginStoreApiPrefix + "/download-token";

        public const string PluginStorePrivateAccessUrl = PluginStoreBaseUrl + PluginStoreApiPrefix + "/private-access";

        public const string TelemetryBaseUrl = "https://data.fufu.skin";

        public const string TelemetryChallengeUrl = TelemetryBaseUrl + "/api/v1/challenge";

        public const string TelemetrySubmitUrl = TelemetryBaseUrl + "/api/v1/telemetry";

        public const string GithubHost = "github.com";

        public const string GhProxyBase = "https://gh-proxy.org";

        public const string UnlockerLiteCdnZipUrl =
            "https://cdn.fufu.skin/dll/YuanShen-UnlockerLite.zip";

        public const string UnlockerLiteReleaseApiUrl =
            "https://api.github.com/repos/FufuLauncher/YuanShen-UnlockerLite/releases/latest";

        public const string UnlockerLiteReleaseZipUrl =
            "https://github.com/FufuLauncher/YuanShen-UnlockerLite/releases/latest/download/YuanShen-UnlockerLite.zip";

        public static string GetPluginFileDownloadUrl(string pluginId) =>
            $"{PluginStoreBaseUrl}/plugins/files/{Uri.EscapeDataString(pluginId)}.zip";

        public const string LoopbackHost = "127.0.0.1";

        public const string LocalhostHost = "localhost";

        public const string HttpLocalhostPrefix = "http://" + LocalhostHost;

        public const string HttpsLocalhostPrefix = "https://" + LocalhostHost;

        public const string TrustedFufuDomain = "fu1.fun";

        public const string TrustedFufuSkinDomain = "fufu.skin";

        public const string TrustedPluginGithubPrefix = "github.com/codecubist";

        public static readonly string[] GitHubHosts =
        [
            GithubHost,
            "raw.githubusercontent.com",
            "objects.githubusercontent.com",
            "releases-assets.githubusercontent.com",
            "codeload.github.com",
            "github.io"
        ];

        public static readonly string[] GitHubHostSuffixes =
        [
            ".github.com",
            ".github.io"
        ];

        public static bool IsGitHubHost(string host)
        {
            foreach (var allowed in GitHubHosts)
            {
                if (host.Equals(allowed, StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            foreach (var suffix in GitHubHostSuffixes)
            {
                if (host.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }

        public static string BuildMirrorUrl(string domain, string originalUrl) =>
            $"https://{domain}/{originalUrl}";
    }
}
