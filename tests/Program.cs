using System;
using ModernUiTweaks;

int failed = 0;
void Check<T>(string name, T expected, T actual)
{
    bool ok = Equals(expected, actual);
    if (!ok) failed++;
    Console.WriteLine($"{(ok ? "ok  " : "FAIL")} {name}{(ok ? "" : $": expected {expected}, got {actual}")}");
}
void Near(string name, float expected, float actual) => Check(name, true, Math.Abs(expected - actual) < 0.01f);

// Position: 0 and 100 keep the mod's own margin at each edge.
Near("0% keeps the original margin", 44f, TweakLogic.Position(1920f, 400f, 44f, 0f));
Near("100% mirrors it at the far edge", 1920f - 400f - 44f, TweakLogic.Position(1920f, 400f, 44f, 100f));
Near("50% is centred", 760f, TweakLogic.Position(1920f, 400f, 44f, 50f));
Near("hand-edited values are clamped", 1476f, TweakLogic.Position(1920f, 400f, 44f, 900f));
Near("NaN falls back to the original margin", 44f, TweakLogic.Position(1920f, 400f, 44f, float.NaN));
Near("a window wider than the screen stays at the margin", 44f, TweakLogic.Position(300f, 400f, 44f, 100f));

// The game's message list only has to move out of the way in the bottom left.
Check("bottom left pushes messages up", true, TweakLogic.CoversMessages(0f, 0f));
Check("bottom right does not", false, TweakLogic.CoversMessages(100f, 0f));
Check("top left does not", false, TweakLogic.CoversMessages(0f, 100f));

// Hotkey.
Check("tap while visible hides", Forced.Hidden, TweakLogic.Tap(visible: true));
Check("tap while hidden shows", Forced.Shown, TweakLogic.Tap(visible: false));
Check("hidden beats Always mode", false, TweakLogic.Visible(Forced.Hidden, modWants: true, blocked: false));
Check("shown beats an idle mod", true, TweakLogic.Visible(Forced.Shown, modWants: false, blocked: false));
Check("never shown in caves or menus", false, TweakLogic.Visible(Forced.Shown, modWants: false, blocked: true));
Check("no tap leaves the mod in charge", true, TweakLogic.Visible(Forced.None, modWants: true, blocked: false));

// Map maths: where the middle of the map image goes, in canvas units from the window centre.
Near("scale: window half height covers the range", 0.5f, TweakLogic.UnitsPerMetre(200f, 200f));
var (x, y) = TweakLogic.MapOffset(100f, 0f, 0f, 2f);
Near("player east of centre moves the map left", -200f, x);
Near("and not up or down", 0f, y);
(x, y) = TweakLogic.MapOffset(100f, 0f, 90f, 2f);
Near("facing east, the centre is behind the player: x", 0f, x);
Near("facing east, the centre is behind the player: y", -200f, y);
(x, y) = TweakLogic.MapOffset(0f, 100f, 180f, 2f);
Near("facing south from the north, the centre is ahead", 200f, y);

Console.WriteLine(failed == 0 ? "ALL PASSED" : $"{failed} FAILED");
return failed == 0 ? 0 : 1;
