<h1 align="center">GEMORA</h1>

<p align="center">
  <strong>Mobile Match-3 Puzzle Game</strong>
</p>

<p align="center">
  A Unity and C# portrait match-3 game set in an enchanted fantasy kingdom.<br />
  Built to demonstrate gameplay systems, core-logic separation, EditMode coverage, and device-tested mobile layout.
</p>

<p align="center">
  <strong>Developer:</strong> Kevser Ünaldı<br />
  <a href="https://github.com/Kevser2209">https://github.com/Kevser2209</a>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Unity%206-6000.7.1f1-000000?style=flat-square&amp;logo=unity&amp;logoColor=white" alt="Unity 6" />
  <img src="https://img.shields.io/badge/C%23-239120?style=flat-square&amp;logo=csharp&amp;logoColor=white" alt="C#" />
  <img src="https://img.shields.io/badge/URP-2D-2196F3?style=flat-square" alt="URP 2D" />
  <img src="https://img.shields.io/badge/EditMode%20Tests-207%2F207%20Passed-2E7D32?style=flat-square" alt="207/207 EditMode Tests Passed" />
  <img src="https://img.shields.io/badge/Physical%20iPhone-Tested-1565C0?style=flat-square" alt="Physical iPhone Tested" />
  <img src="https://img.shields.io/badge/Version-1.0.0-6A1B9A?style=flat-square" alt="Version 1.0.0" />
</p>

<p align="center">
  Static project badges. The EditMode result is a verified local Test Runner run, not automated CI.
</p>

## Project Highlights

| 207/207 | 23 | 10 | 3 | 6 | Physical iPhone |
|:---:|:---:|:---:|:---:|:---:|:---:|
| Passed EditMode tests | Test classes | Campaign levels | Special gem types | Special gem combinations | Device validation |

<p align="center">
  <a href="docs/media/gameplay-demo.mp4"><strong>Watch Gameplay Demo</strong></a>
</p>

https://github.com/user-attachments/assets/1b00d687-bf52-4a6a-a58f-286387f172d4

<p align="center">
  Physical iPhone gameplay recording.
</p>

## Screenshots

All screenshots below were captured on a physical iPhone.

<table>
  <tr>
    <td align="center" width="33%">
      <img src="docs/media/main-menu.jpeg" alt="Gemora main menu captured on a physical iPhone" width="210" />
      <br />
      <sub>Main Menu</sub>
    </td>
    <td align="center" width="33%">
      <img src="docs/media/gameplay.jpeg" alt="Gemora gameplay board captured on a physical iPhone" width="210" />
      <br />
      <sub>Gameplay</sub>
    </td>
    <td align="center" width="33%">
      <img src="docs/media/level-map.jpeg" alt="Gemora kingdom level map captured on a physical iPhone" width="210" />
      <br />
      <sub>Level Map</sub>
    </td>
  </tr>
</table>

<table>
  <tr>
    <td align="center" width="25%">
      <img src="docs/media/special-gems.jpeg" alt="Gemora special gems on the gameplay board captured on a physical iPhone" width="160" />
      <br />
      <sub>Special Gems</sub>
    </td>
    <td align="center" width="25%">
      <img src="docs/media/victory.jpeg" alt="Gemora victory screen captured on a physical iPhone" width="160" />
      <br />
      <sub>Victory</sub>
    </td>
    <td align="center" width="25%">
      <img src="docs/media/defeat.jpeg" alt="Gemora defeat screen captured on a physical iPhone" width="160" />
      <br />
      <sub>Defeat</sub>
    </td>
    <td align="center" width="25%">
      <img src="docs/media/settings.jpeg" alt="Gemora settings panel captured on a physical iPhone" width="160" />
      <br />
      <sub>Settings</sub>
    </td>
  </tr>
</table>

## Table of Contents

