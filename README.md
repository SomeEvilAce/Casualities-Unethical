<div align="center">

<img src="./docs/icons/-1_logo-with-geofruit.png?raw=true" alt="Casualties: Unethical" width="640">

# Bad decisions are better with friends!! <img src="./docs/icons/veryhappy.png" width="30" alt="">

An independent fork of [Casualties: Together](https://github.com/creaturefeaturelarry/casualties-together) for [Casualties: Unknown](https://store.steampowered.com/app/4576490/Casualties_Unknown/).

**English** · [Русский](./README.ru.md)

[Download on GitHub](https://github.com/SomeEvilAce/Casualities-Unknown-Together-Fix/releases) · Discord: `someevilace` · [Original Together](https://github.com/creaturefeaturelarry/casualties-together)

![Game version: 1.0.2](https://img.shields.io/badge/Game_version-1.0.2-darkgreen?style=flat-square&logo=steam)
![Independent fork](https://img.shields.io/badge/Independent-Fork-527f9c?style=flat-square&logo=github)
[![Star me!](https://img.shields.io/github/stars/SomeEvilAce/Casualities-Unethical?style=flat-square&logo=github&label=Star%20me%21&color=e3b341)](https://github.com/SomeEvilAce/Casualities-Unethical)

</div>

---

## 00 / What is this?

**Casualties: Unethical** is a co-op mod for **Casualties: Unknown**. One player hosts a lobby, and friends join to play through runs together. This build requires the full Steam version of the game.

## 01 / About this fork

**Casualties: Unethical** builds on Casualties: Together. It keeps the original co-op, voice chat and Steam lobbies, but most of the multiplayer interface has been redesigned.

Maintained by [SomeEvilAce](https://github.com/SomeEvilAce). The fork is based on [Together 5.5.6](https://github.com/creaturefeaturelarry/casualties-together/releases/tag/v5.5.6). Credit for the original mod belongs to the [Together team](#07--credits).

## 02 / What's different?

| | Feature | In this fork |
| :---: | --- | --- |
| <img src="./docs/icons/02_save_boxed.png" width="70" alt=""> | **Game Save** | Create, select, rename or archive multiplayer run slots. Your existing Together save stays under **Original slot**, and the host can save mid-run. Run cards show the mode, players, date and the layer you'll resume on.<br><br>New runs no longer inherit temporary player or item state. The 30-second player checkpoint timer is gone, but layer transitions still autosave. |
| <img src="./docs/icons/02_menu_boxed.png" width="70" alt=""> | **Menus** | Redesigned the multiplayer menu, Game Save, Skins and player list, with new layouts and transitions. The optional radial layout has shortcuts to **Multiplayer Settings**, **Players** and **Skins**. The original pause menu is still the default. |
| <img src="./docs/icons/02_pod_boxed.png" width="70" alt=""> | **Custom pod art** | Put `Gen/main.png` and an optional `Gen/alt.png` in a skin slot. The images stay local and aren't forcibly pixelated. |
| <img src="./docs/icons/02_multiplayer_boxed.png" width="70" alt=""> | **Multiplayer** | Rejoin the last lobby after a disconnect. **Unchipped** follows the host by default, but players can choose for themselves.<br><br>Fixed sync for buildings, ropes, vines, dropped items and ammo counts during automatic fire. |
| <img src="./docs/icons/02_ui_boxed.png" width="70" alt=""> | **UI fixes** | Menus no longer stack, and the **Skins** button stays clickable. |

For the full list, see the [forkA1 release notes](https://github.com/SomeEvilAce/Casualities-Unknown-Together-Fix/releases/tag/v5.5.6-fork.A1).

### What's next

The fork is still in development. Next up: new mechanics for co-op, reworks of existing mechanics, and more usability and stability improvements.

## 03 / Installation

| | Component | Where to get it |
| :---: | --- | --- |
| <img src="./docs/icons/03_steam.png" width="32" alt=""> | **Casualties: Unknown 1.0.2** | Get the [full game on Steam](https://store.steampowered.com/app/4576490/Casualties_Unknown/), not the demo. |
| <img src="./docs/icons/03_bepinex.png" width="32" alt=""> | **BepInEx 5.4.23.5 (Windows x64)** | [Download the BepInEx ZIP](https://github.com/BepInEx/BepInEx/releases/download/v5.4.23.5/BepInEx_win_x64_5.4.23.5.zip). |
| <img src="./docs/icons/-1_logo-boxed-indev-logo-while-we-searching-for-an-artist.png" width="32" alt=""> | **Casualties: Unethical (forkA1)** | Under [Release assets](https://github.com/SomeEvilAce/Casualities-Unknown-Together-Fix/releases/tag/v5.5.6-fork.A1), download the mod ZIP, not **Source code (zip)**. CUCoreLib is already included. |

<details>
<summary><b>Windows installation</b></summary>

1. In your Steam Library, right-click **Casualties: Unknown** and select **Manage > Browse local files**.
2. If BepInEx 5 isn't installed yet, extract its ZIP into the game folder, next to the game executable.
3. If you're switching from original Together, remove its plugin files before installing the fork. Don't install both versions at once.
4. Open `BepInEx/plugins` inside the fork ZIP. Copy the `Together` folder and `CUCoreLib.dll` into the game's `BepInEx/plugins` folder. They should sit next to each other, not one inside the other.

   ![Copy Together and CUCoreLib.dll into the game's BepInEx/plugins folder](./docs/icons/guide_how_to_install_the_mod_v2.png)

5. Launch the game from Steam. The multiplayer buttons should appear in the main menu.

</details>

<details>
<summary><b>Linux / Steam Deck (Proton)</b></summary>

Follow the same steps using the Windows x64 build of BepInEx. Before launching, go to **Properties > General > Launch Options** in Steam and add:

```sh
WINEDLLOVERRIDES="winhttp.dll=n,b" %command%
```

This lets Proton load BepInEx. See the [BepInEx Proton guide](https://docs.bepinex.dev/articles/advanced/proton_wine.html) for details.

</details>

## 04 / Troubleshooting

- **No multiplayer buttons?** Make sure you installed BepInEx into the folder with the game executable and that `Together/CasualtiesMP.dll` and `CUCoreLib.dll` are under `BepInEx/plugins` as shown above.
- **Can't see or join a lobby?** Launch from the Steam Library and make sure everyone is using the same build.
- **Going back to singleplayer?** Use **Settings > General > Deactivate MP Mod**.
- **Moving saves from another mod?** Importing QoL Unknown saves is not supported.

> [!IMPORTANT]
> For issues with this fork, message **`someevilace` on Discord**, not the original Together team or the base game developer. Include your fork version, what happened, and steps to reproduce it. Logs or screenshots help.

## 05 / Co-op features

These features come from original Together. The fork-specific changes are listed above.

| System | Features |
| --- | --- |
| Multiplayer | Steam lobbies, dedicated server support (not truly headless) |
| Communication | Voice and text chat, in-game voice effects, location markers |
| Survival | Shared body temperature, slower hunger and thirst, carrying incapacitated players |
| Teamwork | Player interaction, healing, inventory access, feeding |
| Death | Spectator mode, respawning at the next layer, trader revival |
| Rules | Configurable host rules; this fork defaults to the host's Unchipped setting |

<details>
<summary><b>Full gameplay and rules reference</b></summary>

### Survival and communication

- Sleeping is disabled by default (`EnableSleep`).
- Time-scale buttons are disabled.
- Friendly fire can be enabled with `PVP`.
- Middle-click to mark a location for other players.
- Stay near other players to share body temperature.
- Text and voice chat depend on the character's ability to speak; speech distortions also affect messages.
- The MP3 player acts as a boombox instead of replacing background music.

### Player interaction

Right-click another player to open the interaction menu:

- Inspect their health panel and perform available actions.
- Inspect their inventory and take items.
- Use usable items on them, including feeding.

### Death and progression

- Dead players enter spectator mode.
- Dead players respawn when living players reach the next layer, unless `Permadeath` is enabled.
- Traders can revive players.
- By default, half of the players must reach the end to advance to the next layer (`LayerFinishConditionPlayerPercent`).
- Players who fall too far behind and take too long are killed.
- Only the host receives the prompt to continue the run.
- The DrillPod requires all players to be inside to proceed.

### Health and other mechanics

- Health decays much faster without nearby teammates (`AdditionalHealthDecay`).
- Health regeneration is boosted (`AdditionalHealthRegen`).
- Players can eat fallen teammates.
- `CanAmputateHealthyPlayers` allows taking limbs from living players.
- Traders' first-impression reputation is based on the most attractive player in the group.

Most features can be adjusted in the in-game console. Only the host can change rules:

```text
rule [rule name] [new value]
```

</details>

## 06 / Console and development

<details>
<summary><b>Enable all console commands</b></summary>

The host must run:

```text
rule sv_cheats 1
```

Clients need admin privileges to access server console mode. The upstream commands are `adminpriv [player]` or `adminpriv-password`.

</details>

<details>
<summary><b>Build from source</b></summary>

1. Work from a source checkout and read [CONTRIBUTING.md](./CONTRIBUTING.md).
2. From the repository root, run `python scripts/prepare_workspace.py` and choose `Fullgame` to prepare a local game copy and install BepInEx into it.
3. Open `CasualtiesTogether.sln` in Visual Studio 2022 and build the solution. Use the local game copy for testing.

</details>

## 07 / Credits

### <img src="./docs/icons/hearticon.png" width="20" alt=""> This fork would not exist without the original Casualties: Together team. The in-game **About** menu also contains credits.

### Fork

[SomeEvilAce](https://github.com/SomeEvilAce): fork maintainer; additions, fixes and reworks.

### <img src="./docs/icons/CraftingV2.png" width="20" alt=""> Original project

- [Creature](https://github.com/creaturefeaturelarry): upstream owner (as listed in the original README).
- [Krokosha666](https://github.com/Krokosha666): original developer (retired).

### <img src="./docs/icons/star.png" width="20" alt=""> Original contributors

- [Dune](https://github.com/Jyan-sei): synchronization, optimizations, optimization/inventory/skin mod (MSR) merges, memory leak fixes, bug fixes, netcode, full release update, skin editor site.
- [VtLoader](https://github.com/vtloader): bug fixes and localization.
- [Sharkmare](https://github.com/Sharkmare): skin (MSR) fixes and improvements, UI and netcode fixes, bug fixes.
- [Dogederp](https://github.com/dogederp): Multiplayer Sprite Replacer (MSR) and its maintenance.

[Gary the Cat](https://github.com/GarytheCat89), [Dannad](https://github.com/danxnader), [Meow](https://github.com/SprightlyHawk8), [Jimmyking](https://github.com/jimmyking9999999), [Kidihh](https://github.com/Kidihh), [Dawn](https://github.com/hehdawn), [mayzmae](https://github.com/mayzmae), ItsVoidSK, and all the playtesters.

<details>
<summary><b>Original project's supporters (preserved credits)</b></summary>

`Bleh :P, EthanTheProtogen, RoyMartini, Jazun, Alexx__, vega, Zmechol1337, plasterjello, Doctor Callico, vivikat, Ariyah, killthebudget, _stuck_, ShaoAZ, JameisonAus, Kidi, BluBerryToaster, Katomou, Nemean_Lion732, Locko2265, Trenchburner, TheBoathead, Diesel, Malbyte, KaliVasquez, Mitirich, Shiro, ChrisTheDragon`

</details>

---

<div align="center">

**Casualties: Unethical**  
Built on the work of the original team. Developed further by SomeEvilAce.

[Original Together](https://github.com/creaturefeaturelarry/casualties-together) · [License](./LICENSE) · [Русский](./README.ru.md)

</div>
