# Mission Sort

You want lumber, and thirty followers could go and get it. The chance of coming back and the length of the trip are only shown on each follower's own card, so the way to find the right one is to open the cards one by one.

Mission Sort puts the resources into the **Sort By** list of the missionary menu. Pick lumber, and the follower to send is at the top.

![The missionary menu sorted by lumber: every follower's row shows the chance and the days, and the card on the right shows the same numbers](https://raw.githubusercontent.com/Nikolthor/CultOfTheLambMissionSortMod/main/images/rows.png)

## What it does

- **Sort by resource.** Every mission you have unlocked is in the **Sort By** list, below the game's own orders.
- **The numbers in the list.** Each row shows the chance and the days for the chosen resource, in place of the follower's age. Disciples have their level there too, because the game shows a halo instead of it next to their name.
- **Presets for what matters now.** The bottom line of the menu shows the preset. Switch it with **Q** and **R**, with **LB** and **RB** on a gamepad, or with a click.
- **One step less.** When you open a follower's card, the chosen mission is already selected.
- **Your choice is remembered,** including when you go back to one of the game's own orders. The first time you open the menu, the first resource is chosen.

It only sorts. Chances, days and rewards are the game's own, and a follower with a 90% chance can still die.

## Presets

A preset decides who counts as the right follower. You can switch it right in the menu, see **Switching presets** below.

| Preset | Who comes first |
|---|---|
| Save Lives | The best chance, then fewer days. |
| **Balanced** (default) | Anyone whose chance is almost the best (up to 10 points lower). Among them, fewer days, then a lower level. |
| Quick Return | The fewest days, then the best chance. |
| Save Levels | The lowest level, so that you risk the followers you would miss the least. Then almost the best chance and fewer days. |
| Before Old Age | Those who will soon be too old for missions. See **Old age** below. |

### Switching presets

The preset is in the bottom line of the missionary menu, next to **Accept** and **Back**:

![The bottom line of the menu: Accept, Back, and the preset Balanced between the keys Q and R](https://raw.githubusercontent.com/Nikolthor/CultOfTheLambMissionSortMod/main/images/switch.png)

| | Previous preset | Next preset |
|---|---|---|
| Keyboard | **Q** | **R** |
| Gamepad | **LB** | **RB** |
| Mouse | Click the left key | Click the name or the right key |

The rows are sorted again at once. These are the game's own buttons for turning pages: if you have changed them in the game's settings, the line shows yours. The line is there while a resource is chosen in **Sort By**; the game's own orders have no presets.

### Example

Three followers could go for lumber:

| | Chance | Days | Level | Old in |
|---|---|---|---|---|
| Ann | 90% | 3 | 8 | 9 days |
| Bob | 84% | 1 | 5 | 25 days |
| Cid | 72% | 1 | 1 | 3 days |

| Preset | Order |
|---|---|
| Save Lives | Ann, Bob, Cid |
| Balanced | Bob, Ann, Cid |
| Quick Return | Bob, Cid, Ann |
| Save Levels | Cid, Bob, Ann |
| Before Old Age | Cid, Ann, Bob |

In every preset, followers who are exhausted, drunk or terrified of missions go below everyone fit to travel. Those who can't go at all are at the very bottom.

## Old age

Followers too old for work can't go on missions either. **Before Old Age** sends them while they still can: it is made for small, young cults, where nobody can be spared for long.

Their age doesn't tell you when that will be. The game gives every follower a limit that it never shows, and coming back from the dead moves it on: somebody of 93 can have weeks left, while somebody of 38 grows old tomorrow. So you decide how much you want to know (**ShowAge**):

| Way | The row shows | The order |
|---|---|---|
| Age | The age, as in the game. | The oldest first. |
| **Icon** (default) | An old follower with a stick, in one of four colours. | By colour. Within a colour, almost the best chance, then fewer days, then a lower level. |
| Days | The exact number of days until old age. | By that number. |

The icons, and how many days are left:

![Red: 1 to 5 days. Orange: 6 to 10. Yellow: 11 to 15. Green: 16 and more. The rot icon uses the same colours, the icon of an immortal follower has none](https://raw.githubusercontent.com/Nikolthor/CultOfTheLambMissionSortMod/main/images/age-icons.png)

In the menu, the icon stands at the end of the row:

![The missionary menu with the preset Before Old Age: a red icon of an old follower stands beside the chance and the days](https://raw.githubusercontent.com/Nikolthor/CultOfTheLambMissionSortMod/main/images/old-age.png)

Good to know:

- **It's a hint the game doesn't give you.** With Icon and Days, the mod uses the hidden limit. If you would rather not know, use Age or another preset.
- **Rot (Woolhaven).** Infected followers don't grow old, they die of the rot. The mod counts the days until then in the same way and shows the rot icon instead. With Age, they go by their age like everybody else.
- **Immortal followers** come last, with the icon of their trait.

## Settings

The preset can be switched right in the missionary menu, see **Switching presets** above. All the settings are in two places:

- **In the game:** press **F1**. This needs [BepInEx Configuration Manager](https://thunderstore.io/c/cult-of-the-lamb/p/p1xel8ted/BepInEx_Configuration_Manager/); the mod also works without it. The open menu is sorted again right away.
- **In the config:** edit `BepInEx/config/nikolthor.cotl.missionsort.cfg`, or use your mod manager's config editor. The file is read every time you open the missionary menu.

![The settings of Mission Sort in the F1 window](https://raw.githubusercontent.com/Nikolthor/CultOfTheLambMissionSortMod/main/images/settings.png)

| Setting | What it does |
|---|---|
| **Preset** (`Preset`) | See **Presets** above. In the file, the names are one word, such as `SaveLives`. |
| **Show old age as** (`ShowAge`) | Only for Before Old Age, see **Old age** above. |
| **What comes first** (`ComesFirst`) | For an order of your own: the chance, the days, the level or old age. |
| **Chance tolerance** (`ChanceTolerance`) | How many points of chance you would give up for fewer days or a lower level. At 0, only the best chance will do. |
| **Show days and chance** (`ShowNumbers`) | Turns the numbers in the rows on or off. |

If you change **What comes first** or **Chance tolerance** in the F1 window, the preset switches to **Custom**. In the file, they only count with `Preset = Custom`. Your own values are kept: after that, **Custom** is one more preset in the menu.

## Installation

- **Mod manager** (r2modman, Thunderstore Mod Manager, Gale): install the mod. BepInEx comes with it.
- **By hand:** install [BepInExPack for Cult of the Lamb](https://thunderstore.io/c/cult-of-the-lamb/p/BepInEx/BepInExPack_CultOfTheLamb/), then put `MissionSort.dll` into the `...\Cult of the Lamb\BepInEx\plugins` folder.
- **Optional:** [BepInEx Configuration Manager](https://thunderstore.io/c/cult-of-the-lamb/p/p1xel8ted/BepInEx_Configuration_Manager/), to change the settings in game with F1.

You can add or remove the mod at any time. It writes nothing to your save and doesn't touch Steam achievements.

## Compatibility

Tested on game version 1.5.26 (build 27132732) with the Woolhaven DLC, on both BepInEx packs: BepInExPack 5.4.2101 from Thunderstore and Cult of the Lamb BepInEx 5 Pack 5.4.23.4 from Nexus Mods. The menu was checked in all 15 languages of the game, with mouse and gamepad, and in windows from 1024×768 to 3440×1440. The names of the presets in the menu are translated, the settings are in English. If a name reads oddly in your language, please tell me.

The mod was also checked against the other Cult of the Lamb mods on Thunderstore (December 2026), and no conflicts were found. These were tested together in game:

- **Cult of QoL Collection** (2.4.6): if you turn on its **Prioritize Requested Followers**, followers with a quest stay on top in this mod's orders too.
- **ShowFollowerJobTitles** (1.1.1): it writes into the same line of the row. While a resource is chosen, you see the chance and the days there; with the game's own orders, the job is back.
- **Mods with their own missions** made with COTL_API, such as Rebirth: their missions are in the list too. This mod doesn't need COTL_API.
- **SuperchargedFollowers** (1.0.5): it uses the same screen for its own choice, and this mod leaves that alone.
- **[Slow Progression](https://thunderstore.io/c/cult-of-the-lamb/p/Nikolthor/SlowProgression/),** by the same author: works side by side.

The mod asks the game for every number, so if another mod changes chances or days, the list goes by the changed ones.
