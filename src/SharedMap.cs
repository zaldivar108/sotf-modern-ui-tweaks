using System;
using System.Reflection;
using HarmonyLib;
using Minimap;

namespace ModernUiTweaks;

/// <summary>
/// Stops Modern UI's own network messages: explored map, waypoints and markers, sent and received.
/// They are raw packets, which a server without the mod loader does not know.
/// </summary>
internal static class SharedMap
{
    // Hello and Changed start the sharing. The next four are the only methods that send. Read is the only one that receives.
    private static readonly string[] Methods = { "Hello", "Changed", "SendHello", "SendFog", "Waypoint", "PlaceTo", "Read" };

    private static Func<bool> _allowed = () => false;

    public static void Block(HarmonyLib.Harmony harmony, Func<bool> allowed)
    {
        _allowed = allowed;
        MethodInfo[] targets = Array.ConvertAll(Methods, name => ModernUi.Method(typeof(Net), name));
        var prefix = new HarmonyMethod(AccessTools.DeclaredMethod(typeof(SharedMap), nameof(Allowed)));
        foreach (MethodInfo target in targets)
        {
            harmony.Patch(target, prefix);
        }
    }

    private static bool Allowed() => _allowed();
}
