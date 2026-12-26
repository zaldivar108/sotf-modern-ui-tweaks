using System;
using Minimap;
using RedLoader;
using UnityEngine;
using UnityEngine.Rendering;

namespace ModernUiTweaks;

/// <summary>Swaps Modern UI's 3D picture for the game's flat map, seen from straight above, on both map views.</summary>
internal sealed class FlatMap
{
    private const float EyeHeight = 2000f;
    private const float ViewDepth = 4000f;
    private const float FastRangeFactor = 1.6f;
    private const float TopDownTilt = 88f;
    private const float MinTexture = 96f;
    private const float MaxTexture = 768f;

    private readonly ModernUi _ui;
    private readonly float _modNearRadius = Hud.NearRadius;
    private readonly float _modFastRadius = Hud.FastRadius;
    private MapLayer? _hudLayer;
    private MapLayer? _fullLayer;
    private bool _failed;

    public FlatMap(ModernUi ui) => _ui = ui;

    public bool Active => !_failed && Config.GameMap.Value && Cartography.Ready;

    public void HudBuilt() => _hudLayer = new MapLayer(_ui.HudBack().transform);

    public void FullMapBuilt() => _fullLayer = new MapLayer(_ui.FullPanel());

    public void Tick()
    {
        if (_failed || !Config.GameMap.Value)
        {
            return;
        }

        if (Cartography.Tick())
        {
            Refresh();
        }

        if (FogPicture.Tick())
        {
            Hud.Dirty();
            FullMap.Dirty();
        }
    }

    /// <summary>Call after the look or the range changed.</summary>
    public void Refresh()
    {
        bool active = Active;
        Hud.NearRadius = active ? Config.Range.Value : _modNearRadius;
        Hud.FastRadius = active ? Config.Range.Value * FastRangeFactor : _modFastRadius;
        if (!active)
        {
            _hudLayer?.Hide();
            _fullLayer?.Hide();
            _ui.FullGoalTilt() = FullMap.Pitch;
        }

        Hud.Theme();
        FullMap.Theme();
        Hud.Dirty();
        FullMap.Dirty();
    }

    /// <summary>The GPS tracker's screen does not darken at night, so neither does this map.</summary>
    public void ClearVeils()
    {
        if (!Active)
        {
            return;
        }

        if (_ui.HudVeil() != null)
        {
            _ui.HudVeil().color = Color.clear;
        }

        if (_ui.FullVeil() != null)
        {
            _ui.FullVeil().color = Color.clear;
        }
    }

    public void DrawHud(Vector3 player, float yaw)
    {
        Rect rect = _ui.HudMap().rect;
        float aspect = rect.width / Mathf.Max(1f, rect.height);
        float scale = _ui.HudRoot().GetComponent<Canvas>().scaleFactor;
        int height = Mathf.RoundToInt(Mathf.Clamp(rect.height * scale, MinTexture, MaxTexture));
        RenderTexture target = Render.Target(ref _ui.HudTarget(), Mathf.RoundToInt(height * aspect), height);
        _ui.HudImage().texture = target;

        float radius = _ui.HudRadius();
        Look(new Vector2(player.x, player.z), yaw, radius, aspect, ref _ui.HudView(), ref _ui.HudProjection(), ref _ui.HudViewProjection());
        _hudLayer?.Show(new Vector2(player.x, player.z), yaw, TweakLogic.UnitsPerMetre(rect.height, radius));
        DrawStructures(target, _ui.HudView(), _ui.HudProjection(), !Hud.HideBuilds);
    }

    /// <summary>Runs after Modern UI aimed the pause map's camera.</summary>
    public void AimFullMap()
    {
        _ui.FullTilt() = TopDownTilt;
        _ui.FullGoalTilt() = TopDownTilt;
        Vector2 centre = _ui.FullCentre();
        float yaw = _ui.FullYaw();
        float radius = _ui.FullRadius();
        Look(centre, yaw, radius, _ui.FullAspect(), ref _ui.FullView(), ref _ui.FullProjection(), ref _ui.FullViewProjection());
        _fullLayer?.Show(centre, yaw, TweakLogic.UnitsPerMetre(_ui.FullImage().rect.height, radius));
    }

    /// <summary>Only the players' buildings, on a see-through background, so the game's map shows behind them.</summary>
    public void DrawStructures(RenderTexture target, Matrix4x4 view, Matrix4x4 projection, bool structures)
    {
        if (!Render.Ready() || target == null)
        {
            return;
        }

        Material solid = _ui.Solid();
        solid.SetColor("_Color", Color.white);
        CommandBuffer commands = _ui.Commands();
        commands.Clear();
        commands.SetRenderTarget(target);
        commands.ClearRenderTarget(true, true, Color.clear);
        if (structures)
        {
            commands.SetViewProjectionMatrices(view, projection);
            foreach (Mesh mesh in Builds.Meshes)
            {
                if (mesh != null)
                {
                    commands.DrawMesh(mesh, Matrix4x4.identity, solid, 0, 0);
                }
            }

            commands.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
        }

        Graphics.ExecuteCommandBuffer(commands);
    }

    /// <summary>Goes back to the 3D map for this session, so one bug cannot blank the map.</summary>
    public void Fail(Exception error)
    {
        if (_failed)
        {
            return;
        }

        _failed = true;
        RLog.Error($"[ModernUiTweaks] The game's map failed, going back to the 3D map: {error}");
        Refresh();
    }

    // Straight down without perspective, so markers sit on the right spot whatever their height.
    private static void Look(Vector2 centre, float yaw, float radius, float aspect,
        ref Matrix4x4 view, ref Matrix4x4 projection, ref Matrix4x4 viewProjection)
    {
        view = Render.View(new Vector3(centre.x, EyeHeight, centre.y), Quaternion.Euler(90f, yaw, 0f));
        projection = Matrix4x4.Ortho(-radius * aspect, radius * aspect, -radius, radius, 1f, ViewDepth);
        viewProjection = projection * view;
    }
}
