using System;
using System.Reflection;
using HarmonyLib;
using Minimap;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace ModernUiTweaks;

/// <summary>Access to Modern UI's private members. Resolve() throws if an update renamed or removed one.</summary>
internal sealed class ModernUi
{
    public AccessTools.FieldRef<bool> HudWant { get; } = Ref<bool>(typeof(Hud), "_want");
    public AccessTools.FieldRef<float> HudNextState { get; } = Ref<float>(typeof(Hud), "_nextState");
    public AccessTools.FieldRef<float> HudRadius { get; } = Ref<float>(typeof(Hud), "_radius");
    public AccessTools.FieldRef<GameObject> HudRoot { get; } = Ref<GameObject>(typeof(Hud), "_root");
    public AccessTools.FieldRef<RectTransform> HudWindow { get; } = Ref<RectTransform>(typeof(Hud), "_win");
    public AccessTools.FieldRef<RectTransform> HudMap { get; } = Ref<RectTransform>(typeof(Hud), "_map");
    public AccessTools.FieldRef<RawImage> HudImage { get; } = Ref<RawImage>(typeof(Hud), "_img");
    public AccessTools.FieldRef<Image> HudBack { get; } = Ref<Image>(typeof(Hud), "_back");
    public AccessTools.FieldRef<Image> HudVeil { get; } = Ref<Image>(typeof(Hud), "_veil");
    public AccessTools.FieldRef<RenderTexture> HudTarget { get; } = Ref<RenderTexture>(typeof(Hud), "_rt");
    public AccessTools.FieldRef<Matrix4x4> HudView { get; } = Ref<Matrix4x4>(typeof(Hud), "_view");
    public AccessTools.FieldRef<Matrix4x4> HudProjection { get; } = Ref<Matrix4x4>(typeof(Hud), "_proj");
    public AccessTools.FieldRef<Matrix4x4> HudViewProjection { get; } = Ref<Matrix4x4>(typeof(Hud), "_vp");
    public Action HudPlace { get; } = Method(typeof(Hud), "Place").CreateDelegate<Action>();
    public Func<bool> HudBlocked { get; } = Method(typeof(Hud), "Blocked").CreateDelegate<Func<bool>>();

    public AccessTools.FieldRef<RectTransform> FullPanel { get; } = Ref<RectTransform>(typeof(FullMap), "_panel");
    public AccessTools.FieldRef<RectTransform> FullImage { get; } = Ref<RectTransform>(typeof(FullMap), "_map");
    public AccessTools.FieldRef<Image> FullVeil { get; } = Ref<Image>(typeof(FullMap), "_veil");
    public AccessTools.FieldRef<Vector2> FullCentre { get; } = Ref<Vector2>(typeof(FullMap), "_center");
    public AccessTools.FieldRef<float> FullRadius { get; } = Ref<float>(typeof(FullMap), "_radius");
    public AccessTools.FieldRef<float> FullAspect { get; } = Ref<float>(typeof(FullMap), "_aspect");
    public AccessTools.FieldRef<float> FullYaw { get; } = Ref<float>(typeof(FullMap), "_yaw");
    public AccessTools.FieldRef<float> FullTilt { get; } = Ref<float>(typeof(FullMap), "_tilt");
    public AccessTools.FieldRef<float> FullGoalTilt { get; } = Ref<float>(typeof(FullMap), "_goalTilt");
    public AccessTools.FieldRef<Matrix4x4> FullView { get; } = Ref<Matrix4x4>(typeof(FullMap), "_view");
    public AccessTools.FieldRef<Matrix4x4> FullProjection { get; } = Ref<Matrix4x4>(typeof(FullMap), "_proj");
    public AccessTools.FieldRef<Matrix4x4> FullViewProjection { get; } = Ref<Matrix4x4>(typeof(FullMap), "_vp");

    public AccessTools.FieldRef<Material> Solid { get; } = Ref<Material>(typeof(Render), "_solid");
    public AccessTools.FieldRef<CommandBuffer> Commands { get; } = Ref<CommandBuffer>(typeof(Render), "_cb");

    public static MethodInfo Method(Type type, string name) =>
        AccessTools.DeclaredMethod(type, name) ?? throw new MissingMethodException(type.FullName, name);

    private static AccessTools.FieldRef<T> Ref<T>(Type type, string name)
    {
        FieldInfo field = AccessTools.DeclaredField(type, name) ?? throw new MissingFieldException(type.FullName, name);
        return AccessTools.StaticFieldRefAccess<T>(field);
    }
}
