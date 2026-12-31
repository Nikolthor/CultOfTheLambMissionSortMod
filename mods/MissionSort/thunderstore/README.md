# Mission Sort

You want lumber, and thirty followers could go and get it. The chance of coming back and the length of the trip are only shown on each follower's own card, so the way to find the right one is to open the cards one by one.

Mission Sort puts the resources into the **Sort By** list of the missionary menu. Pick lumber, and the follower to send is at the top.

![The missionary menu sorted by lumber: every follower's row shows the chance and the days, and the card on the right shows the same numbers](https://raw.githubusercontent.com/Nikolthor/CultOfTheLambMissionSortMod/main/images/rows.png)

## What it does

- **Sort by resource.** Every mission you have unlocked is in the **Sort By** list, below the game's own orders.
- **The numbers in the list.** Each row shows the chance and the days for the chosen resource, in place of the follower's age.
- **One step less.** When you open a follower's card, the chosen mission is already selected.
- **Your choice is remembered,** including when you go back to one of the game's own orders. The first time you open the menu, the first resource is chosen.

It only sorts. Chances, days and rewards are the game's own, and a follower with a 90% chance can still die.

## Presets

A preset decides who counts as the right follower:

| Preset | Who comes first |
|---|---|
| SaveLives | The best chance, then fewer days. |
| **Balanced** (default) | Anyone whose chance is almost the best (up to 10 points lower). Among them, fewer days, then a lower level. |
| QuickReturn | The fewest days, then the best chance. |
| SaveLevels | The lowest level, so that you risk the followers you would miss the least. Then almost the best chance and fewer days. |

For example, three followers could go for lumber:

| | Chance | Days | Level |
|---|---|---|---|
| Ann | 90% | 3 | 8 |
| Bob | 84% | 1 | 5 |
| Cid | 72% | 1 | 1 |

| Preset | Order |
|---|---|
| SaveLives | Ann, Bob, Cid |
| Balanced | Bob, Ann, Cid |
| QuickReturn | Bob, Cid, Ann |
| SaveLevels | Cid, Bob, Ann |

In every preset, followers who are exhausted, drunk or terrified of missions go below everyone fit to travel. Those who can't go at all are at the very bottom.

## Settings

Change the settings in either place:

- **In the game:** press **F1**. This needs [BepInEx Configuration Manager](https://thunderstore.io/c/cult-of-the-lamb/p/p1xel8ted/BepInEx_Configuration_Manager/); the mod also works without it. The open menu is sorted again right away.
- **In the config:** edit `BepInEx/config/nikolthor.cotl.missionsort.cfg`, or use your mod manager's config editor. The file is read every time you open the missionary menu.

![The settings of Mission Sort in the F1 window](https://raw.githubusercontent.com/Nikolthor/CultOfTheLambMissionSortMod/main/images/settings.png)

| Setting | What it does |
|---|---|
| **Preset** (`Preset`) | See above. |
| **What comes first** (`ComesFirst`) | For an order of your own: the chance, the days or the level. |
| **Chance tolerance** (`ChanceTolerance`) | How many points of chance you would give up for fewer days or a lower level. At 0, only the best chance will do. |
| **Show days and chance** (`ShowNumbers`) | Turns the numbers in the rows on or off. |

If you change one of the two values in the F1 window, the preset switches to **Custom**. In the file, they only count with `Preset = Custom`.

## Installation

- **Mod manager** (r2modman, Thunderstore Mod Manager, Gale): install the mod. BepInEx comes with it.
- **By hand:** install [BepInExPack for Cult of the Lamb](https://thunderstore.io/c/cult-of-the-lamb/p/BepInEx/BepInExPack_CultOfTheLamb/), then put `MissionSort.dll` into the `...\Cult of the Lamb\BepInEx\plugins` folder.
- **Optional:** [BepInEx Configuration Manager](https://thunderstore.io/c/cult-of-the-lamb/p/p1xel8ted/BepInEx_Configuration_Manager/), to change the settings in game with F1.

You can add or remove the mod at any time. It writes nothing to your save and doesn't touch Steam achievements.

## Compatibility

Tested on game version 1.5.26 (build 27132732) with the Woolhaven DLC, on BepInExPack 5.4.2101. The menu was checked in all 15 languages of the game, with mouse and gamepad, and in windows from 1024×768 to 3440×1440. The settings are in English.

The mod was also checked against the other Cult of the Lamb mods on Thunderstore (December 2026), and no conflicts were found. These were tested together in game:

- **Cult of QoL Collection** (2.4.6): if you turn on its **Prioritize Requested Followers**, followers with a quest stay on top in this mod's orders too.
- **ShowFollowerJobTitles** (1.1.1): it writes into the same line of the row. While a resource is chosen, you see the chance and the days there; with the game's own orders, the job is back.
- **Mods with their own missions** made with COTL_API, such as Rebirth: their missions are in the list too. This mod doesn't need COTL_API.
- **SuperchargedFollowers** (1.0.5): it uses the same screen for its own choice, and this mod leaves that alone.
- **[Slow Progression](https://thunderstore.io/c/cult-of-the-lamb/p/Nikolthor/SlowProgression/),** by the same author: works side by side.

The mod asks the game for every number, so if another mod changes chances or days, the list goes by the changed ones.
