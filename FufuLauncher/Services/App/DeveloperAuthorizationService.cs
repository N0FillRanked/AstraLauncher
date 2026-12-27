/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using FufuLauncher.Helpers;
using FufuLauncher.Models;

namespace FufuLauncher.Services;

public sealed class DevVerifyStatusResult
{
    public bool Ok { get; init; }
    public int HttpStatusCode { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public bool Authorized { get; init; }
    public string Status { get; init; } = "unknown";
}

public sealed class DevApplySubmissionData
{
    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;
}

public sealed partial class DeveloperAuthorizationService
{
    [GeneratedRegex("^[0-9A-Fa-f]{32}$", RegexOptions.CultureInvariant)]
    private static partial Regex HwidHexRegex();

    [GeneratedRegex("^[1-9]\\d{8,9}$", RegexOptions.CultureInvariant)]
    private static partial Regex UidDigitsRegex();

    private bool _hasChecked;
    private bool _isAuthorized;

    public bool IsTemporaryAuthorized
    {
        get;
        set;
    }

    public static bool IsValidHwid(string? hwid)
    {
        if (string.IsNullOrWhiteSpace(hwid) || string.Equals(hwid.Trim(), "Unknown", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return HwidHexRegex().IsMatch(hwid.Trim());
    }

    public async Task<bool> IsAuthorizedAsync()
    {
        if (IsTemporaryAuthorized)
        {
            return true;
        }

        if (_hasChecked && _isAuthorized)
        {
            return true;
        }

        string hwid = await Task.Run(SystemEnvironmentHelper.GetHwid).ConfigureAwait(false);
        if (!IsValidHwid(hwid))
        {
            _hasChecked = true;
            _isAuthorized = false;
            return false;
        }

        var status = await GetVerificationStatusAsync(hwid).ConfigureAwait(false);
        _hasChecked = true;
        _isAuthorized = status.Ok && status.Authorized;
        return _isAuthorized;
    }

    // Offline builds cannot acquire or verify new developer authorizations.
    private static Task<DevVerifyStatusResult> GetVerificationStatusAsync(string hwid) =>
        Task.FromResult(new DevVerifyStatusResult { Ok = false, Authorized = false, Code = "OFFLINE" });
}
