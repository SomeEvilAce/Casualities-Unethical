<div align="center">

![Casualties: Unethical](https://github.com/SomeEvilAce/Casualities-Unknown-Together-Fix/blob/main/docs/icons/logo%20with%20geofruin%20now%20normal%20ig.png?raw=true)

# A better way to play Casualities: Unknown with friends!


 **Survive together! Make co-op a little better and more fun.**

An independent fork of the online multiplayer co-op mod for
[Casualties: Unknown](https://store.steampowered.com/app/4576510).

**English** · [Русский](README.ru.md)

[Releases](../../releases) · Discord: `someevilace` · [Original project](https://github.com/creaturefeaturelarry/casualties-together)

![Upstream game version](https://img.shields.io/badge/Upstream_game_version-v1.0.2-darkgreen?style=flat-square&logo=steam)
![Independent fork](https://img.shields.io/badge/Independent-Fork-527f9c?style=flat-square&logo=github)

</div>

---

## 01 / About this fork

This is **not a new multiplayer mod built from scratch**. It is my own take on Casualties: Together, built on the work of its original developers.

The focus of this fork is simple: more useful features, quality-of-life improvements, bug fixes and reworks of existing systems, while keeping the original co-op experience recognizable.

**Fork maintained by [SomeEvilAce](https://github.com/SomeEvilAce).** All credit for the original mod belongs to its developers and contributors.

## 02 / What's different?

Same co-op foundation, a different direction. The goal is to make the existing multiplayer experience more useful, comfortable and reliable without starting over from scratch.

| Area | Focus of this fork |
| --- | --- |
| `ADD` | New useful features and additions to the co-op experience. |
| `FIX` | Bug fixes and improvements to reliability. |
| `REWORK` | Revisiting and improving existing systems and mechanics. |
| `QOL` | Small and meaningful changes that make co-op more comfortable. |

These are the areas of development, not a version-specific changelog. For specific implemented changes, see the [fork's releases](../../releases) and commit history. The upstream feature reference below is separate from this fork's additions.

## 03 / Installation

### Requirements

| Component | Download |
| --- | --- |
| Casualties: Unknown | [Steam](https://store.steampowered.com/app/4576510) |
| BepInEx 5.4.23.5 (Windows x64) | [Download ZIP](https://github.com/BepInEx/BepInEx/releases/download/v5.4.23.5/BepInEx_win_x64_5.4.23.5.zip) |
| This fork | [GitHub Releases](../../releases) |
| Original mod (upstream, not this fork) | [Nexus Mods](https://www.nexusmods.com/scavprototype/mods/67?tab=files) |

> The upstream README lists game version v1.0.2. Check the fork's release notes for its actual compatibility and packaging. The steps below assume the original archive layout.

<details>
<summary><b>Windows — full installation guide</b></summary>

1. Download the required files.
2. Open the game directory: in Steam, right-click the game and choose **Manage → Browse local files**.
3. Extract `BepInEx*.zip` into the game directory.
4. Extract `MPMod*.zip`, open its `mod` folder and move the contents into the game directory.
5. The result should look like the original installation example below.

![Example of the game directory after installation](https://github.com/creaturefeaturelarry/casualties-together/raw/refs/heads/main/.github/tut_1.png)

6. Return to Steam and press **Play**.
7. Multiplayer buttons should appear in the main menu.

</details>

<details>
<summary><b>Linux / Proton</b></summary>

Follow the same installation steps, then add this to the game's Steam launch options:

```sh
WINEDLLOVERRIDES="winhttp=n,b" %command%
```

This tells Proton to load BepInEx.

</details>

## 04 / Important notes

> [!WARNING]
> If you encounter bugs, glitches, crashes or other issues while using **this fork**, report them directly to me — **`someevilace` on Discord**.
>
> Do not contact the original Casualties: Together developers or the developer of Casualties: Unknown about issues encountered in this fork. They are not responsible for my changes.

- If installation fails, double-check the steps and try again.
- If Steam lobbies do not work, launch the game directly from your Steam library.
- A good internet connection is recommended.
- To return to singleplayer, use **Settings → General → Deactivate MP Mod**.
- When reporting a bug to me on Discord, include the fork version, what happened, steps to reproduce it and logs or screenshots if available.

## 05 / Co-op features

The following is the upstream feature baseline.

| System | Features |
| --- | --- |
| Multiplayer | Steam lobbies, dedicated server support (not truly headless) |
| Communication | Voice and text chat, in-game voice effects, location markers |
| Survival | Shared body temperature, slower hunger and thirst, carrying incapacitated players |
| Teamwork | Player interaction, healing, inventory access, feeding |
| Death | Spectator mode, respawning at the next layer, trader revival |
| Rules | Individual Unchipped option, configurable host rules |

<details>
<summary><b>Full gameplay and rules reference</b></summary>

### Survival and communication

- Sleeping is disabled by default (`EnableSleep`).
- Time-scale buttons are disabled. Do **not** try to re-enable them.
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

### Technical limitations

The upstream mod is intended for simple co-op, not competitive multiplayer. It does not have:

- Client-side prediction
- Network ownership
- Deterministic RNG
- Anti-cheat

These are upstream limitations; do not assume this fork has removed them unless explicitly documented.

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

1. Run `scripts/prepare_workspace.py` to copy the game and install BepInEx.
2. Open the project (Visual Studio 2022 is recommended).
3. Compile the project.
4. Press F5.
5. Launch multiple game instances manually or using scripts to test multiplayer.

![Cat reaction](https://media1.tenor.com/m/qPyvaruhJsYAAAAd/drooling-cat-lord-im-one.gif)

</details>

## 07 / Credits

This fork would not exist without the original Casualties: Together team. The in-game **About** menu also contains credits.

### Fork

[SomeEvilAce](https://github.com/SomeEvilAce) — fork maintainer; additions, fixes and reworks.

### Original project

- [Creature](https://github.com/creaturefeaturelarry) — upstream owner (as listed in the original README).
- [Krokosha666](https://github.com/Krokosha666) — original developer (retired).

### Original contributors

- [Dune](https://github.com/Jyan-sei) — synchronization, optimizations, optimization/inventory/skin mod (MSR) merges, memory leak fixes, bug fixes, netcode, full release update, skin editor site.
- [VtLoader](https://github.com/vtloader) — bug fixes and localization.
- [Sharkmare](https://github.com/Sharkmare) — skin (MSR) fixes and improvements, UI and netcode fixes, bug fixes.
- [Dogederp](https://github.com/dogederp) — Multiplayer Sprite Replacer (MSR) and its maintenance.

[Gary the Cat](https://github.com/GarytheCat89), [Dannad](https://github.com/danxnader), [Meow](https://github.com/SprightlyHawk8), [Jimmyking](https://github.com/jimmyking9999999), [Kidihh](https://github.com/Kidihh), [Dawn](https://github.com/hehdawn), [mayzmae](https://github.com/mayzmae), ItsVoidSK — and all the playtesters.

<details>
<summary><b>Original project's supporters (preserved credits)</b></summary>

`Bleh :P, EthanTheProtogen, RoyMartini, Jazun, Alexx__, vega, Zmechol1337, plasterjello, Doctor Callico, vivikat, Ariyah, killthebudget, _stuck_, ShaoAZ, JameisonAus, Kidi, BluBerryToaster, Katomou, Nemean_Lion732, Locko2265, Trenchburner, TheBoathead, Diesel, Malbyte, KaliVasquez, Mitirich, Shiro, ChrisTheDragon`

</details>

---

<div align="center">

**Casualties: Together // Fork**  
Built on the work of the original team. Developed further by SomeEvilAce.

[Original repository](https://github.com/creaturefeaturelarry/casualties-together) · [Русский](README.ru.md)

</div>
