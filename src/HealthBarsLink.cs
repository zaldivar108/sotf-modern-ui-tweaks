using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;

namespace ModernUiTweaks;

/// <summary>
/// Stops the message Enemy Health Bars sends to the server while you are a guest: your position, every 1 to 3 seconds.
/// The host only answers that message, so nothing comes back either. Single player and hosting do not use it.
/// </summary>
internal static class HealthBarsLink
{
    private const string AssemblyName = "EnemyHealthBars";
    private const string TypeName = "EnemyHealthBars.EventoVida";
    private const string GreetHost = "Saludar";

    private static Func<bool> _allowed = () => false;

    /// <summary>Returns false when Enemy Health Bars is not installed.</summary>
    public static bool Block(HarmonyLib.Harmony harmony, Func<bool> allowed)
    {
        Assembly? mod = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(a => a.GetName().Name == AssemblyName);
        if (mod == null)
        {
            return false;
        }

        _allowed = allowed;
        Type type = mod.GetType(TypeName) ?? throw new TypeLoadException($"{TypeName} is missing.");
        harmony.Patch(ModernUi.Method(type, GreetHost),
            new HarmonyMethod(AccessTools.DeclaredMethod(typeof(HealthBarsLink), nameof(Allowed))));
        return true;
    }

    private static bool Allowed() => _allowed();
}
