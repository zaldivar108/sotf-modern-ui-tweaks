using System;
using RedLoader;

namespace ModernUiTweaks;

public static class Config
{
    private const float DefaultRange = 200f;

    public static ConfigCategory Category { get; private set; } = null!;
    public static ConfigEntry<float> PositionX { get; private set; } = null!;
    public static ConfigEntry<float> PositionY { get; private set; } = null!;
    public static ConfigEntry<bool> GameMap { get; private set; } = null!;
    public static ConfigEntry<float> Range { get; private set; } = null!;
    public static ConfigEntry<bool> ShareMap { get; private set; } = null!;
    public static ConfigEntry<bool> ShareHealthBars { get; private set; } = null!;

    public static void Init(Action onMapChanged)
    {
        Category = ConfigSystem.CreateFileCategory("ModernUiTweaks", "Modern UI Tweaks", "ModernUiTweaks.cfg");
        PositionX = Category.CreateEntry("position_x", 0f, "Minimap left to right", "0 is the left edge of the screen, 100 is the right edge.");
        PositionX.SetRange(0f, 100f);
        PositionY = Category.CreateEntry("position_y", 0f, "Minimap bottom to top", "0 is the bottom of the screen, 100 is the top.");
        PositionY.SetRange(0f, 100f);
        GameMap = Category.CreateEntry("game_map", true, "Use the game's map",
            "On: the minimap and the pause map show the same flat map with trails as the GPS tracker. Off: Modern UI's 3D map.");
        Range = Category.CreateEntry("range", DefaultRange, "Minimap range",
            "Metres from you to the top of the minimap, with the game's map. Lower is closer. It widens when you move fast.");
        Range.SetRange(75f, 600f);
        ShareMap = Category.CreateEntry("share_map", false, "Share the map in co-op",
            "Off: Modern UI sends and receives nothing in co-op. On: it shares explored map, waypoints and markers, which can disconnect you from servers without the mod. Join again after a change.");
        ShareHealthBars = Category.CreateEntry("share_health_bars", false, "Enemy Health Bars as a guest",
            "Off: Enemy Health Bars sends nothing to the server when you join someone, so you see no health bars there. On: it asks the host for enemy health, which can disconnect you from servers without the mod.");

        GameMap.OnValueChanged.Subscribe((_, _) => onMapChanged());
        Range.OnValueChanged.Subscribe((_, _) => onMapChanged());
    }
}
