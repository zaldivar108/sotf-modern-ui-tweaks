using System;

namespace ModernUiTweaks;

/// <summary>What the hotkey last asked for. None: Modern UI's own mode decides.</summary>
public enum Forced
{
    None,
    Shown,
    Hidden,
}

/// <summary>The rules and maths, kept free of game types so they can be tested outside the game.</summary>
public static class TweakLogic
{
    private const float MaxPercent = 100f;
    private const float HalfPercent = 50f;

    /// <summary>Distance from the left or bottom screen edge. 0 and 100 keep the same margin at either edge.</summary>
    public static float Position(float screen, float window, float margin, float percent)
    {
        float free = Math.Max(0f, screen - window - 2f * margin);
        float share = float.IsNaN(percent) ? 0f : Math.Clamp(percent, 0f, MaxPercent) / MaxPercent;
        return margin + free * share;
    }

    /// <summary>The game lists messages at the bottom left, so they only need to move when the minimap is there.</summary>
    public static bool CoversMessages(float percentX, float percentY) =>
        percentX < HalfPercent && percentY < HalfPercent;

    public static Forced Tap(bool visible) => visible ? Forced.Hidden : Forced.Shown;

    public static bool Visible(Forced forced, bool modWants, bool blocked) => forced switch
    {
        Forced.Hidden => false,
        Forced.Shown => !blocked,
        _ => modWants,
    };

    public static float UnitsPerMetre(float windowHeight, float range) => windowHeight * 0.5f / Math.Max(1f, range);

    /// <summary>
    /// Offset of the map image's middle (world 0,0) from the window's centre, when the window is centred on
    /// (centreX, centreZ) and the compass heading yaw points up.
    /// </summary>
    public static (float X, float Y) MapOffset(float centreX, float centreZ, float yaw, float unitsPerMetre)
    {
        float radians = yaw * MathF.PI / 180f;
        float cos = MathF.Cos(radians);
        float sin = MathF.Sin(radians);
        return ((-centreX * cos + centreZ * sin) * unitsPerMetre, (-centreX * sin - centreZ * cos) * unitsPerMetre);
    }
}
