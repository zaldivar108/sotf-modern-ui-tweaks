# Modern UI Tweaks

A mod for Sons of the Forest. An add-on for Modern UI. Put the minimap anywhere on the screen, use its hotkey as an on/off switch, and show the game's own GPS map with trails instead of the 3D map. It also turns off Modern UI's co-op map sharing.

## Requirements

- **Game:** Sons of the Forest on Steam. Made for in-game version 53951 (Steam build 20228174, December 2026). Other versions are not tested.
- **Mod loader:** [RedLoader](https://github.com/ToniMacaroni/RedLoader/releases/latest) 0.8.6. Its page lists [what it needs](https://github.com/ToniMacaroni/RedLoader#requirements): the .NET 6 Desktop Runtime and the Visual C++ Redistributable.
- **Other mods:** [Modern UI](https://sotf-mods.com/mods/shokocc/minimap) 2.1.0. Other versions may not work. If something it needs has changed, it logs an error and turns itself off.

## Install on Windows

1. Close the game. In Steam, right-click the game and choose Manage > Browse local files. This opens the game folder.
2. Extract `Redloader.zip` into the game folder, so that `_Redloader` is next to `SonsOfTheForest.exe`.
3. Start the game once, then close it. The first start can take several minutes.
4. Install the other mods listed under Requirements.
5. Download `ModernUiTweaks-1.2.0.zip` from [Releases](https://github.com/zaldivar108/sotf-modern-ui-tweaks/releases/latest) and extract it into the game folder. You should then have `Mods\ModernUiTweaks.dll` and `Mods\ModernUiTweaks\manifest.json`.
6. Start the game. The mod is listed in the Mods menu.

## Install on Linux and Steam Deck (Proton)

**Not tested by us.** The launch option comes from [RedLoader's own Wine instructions](https://github.com/ToniMacaroni/RedLoader#dedicated-server-installation) for servers and a [GameServerKings guide](https://www.gameserverkings.com/knowledge-base/sons-of-the-forest/sons-of-the-forest-mods/) for Proton.

1. In Steam, open the game's Properties > General and set the launch options to:

   ```
   WINEDLLOVERRIDES="version=n,b" %command%
   ```

2. Follow the Windows steps above. File and folder names must keep their exact upper and lower case, so extract into the existing `Mods` folder.

## Uninstall

Close the game, then delete `Mods\ModernUiTweaks.dll` and the `Mods\ModernUiTweaks` folder.

## Client-side or co-op

- **Type:** client-side. It only changes what your own screen shows.
- **Co-op:** tried once as a guest on a public server with 1.2.0. The mod sends nothing to other players. Since 1.1.0 it also stops Modern UI's own messages: explored map, waypoints and markers are not sent or received. Servers without the mod loader do not know these messages. Turn `share_map` on to get the shared map back. Since 1.2.0 it does the same for the messages Enemy Health Bars sends when you are a guest, if that mod is installed (`share_health_bars`).
- On someone else's server, ask the owner before you use mods.

## Compatibility

- Made for Modern UI 2.1.0 only. It uses private parts of that mod, so an update can break it.
- Do not add another minimap mod.
- Loads in the same game as the other mods by [zaldivar108](https://github.com/zaldivar108?tab=repositories&q=sotf-).
- RedLoader mods only. BepInEx versions of this mod do not exist.

## Known bugs and limits

- The hotkey switch replaces Modern UI's timed peek and double tap.
- Changing the minimap mode or leaving the world clears the hotkey switch.
- The game's map does not get darker at night, just like the GPS tracker's screen.
- A game update can break the mod until it is rebuilt.
- To report a problem, open an issue and describe what happened. The log is `_Redloader\Latest.log` in the game folder. Remove your Windows user name and save IDs before you share it.

## Settings

Open the mod's page in the in-game Mods menu, or edit `UserData\ModernUiTweaks.cfg` with the game closed.

- `position_x`, `position_y`: 0 to 100. 0 and 0 is the bottom left corner.
- `game_map`: on by default. Off gives Modern UI's 3D map.
- `range`: 75 to 600 metres, default 200.
- `share_map`: off by default. On lets Modern UI share explored map, waypoints and markers in co-op. Join again after a change.
- `share_health_bars`: off by default. Off means no enemy health bars when you join someone else's game. Single player and hosting are not affected.

## Good to know

- The minimap hotkey is set in Modern UI's own settings.
- Modern UI's own files are not changed, and none of them are included here.

## Test status

Version 1.0.0 was tested in game on Windows 11. The co-op blocks in 1.1.0 and 1.2.0 were tested against Modern UI 2.1.0 and Enemy Health Bars 1.0.1. With 1.2.0, one session as a guest on a public server lasted about 49 minutes, where the join before it dropped within seconds. That was one session on a different lobby, so it does not prove the cause.

## Credits

Modern UI is made by ShokoCC. This is a separate add-on and is not made or supported by its author.

## Build from source

You need the .NET SDK, and the game with RedLoader started at least once.
Modern UI must be installed too.

```
dotnet build ModernUiTweaks.csproj -c Release -p:GameDir="C:\path\to\Sons Of The Forest"
```

Tests: run `dotnet run` in the `tests` folder. They need .NET 10 but not the game.
