using Minimap;
using UnityEngine;

namespace ModernUiTweaks;

/// <summary>Modern UI's fog of war as a picture, one pixel per 16 m cell, to lay over the game's map.</summary>
internal static class FogPicture
{
    private const float RefreshSeconds = 0.5f;

    private static readonly Color32 Unseen = new(19, 20, 24, 245);
    private static readonly Color32 Seen = new(19, 20, 24, 0);

    private static bool _dirty = true;
    private static float _nextRefresh;

    public static Texture2D? Texture { get; private set; }

    public static void MarkDirty() => _dirty = true;

    /// <summary>Returns true when the picture changed.</summary>
    public static bool Tick()
    {
        if (!_dirty || Fog.Off || !Fog.Ready || Time.unscaledTime < _nextRefresh)
        {
            return false;
        }

        _dirty = false;
        _nextRefresh = Time.unscaledTime + RefreshSeconds;
        if (Texture == null || Texture.width != Fog.W || Texture.height != Fog.H)
        {
            if (Texture != null)
            {
                Object.Destroy(Texture);
            }

            Texture = new Texture2D(Fog.W, Fog.H, TextureFormat.RGBA32, false)
            {
                name = "ModernUiTweaksFog",
                hideFlags = HideFlags.HideAndDontSave,
                wrapMode = TextureWrapMode.Clamp,
            };
        }

        var pixels = new Color32[Fog.W * Fog.H];
        for (int z = 0; z < Fog.H; z++)
        {
            for (int x = 0; x < Fog.W; x++)
            {
                pixels[z * Fog.W + x] = Fog.Seen(x, z) ? Seen : Unseen;
            }
        }

        Texture.SetPixels32(pixels);
        Texture.Apply(false);
        return true;
    }
}
