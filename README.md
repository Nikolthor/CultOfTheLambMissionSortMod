# Mission Sort for Cult of the Lamb

A BepInEx mod for the missionary menu. It adds the resources to the **Sort By** list: pick lumber, stone or anything else, and the follower to send is at the top, with the chance and the days in every row. Presets decide what matters most: the chance of coming back, the days, the level or how soon a follower will be too old.

![The missionary menu sorted by lumber: every follower's row shows the chance and the days, and the card on the right shows the same numbers](images/rows.png)

## Installation

- **Mod manager** (r2modman, Thunderstore Mod Manager, Gale): install [Mission Sort from Thunderstore](https://thunderstore.io/c/cult-of-the-lamb/p/Nikolthor/Mission_Sort/). BepInEx comes with it.
- **By hand:**
  1. Install BepInEx: [BepInExPack for Cult of the Lamb](https://thunderstore.io/c/cult-of-the-lamb/p/BepInEx/BepInExPack_CultOfTheLamb/) (Thunderstore) or [Cult of the Lamb BepInEx 5 Pack](https://www.nexusmods.com/cultofthelamb/mods/31) (Nexus Mods).
  2. Download the mod from [Nexus Mods](https://www.nexusmods.com/cultofthelamb/mods/144) or [Thunderstore](https://thunderstore.io/c/cult-of-the-lamb/p/Nikolthor/Mission_Sort/) ("Manual Download") and put `MissionSort.dll` into the `...\Cult of the Lamb\BepInEx\plugins` folder.
- **Optional:** [BepInEx Configuration Manager](https://thunderstore.io/c/cult-of-the-lamb/p/p1xel8ted/BepInEx_Configuration_Manager/), to change the settings in game with F1.

What the mod does, presets, settings and compatibility: [the mod's page](mods/MissionSort/thunderstore/README.md). Changes by version: [CHANGELOG](mods/MissionSort/thunderstore/CHANGELOG.md).

## Building from source

For developers; players don't need this. You need the [.NET SDK](https://dotnet.microsoft.com/download) 8 or newer and Cult of the Lamb installed. The game's assemblies are referenced from your own installation; none of them are included here.

1. Copy `GamePath.user.props.example` to `GamePath.user.props` and set `GameDir` to your game folder.
2. Build: `dotnet build MissionSort.sln -c Release`. The plugin is `mods/MissionSort/bin/Release/MissionSort.dll`; put it into `BepInEx/plugins`.
3. Thunderstore package (optional): `pwsh tools/package.ps1` makes `dist/MissionSort-<version>.zip`.

Build **Release**. A Debug build depends on the author's private test harness (it blocks Steam achievements and redirects saves while testing), and BepInEx will not load it without that.

Checked against game version 1.5.26 (build 27132732). Packages come from nuget.org and nuget.bepinex.dev (`NuGet.config`); the game assembly is publicized at build time by BepInEx.AssemblyPublicizer.

## How it works

The mod writes nothing to the save and does not touch the game's achievement code.

- `MissionMenu`: adds the missions to the menu's own sorting list, puts the rows in order and writes the numbers into them.
- `Missions`: asks the game. Which missions there are, the chance and the days all come from the game's own code, so new missions and changed chances are picked up.
- `MissionOrder`: the order itself, without any reference to the game.
- `OldAge`: how many days a follower has left, and the icon for it.
- `PresetSwitch`: the preset in the bottom line of the menu, and its names in the game's languages.
- `ModSettings`: presets and the two values behind them.
- `Patches/MissionaryMenuPatch`: the Harmony hooks. An error in any of them goes to the log, and the menu stays as the game made it.

## License

[MIT](LICENSE).