- [Overview](#overview)
- [Verified Results](#verified-results)
- [Technology Stack](#technology-stack)
- [Gameplay Features](#gameplay-features)
- [Match-3 Algorithms](#match-3-algorithms)
- [Board Generation and Deadlock Recovery](#board-generation-and-deadlock-recovery)
- [Special Gems and Combinations](#special-gems-and-combinations)
- [Campaign Levels](#campaign-levels)
- [Frozen Tile Obstacles](#frozen-tile-obstacles)
- [Objectives and Progression](#objectives-and-progression)
- [Software Architecture](#software-architecture)
- [Core Logic and Presentation](#core-logic-and-presentation)
- [Object Pooling and Events](#object-pooling-and-events)
- [ScriptableObject Configuration](#scriptableobject-configuration)
- [Responsive Mobile Layout and Safe Area](#responsive-mobile-layout-and-safe-area)
- [Audio, VFX and Localization](#audio-vfx-and-localization)
- [Project Structure](#project-structure)
- [Installation and Setup](#installation-and-setup)
- [Testing and Quality Assurance](#testing-and-quality-assurance)
- [Physical iPhone Validation](#physical-iphone-validation)
- [Known Limitations](#known-limitations)
- [Asset Credits](#asset-credits)
- [Developer](#developer)

The original Turkish development history is preserved in [`docs/DEVELOPMENT_LOG_TR.md`](docs/DEVELOPMENT_LOG_TR.md).

## Overview

The player swaps adjacent gems on an 8x8 board, creates matches of three or more, and completes level objectives within a move limit. The campaign contains ten production levels. Special gems, cascade resolution, deadlock recovery, local progression, and a responsive portrait HUD are implemented in C#.

Production flow:

`MainMenu` → `LevelMap` → `Gameplay`

## Verified Results

| Check | Result |
|---|---|
| EditMode tests | 207/207 passed |
| Test classes | 23 |
| Failed | 0 |
| Skipped | 0 |
| Physical iPhone | Installed and gameplay validated |
| Layout | Responsive portrait board fitting validated |

The 207/207 result is the verified EditMode run, including the identity tests. PlayMode coverage, Android device validation, App Store publication, measured performance gains, and production readiness are not claimed.

## Technology Stack

- Unity 6000.7.1f1
- C#
- Universal Render Pipeline 17.7.0, 2D
- Unity Input System 6.7.0
- uGUI and TextMesh Pro
- Unity Test Framework 1.9.0, EditMode
- ScriptableObject configuration for levels, gem visuals, board visuals, obstacles, and audio

Target identity currently stored in Player Settings:

- Product: `Gemora`
- Company: `Kevser Unaldi`
- Application ID: `com.kevserunaldi.gemora`
- Version: `1.0.0`
- Orientation: Portrait

## Gameplay Features

- Adjacent swap input with tap and swipe support
- Match detection for groups of three or more
- Gravity, refill, and cascade resolution
- Invalid swaps that revert without consuming a move
- Score, combo multiplier, and remaining-move tracking
- Hint after 5 seconds of inactivity
- Local progression with best score and stars
- Main menu, kingdom map, settings panel, victory screen, and defeat screen
- Turkish and English UI text

## Match-3 Algorithms

Core rules live in `Assets/Scripts/Core` and operate on board data rather than scene objects.

- `MatchDetector` finds horizontal and vertical groups with a minimum length of 3.
- `BoardModel` stores gem color and special type independently of `Gem` presentation objects.
- `SpecialMatchAnalyzer` inspects matched clusters and creates at most one special gem per cluster.
- Creation priority is Royal Orb for a straight 5+ match, Arcane Bomb for an L or T match, then Magic Rocket for a straight 4 match.
- `SpecialEffectResolver` applies rocket, bomb, orb, and combination clears, then chains newly hit special gems.
- `ScoreModel` awards 10 points per cleared gem and applies the cascade index as the combo multiplier.
- `LevelOutcomeEvaluator` waits until resolution is complete, then prefers a win if objectives are already met on the last move.

`BoardManager` owns resolution order, animation, pooling, and event publication. Presentation systems subscribe to those events.

## Board Generation and Deadlock Recovery

`BoardGenerator` fills the board without creating an opening match. If a cell cannot find a safe color within the attempt limit, generation fails rather than silently accepting a broken board.

After the board settles, `ValidMoveFinder` checks whether any adjacent swap would create a match. If no valid move remains, `BoardShuffler` redistributes the existing gems. A successful shuffle keeps the same inventory, produces no immediate matches, and leaves at least one valid move. Failed shuffles are not reported as success. Shuffle currently has no dedicated animation.

## Special Gems and Combinations

| Special | Created from | Base effect |
|---|---|---|
| Magic Rocket | Straight match of 4 | Clears a full row or column |
| Arcane Bomb | L or T match | Clears a 3x3 area |
| Royal Orb | Straight match of 5 or more | Clears every gem of the swapped color |

| Combination | Effect |
|---|---|
| Rocket + Rocket | Full row and full column at the target |
| Rocket + Bomb | Three rows and three columns at the target |
| Bomb + Bomb | 5x5 clear at the target |
| Royal Orb + Rocket | Gems of the partner color become rockets and activate |
| Royal Orb + Bomb | Gems of the partner color become bombs and activate |
| Royal Orb + Royal Orb | Clears the entire board |

Each special gem activates at most once in a resolution wave.

## Campaign Levels

Production content is ten levels, defined as `LevelData` ScriptableObjects and referenced by `LevelCatalog`. `DefaultLevelLibrary` provides the same ten-level fallback.

Objective types:

- `ReachScore`
- `CollectColor`
- `ActivateSpecialGem`
- `ClearIce`

Stars are awarded only on a win, using the level score thresholds. Replaying a level keeps the best score and star count.

Frozen tiles are implemented for development level `9001`. They are not part of the ten campaign levels. See [Frozen Tile Obstacles](#frozen-tile-obstacles).

## Frozen Tile Obstacles

Frozen tiles belong to board coordinates, not to a gem instance. Ice durability ranges from 1 to 3. A match or special effect can damage a given ice cell at most once per resolution wave. `ClearIce` counts only fully destroyed ice cells.

Frozen tiles are implemented and tested in development level `9001`. That level is excluded from the production catalog, main menu, and kingdom map, and it does not write `Gemora.Progress`. The ten campaign levels do not include frozen tiles.

## Objectives and Progression

`ObjectiveTracker` records score, collected colors, special activations, and cleared ice. `LevelSession` owns the current level state. `ProgressSaveService` stores local versioned progress under `Gemora.Progress`.

The main menu continues from the latest unlocked production level. Locked map nodes cannot be started. Completed levels remain replayable.

## Software Architecture

```mermaid
flowchart TD
    MainMenu[MainMenuController] --> GameSession
    LevelMap[LevelMapController] --> GameSession
    GameSession --> GameManager
    GameManager --> LevelSession
    GameManager --> ProgressSaveService
    GameManager --> BoardManager
    BoardInput --> BoardManager
    BoardManager --> BoardModel
    BoardManager --> MatchDetector
    BoardManager --> SpecialMatchAnalyzer
    BoardManager --> SpecialEffectResolver
    BoardManager --> BoardShuffler
    BoardManager --> ObjectPool
    BoardManager --> GameplayHud
    BoardManager --> VisualEffectsController
    BoardManager --> AudioDirector
    BoardCameraFitter --> BoardManager
    LevelCatalog --> GameManager
```

Runtime code is grouped by responsibility:

- `Assets/Scripts/Core`: match rules, generation, specials, scoring, objectives, shuffle, progression
- `Assets/Scripts/BoardManager.cs` and `GameManager.cs`: gameplay orchestration
- `Assets/Scripts/Input`: pointer and swipe handling
- `Assets/Scripts/Visuals`, `VFX`, `UI`, `Menu`, `Audio`, `Settings`: presentation
- `Assets/Editor`: idempotent setup menus
- `Assets/Tests/EditMode`: automated EditMode coverage

## Core Logic and Presentation

Match queries, special resolution, scoring, and outcome evaluation do not depend on sprites or HUD objects. `Gem` keeps its `CircleCollider2D` on the root object, while crystal scaling is applied to a child `Visual` transform so visual fitting does not shrink the hit area.

`BoardInput` converts screen points through the gameplay camera and queries gem colliders. Camera fitting changes the orthographic view without changing cell world positions.

## Object Pooling and Events

`ObjectPool<T>` prewarms and reuses gem and effect components. `BoardManager` publishes gameplay events such as score, combo, moves, gem collection, special activation, ice damage, and board settlement. HUD, VFX, and audio subscribe to those events instead of polling board internals.

`AudioManager` is persistent across scenes and reuses a fixed `AudioSource` pool for sound effects.

## ScriptableObject Configuration

- `LevelData` and `LevelCatalog` for the campaign
- `GemVisualLibrary` for normal and special gem sprites
- `BoardVisualLibrary` for backplate, tiles, and frame
- `ObstacleVisualLibrary` for frozen-tile layers
- `AudioLibrary` for music and sound effects

## Responsive Mobile Layout and Safe Area

`BoardCameraFitter` sizes the orthographic camera from the current aspect ratio, safe area, HUD occupancy, and the visible board frame. Fitting uses the visible golden frame rather than transparent sprite padding. When vertical space allows, the visible frame occupies about 90–91% of screen width. All 64 cells and the visible frame remain on screen. The board is centered between the top HUD and the objective panel.

`HudSafeArea` applies `Screen.safeArea`. The gameplay HUD uses a 1080x1920 reference resolution with width matching. Top and objective bars keep a horizontal margin.

Supported portrait aspects in layout tests include 9:16, iPhone-like tall ratios, and 9:20-class Android ratios.

## Audio, VFX and Localization

Music and sound effects are generated by `Tools/generate_audio.py` from oscillators, envelopes, and filtered noise. `AudioDirector` maps gameplay events to those clips. Music and effects have independent volume and mute settings stored in `Gemora.Audio.*`.

`VisualEffectsController` plays pooled match, special, cascade, ice, victory, and defeat effects. Effects do not carry colliders and do not block input.

`GameLocalization` provides Turkish and English strings. Turkish is the default. The selected language is stored in `Gemora.Language` and applied without restarting the app.

## Project Structure

```
Assets/
  Art/                 Game and UI artwork
  Audio/               Generated music and SFX
  Editor/              Phase setup menus
  Scenes/              MainMenu, LevelMap, Gameplay
  ScriptableObjects/   Levels, visuals, audio library
  Scripts/             Runtime C#
  Tests/EditMode/      EditMode tests
docs/
  DEVELOPMENT_LOG_TR.md
  media/               Physical iPhone screenshots and gameplay demo
Tools/
  generate_audio.py
  generate_app_icons.py
```

## Installation and Setup

1. Install Unity 6000.7.1f1.
2. Open this project folder in Unity Hub.
3. Open `Assets/Scenes/MainMenu.unity`.
4. Enter Play Mode.

The production scenes and ScriptableObject references are already present. Editor menus under **Gemora** can rebuild scene wiring if a reference is missing. Those menus are intended to be idempotent.

To regenerate audio:

```bash
python3 Tools/generate_audio.py
```

## Testing and Quality Assurance

EditMode tests:

**Window > General > Test Runner > EditMode > Run All**

Last verified result: **207/207** passed, **23** test classes, **0** failed, **0** skipped. `ReleaseIdentityTests` passed as part of that run.

Coverage includes match detection, board generation, special gems, scoring, hints, shuffle, objectives, progression, frozen tiles, HUD, results, menus, settings, audio, VFX, and responsive layout.

EditMode tests use an in-memory `GamePrefs` store so production PlayerPrefs keys are not written during the run.

There is no PlayMode test assembly in this repository.

## Physical iPhone Validation

A current iOS build was installed on a physical iPhone. Gameplay, touch input, HUD margins, board centering, and the responsive portrait layout were validated on device. The visible golden frame occupied approximately 90–91% of screen width, and all 64 cells plus the complete frame remained visible.

Android device validation has not been completed.

## Known Limitations

- PlayMode tests are not included.
- Android device validation is not included.
- The project is not published on the App Store.
- Texture compression remains disabled.
- Shuffle has no dedicated animation.
- Frozen tiles are implemented and tested in development level `9001`, but they are not included in the ten campaign levels.
- The settings panel opens from the main menu. Gameplay HUD does not include a separate settings button.
- No project `LICENSE` file is present.

## Asset Credits

- **Game artwork:** AI-assisted visual assets created and adapted for Gemora. This repository does not claim exclusive ownership or unrestricted licensing of those AI-generated images.
- **Audio:** Procedurally generated with `Tools/generate_audio.py`. The generator uses oscillators, envelopes, and filtered noise, and does not use external samples or copyrighted melodies.
- **Liberation Sans:** `Assets/TextMesh Pro/Fonts/LiberationSans.ttf` and derived TextMesh Pro assets. Licensed under the SIL Open Font License 1.1. The license text is in `Assets/TextMesh Pro/Fonts/LiberationSans - OFL.txt`.
- **Unity packages:** Packages listed in `Packages/manifest.json` remain under Unity’s package license terms.

Original artwork files are kept alongside UI copies that use `_ui` or `_transparent` suffixes. No MIT or other project-wide open-source license is added here.

## Developer

Kevser Ünaldı

GitHub: [https://github.com/Kevser2209](https://github.com/Kevser2209)
