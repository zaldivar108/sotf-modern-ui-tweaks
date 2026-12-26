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

        GameMap.OnValueChanged.Subscribe((_, _) => onMapChanged());
        Range.OnValueChanged.Subscribe((_, _) => onMapChanged());
    }
}
