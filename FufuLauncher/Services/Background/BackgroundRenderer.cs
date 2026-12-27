/*
Copyright (c) FufuLauncher Dev Team. All rights reserved.
Licensed under the MIT License.
*/

using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Runtime.InteropServices.WindowsRuntime;
using FufuLauncher.Models;
using FufuLauncher.Constants;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using Microsoft.UI.Xaml.Media;
using Windows.Media.Core;
using Windows.Storage.Streams;
using CommunityToolkit.Mvvm.Messaging;

public class BackgroundItem
{
    public string Url
    {
        get;
        set;
    }

    public string PreviewUrl
    {
        get;
        set;
    }

    public bool IsVideo
    {
        get;
        set;
    }

    public string TypeText => IsVideo ? "Background_TypeVideo".GetLocalized() : "Background_TypeImage".GetLocalized();
}

namespace FufuLauncher.Services.Background
{
    public class BackgroundRenderResult
    {
        public bool IsFallback
        {
            get;
            set;
        }

        public ImageSource ImageSource
        {
            get;
            set;
        }

        public MediaSource VideoSource
        {
            get;
            set;
        }

        public InMemoryRandomAccessStream VideoStream
        {
            get;
            set;
        }

        public bool IsVideo
        {
            get;
            set;
        }
    }

    public interface IBackgroundRenderer
    {
        Task<BackgroundRenderResult> GetCustomBackgroundAsync(string filePath);
        Task<BackgroundRenderResult> GetFallbackBackgroundAsync();
        void ClearBackground();
        void ClearCustomBackground();
        void ClearImageCaches();
    }

    public class BackgroundRenderer : IBackgroundRenderer
    {
        private readonly IDevBuildDetectionService _devBuildDetectionService;
        private BackgroundRenderResult? _cachedCustomBackground;
        private BackgroundRenderResult? _cachedFallbackBackground;
        private string? _customBackgroundPath;
        private bool AllowVideoBackground => _devBuildDetectionService.IsDevBuild;

        public BackgroundRenderer(IDevBuildDetectionService devBuildDetectionService)
        {
            _devBuildDetectionService = devBuildDetectionService;
        }

        public async Task<BackgroundRenderResult> GetCustomBackgroundAsync(string filePath)
        {
            if (!Uri.TryCreate(filePath, UriKind.Absolute, out var uri) || !uri.IsFile || uri.IsUnc || !File.Exists(filePath))
                return null;

            if (_cachedCustomBackground != null && filePath == _customBackgroundPath)
                return _cachedCustomBackground;

            try
            {
                var extension = Path.GetExtension(filePath).ToLowerInvariant();
                var isVideo = extension is ".mp4" or ".webm" or ".mkv" or ".avi" or ".mov";

                if (isVideo && !AllowVideoBackground)
                {
                    DebugLog.Info("BackgroundRenderer",
                        $"BackgroundRenderer: Non-dev build, custom video background not allowed: {filePath}");
                    return null;
                }

                BackgroundRenderResult result;
                if (isVideo)
                {
                    var videoSource = MediaSource.CreateFromUri(uri);
                    result = new BackgroundRenderResult { VideoSource = videoSource, IsVideo = true };
                }
                else
                {
                    var bitmap = await BackgroundImageLoader.LoadFileAsync(filePath);
                    result = new BackgroundRenderResult { ImageSource = bitmap, IsVideo = false };
                }

                _cachedCustomBackground = result;
                _customBackgroundPath = filePath;
                return result;
            }
            catch (Exception ex)
            {
                DebugLog.Info("BackgroundRenderer",
                    $"BackgroundRenderer: Custom background load failed - {ex.Message}");
                return null;
            }
        }

        public void ClearBackground() => ClearImageCaches();

        public void ClearCustomBackground()
        {
            _customBackgroundPath = null;
            _cachedCustomBackground = null;
        }

        public void ClearImageCaches()
        {
            ClearCustomBackground();
            _cachedFallbackBackground = null;
        }

        public async Task<BackgroundRenderResult> GetFallbackBackgroundAsync()
        {
            if (_cachedFallbackBackground != null) return _cachedFallbackBackground;
            try
            {
                var bitmap = await BackgroundImageLoader.LoadFallbackAsync();
                return _cachedFallbackBackground = new BackgroundRenderResult
                    { ImageSource = bitmap, IsVideo = false, IsFallback = true };
            }
            catch (Exception ex)
            {
                DebugLog.Info("BackgroundRenderer", $"BackgroundRenderer: Default background load failed - {ex}");
                return null;
            }
        }
    }
}