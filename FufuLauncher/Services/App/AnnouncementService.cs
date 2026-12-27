/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using System.Text.Json;
using FufuLauncher.Constants;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Models;

namespace FufuLauncher.Services;

public class AnnouncementService : IAnnouncementService
{
    private readonly HttpClient _httpClient;

    public AnnouncementService()
    {
        _httpClient = new HttpClient();
        _httpClient.Timeout = TimeSpan.FromSeconds(10);
        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("FufuLauncher");
    }

    public async Task<string?> GetCurrentAnnouncementUrlAsync()
    {
        try
        {
            var json = await GetAnnouncementJsonAsync();
            var data = JsonSerializer.Deserialize<AnnouncementData>(json);

            if (data != null && !string.IsNullOrEmpty(data.Info))
            {
                return data.Info;
            }

            return null;
        }
        catch (Exception ex)
        {
            DebugLog.Info("AnnouncementService",
                $"[AnnouncementService] Failed to get current announcement URL: {ex.Message}");
            return null;
        }
    }

    private async Task<string> GetAnnouncementJsonAsync()
    {
        try
        {
            return await _httpClient.GetStringAsync(ApiEndpoints.AnnouncementUrl);
        }
        catch
        {
            return await _httpClient.GetStringAsync(ApiEndpoints.AnnouncementFallbackUrl);
        }
    }
}