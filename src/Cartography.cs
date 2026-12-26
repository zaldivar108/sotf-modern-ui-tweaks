using System;
using RedLoader;
using Sons.Gameplay.GPS;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

namespace ModernUiTweaks;

/// <summary>Finds the GPS tracker's map picture in the running game. Nothing is copied out of the game files.</summary>
internal static class Cartography
{
    private const string TrackerPrefab = "GPSTrackerInventory";
    private const float RetrySeconds = 1f;

    private static Texture2D? _texture;
    private static AsyncOperationHandle<GameObject>? _loading;
    private static bool _reportedMissing;
    private static float _nextCheck;

    public static bool Ready => _texture != null;
    public static Texture2D? Texture => _texture;

    /// <summary>Returns true on the frame the map becomes available.</summary>
    public static bool Tick()
    {
        if (Time.unscaledTime < _nextCheck)
        {
            return false;
        }

        _nextCheck = Time.unscaledTime + RetrySeconds;
        if (_texture != null)
        {
            KeepSharp(_texture);
            return false;
        }

        _texture = FromLoadedTrackers() ?? FromGameAssets();
        if (_texture == null)
        {
            return false;
        }

        KeepSharp(_texture);
        RLog.Msg($"[ModernUiTweaks] Using the game's map: {_texture.name}, {_texture.width}x{_texture.height}.");
        return true;
    }

    /// <summary>The game streams this picture in at low detail while the tracker is put away.</summary>
    private static void KeepSharp(Texture2D texture) => texture.requestedMipmapLevel = 0;

    private static Texture2D? FromLoadedTrackers()
    {
        foreach (GPSTrackerSystem tracker in Resources.FindObjectsOfTypeAll<GPSTrackerSystem>())
        {
            if (MapOf(tracker) is { } texture)
            {
                return texture;
            }
        }

        return null;
    }

    private static Texture2D? FromGameAssets()
    {
        _loading ??= Addressables.LoadAssetAsync<GameObject>(TrackerPrefab);
        AsyncOperationHandle<GameObject> handle = _loading;
        if (!handle.IsDone)
        {
            return null;
        }

        if (handle.Status == AsyncOperationStatus.Succeeded && handle.Result != null)
        {
            foreach (GPSTrackerSystem tracker in handle.Result.GetComponentsInChildren<GPSTrackerSystem>(true))
            {
                if (MapOf(tracker) is { } texture)
                {
                    return texture;
                }
            }
        }

        if (!_reportedMissing)
        {
            _reportedMissing = true;
            RLog.Warning("[ModernUiTweaks] The GPS tracker's map was not found, so Modern UI's 3D map stays for now.");
        }

        return null;
    }

    private static Texture2D? MapOf(GPSTrackerSystem? tracker)
    {
        if (tracker == null || tracker._surfaceMap == null)
        {
            return null;
        }

        Image? image = tracker._surfaceMap.GetComponent<Image>();
        if (image == null || image.sprite == null)
        {
            return null;
        }

        Texture2D texture = image.sprite.texture;
        return texture != null ? texture : null;
    }
}
