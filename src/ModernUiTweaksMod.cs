using System;
using HarmonyLib;
using Minimap;
using RedLoader;
using SonsSdk;
using SUI;
using TheForest.UI.Multiplayer;
using UnityEngine;

namespace ModernUiTweaks;

/// <summary>
/// Changes Modern UI (Minimap.dll) in memory: minimap position, hotkey as an on/off switch, the game's own map, and no co-op map sharing.
/// Minimap.dll itself is not modified. Undo: delete ModernUiTweaks.dll and the ModernUiTweaks folder from Mods.
/// </summary>
public class ModernUiTweaksMod : SonsMod
{
    private static readonly float ModMarginX = Hud.MarginX;
    private static readonly float ModMarginY = Hud.MarginY;

    private static ModernUi _ui = null!;
    private static FlatMap _flat = null!;
    private static RectTransform? _screen;
    private static Forced _forced;

    protected override void OnInitializeMod() => Config.Init(() => Core.Safe(() => _flat?.Refresh()));

    protected override void OnSdkInitialized()
    {
        SettingsRegistry.CreateSettings(this, null, typeof(Config));
        try
        {
            _ui = new ModernUi();
            _flat = new FlatMap(_ui);
            PatchAll();
            Minimap.Config.ModeEntry.OnValueChanged.Subscribe((_, _) => _forced = Forced.None);
        }
        catch (Exception ex)
        {
            HarmonyInstance.UnpatchSelf();
            RLog.Error($"[ModernUiTweaks] Modern UI has changed, so the tweaks are off: {ex}");
        }

        BlockSharedMap();
        BlockHealthBars();
    }

    // Separate from the other tweaks, so a failure there does not turn the sharing back on.
    private void BlockSharedMap()
    {
        try
        {
            SharedMap.Block(HarmonyInstance, () => Config.ShareMap.Value);
            RLog.Msg($"[ModernUiTweaks] Modern UI's co-op map sharing is {(Config.ShareMap.Value ? "on" : "off")}.");
        }
        catch (Exception ex)
        {
            RLog.Error($"[ModernUiTweaks] Modern UI's co-op map sharing could not be turned off: {ex}");
        }
    }

    private void BlockHealthBars()
    {
        try
        {
            if (HealthBarsLink.Block(HarmonyInstance, () => Config.ShareHealthBars.Value))
            {
                RLog.Msg($"[ModernUiTweaks] Enemy Health Bars' messages as a guest are {(Config.ShareHealthBars.Value ? "on" : "off")}.");
            }
        }
        catch (Exception ex)
        {
            RLog.Error($"[ModernUiTweaks] Enemy Health Bars' messages could not be turned off: {ex}");
        }
    }

    private void PatchAll()
    {
        Patch(typeof(Core), "Leave", postfix: nameof(AfterLeaveWorld));
        Patch(typeof(Hud), "Tap", prefix: nameof(BeforeTap));
        Patch(typeof(Hud), "State", postfix: nameof(AfterState));
        Patch(typeof(Hud), "Tick", prefix: nameof(BeforeHudTick));
        Patch(typeof(Hud), "Init", postfix: nameof(AfterHudInit));
        Patch(typeof(Hud), "Draw", prefix: nameof(BeforeHudDraw));
        Patch(typeof(Hud), "Theme", postfix: nameof(AfterTheme));
        Patch(typeof(Hud), "get_TopPixels", postfix: nameof(AfterTopPixels));
        Patch(typeof(FullMap), "Build", postfix: nameof(AfterFullBuild));
        Patch(typeof(FullMap), "Camera", postfix: nameof(AfterFullCamera));
        Patch(typeof(FullMap), "Theme", postfix: nameof(AfterTheme));
        Patch(typeof(Render), "Draw", prefix: nameof(BeforeRenderDraw));
        Patch(typeof(Chunks), "Want", prefix: nameof(BeforeChunksWant));
        Patch(typeof(Island), "FogDirty", postfix: nameof(AfterFogChange));
        Patch(typeof(Island), "FogDirtyAll", postfix: nameof(AfterFogChange));
    }

    private void Patch(Type type, string method, string? prefix = null, string? postfix = null) =>
        HarmonyInstance.Patch(ModernUi.Method(type, method), Own(prefix), Own(postfix));

    private static HarmonyMethod? Own(string? name) =>
        name == null ? null : new HarmonyMethod(AccessTools.DeclaredMethod(typeof(ModernUiTweaksMod), name));

    /// <summary>One press hides or shows the minimap in every mode except Off. Replaces the timed peek and double tap.</summary>
    private static bool BeforeTap()
    {
        if (Core.InGame && !_ui.HudBlocked() && !ChatBox.IsChatOpen)
        {
            _forced = TweakLogic.Tap(_ui.HudWant());
            _ui.HudNextState() = 0f;
        }

        return false;
    }

    private static void AfterLeaveWorld() => _forced = Forced.None;

    private static void AfterState()
    {
        if (_forced != Forced.None)
        {
            _ui.HudWant() = TweakLogic.Visible(_forced, _ui.HudWant(), _ui.HudBlocked());
        }
    }

    private static void BeforeHudTick()
    {
        Guard(_flat.Tick);
        if (_screen == null || _ui.HudWindow() == null)
        {
            return;
        }

        Vector2 screen = _screen.rect.size;
        Vector2 window = _ui.HudWindow().sizeDelta;
        float x = TweakLogic.Position(screen.x, window.x, ModMarginX, Config.PositionX.Value);
        float y = TweakLogic.Position(screen.y, window.y, ModMarginY, Config.PositionY.Value);
        if (Mathf.Abs(x - Hud.MarginX) > 0.1f || Mathf.Abs(y - Hud.MarginY) > 0.1f)
        {
            Hud.MarginX = x;
            Hud.MarginY = y;
            _ui.HudPlace();
        }
    }

    private static void AfterHudInit()
    {
        _screen = _ui.HudRoot().GetComponent<RectTransform>();
        Guard(_flat.HudBuilt);
    }

    private static void AfterFullBuild() => Guard(_flat.FullMapBuilt);

    private static bool BeforeHudDraw(Vector3 p, float yaw) => !TryFlat(() => _flat.DrawHud(p, yaw));

    private static void AfterFullCamera() => TryFlat(_flat.AimFullMap);

    private static bool BeforeRenderDraw(RenderTexture rt, Matrix4x4 view, Matrix4x4 proj, bool builds) =>
        !TryFlat(() => _flat.DrawStructures(rt, view, proj, builds));

    // The 3D ground and trees are not visible on the flat map, so don't build them.
    private static bool BeforeChunksWant() => !_flat.Active;

    private static void AfterTheme() => Guard(_flat.ClearVeils);

    private static void AfterTopPixels(ref float __result)
    {
        if (!TweakLogic.CoversMessages(Config.PositionX.Value, Config.PositionY.Value))
        {
            __result = 0f;
        }
    }

    private static void AfterFogChange()
    {
        FogPicture.MarkDirty();
        Hud.Dirty();
        FullMap.Dirty();
    }

    /// <summary>Returns false when Modern UI should do its own drawing instead.</summary>
    private static bool TryFlat(Action draw)
    {
        if (!_flat.Active)
        {
            return false;
        }

        Guard(draw);
        return _flat.Active;
    }

    private static void Guard(Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            _flat.Fail(ex);
        }
    }
}
