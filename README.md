# Network Breach — Unity Project Foundation

**Network Breach** is a 3D educational adventure game about cybersecurity.
This repository currently contains **the project foundation only**: the exact
folder structure, the seven scene placeholders, the base script architecture
and the settings required to open and build the project. There is **no
gameplay, mission, puzzle or story content** yet.

## Requirements

| Item | Value |
| --- | --- |
| Engine | Unity **2022.1.x** (project created for `2022.1.24f1`, 3D Core template) |
| Language | C# |
| Platform | Windows PC (StandaloneWindows64 build target) |
| Mode | Single-player, offline |
| UI | Persian (Farsi), right-to-left (RTL), TextMeshPro |
| Art style | Minimal Low Poly |
| Perspective | Third-person |

## Finalised technical decisions (architecture prepared, not implemented)

| System | Decision | Status in this foundation |
| --- | --- | --- |
| Camera | **Follow** camera — smooth follow, mouse rotation added later | `Assets/Scripts/Camera/CameraFollow.cs` placeholder with fields ready |
| Movement | **Relative to camera** — WASD, computed from the Follow camera | `Assets/Scripts/Player/PlayerController.cs` placeholder, no logic yet |
| Interaction | **Hybrid** — E-key proximity interaction, simple animations later | `Assets/Scripts/Interaction/InteractionSystem.cs` placeholder, no logic yet |

## Folder structure

```
Assets/
├── Art/
│   ├── Characters/       # Player & character models (low poly)
│   ├── Environments/     # Environment models
│   ├── Props/            # Interior / prop models
│   ├── Materials/        # Material assets
│   ├── Textures/         # Texture assets
│   └── Animations/       # Animation clips & controllers
├── Audio/
│   ├── Music/
│   ├── SFX/
│   └── Voice/
├── Prefabs/
│   ├── Characters/
│   ├── Environment/
│   ├── Interactables/
│   └── UI/
├── Scenes/               # The 7 project scenes (see below)
├── Scripts/
│   ├── Core/             # GameManager, SceneLoader
│   ├── Player/           # PlayerController
│   ├── Camera/           # CameraFollow
│   ├── Interaction/      # InteractionSystem
│   ├── UI/               # UIManager
│   ├── Managers/         # Future manager scripts (empty)
│   └── Stages/           # Future stage/mission scripts (empty)
├── UI/
│   ├── Fonts/            # Owner-supplied Persian fonts (see note file)
│   ├── Sprites/
│   └── Panels/
├── ScriptableObjects/    # Future data assets (game config, stage data…)
├── Resources/            # Runtime-loaded assets (future)
└── Settings/             # Project-level setting assets (future)

Packages/                  # Unity Package Manager manifest
ProjectSettings/          # Editor / project settings
README.md
```

## Scenes (also listed in Build Settings in this order)

| # | Scene | Purpose (future) |
| --- | --- | --- |
| 0 | `MainMenu` | Title / main menu |
| 1 | `SecurityOperationsCenter` | Security operations hub |
| 2 | `SuspiciousMessage` | Suspicious-message stage |
| 3 | `UnknownAccount` | Unknown-account stage |
| 4 | `Firewall` | Firewall stage |
| 5 | `EvidenceAnalysis` | Evidence-analysis stage |
| 6 | `FinalCommandCenter` | Final command-center stage |

All scenes are currently **empty placeholders** (a single empty root
GameObject). No rooms, level geometry or layout are designed yet.

## Script responsibilities (placeholders)

| Script | Responsibility |
| --- | --- |
| `Scripts/Core/GameManager.cs` | Global singleton; future owner of game state and cross-scene services. Boots the start scene. |
| `Scripts/Core/SceneLoader.cs` | Central scene loading by name or Build-Settings index; future async loading & transitions. |
| `Scripts/Player/PlayerController.cs` | Third-person player; future camera-relative WASD movement & animation. Placeholder only. |
| `Scripts/Camera/CameraFollow.cs` | Follow camera; future smooth follow + mouse rotation. Placeholder only. |
| `Scripts/Interaction/InteractionSystem.cs` | Hybrid E-key proximity interaction. Placeholder only. |
| `Scripts/UI/UIManager.cs` | UI panels, Persian/RTL handling, TextMeshPro font assignment. Placeholder only. |

All scripts are **placeholders**: they are clearly commented, contain only
configuration fields and empty/TODO methods, and compile without errors. No
complex systems are implemented.

## Persian (Farsi) text & RTL

- **TextMeshPro** is already declared in `Packages/manifest.json`
  (`com.unity.textmeshpro 3.0.6`) and `UIManager` references `TMPro`.
- **Input System** (`com.unity.inputsystem 1.4.4`) is declared for the future
  input handling; the project currently uses the classic input manager
  (`activeInputHandler: 0`), both compatible with Unity 2022.1.24f1.
- Persian fonts are **not** generated or bundled here. Drop owner-supplied
  `.ttf` / `.otf` font files into `Assets/UI/Fonts/` — see the note file in
  that folder for the exact post-import steps (create a TMP font asset and
  assign it in `UIManager.persianFont`).
- RTL layout helpers (alignment switching) are prepared as placeholders in
  `UIManager.SetTextDirection`.

## Opening the project

1. Install Unity Editor **2022.1.x** (`2022.1.24f1` recommended) with
   the **3D** modules (no special SDKs needed).
2. Open the project folder with the Unity Hub / Unity Editor.
3. Wait for the initial import (Packages, ProjectSettings and `.meta` files
   are already committed; Unity may regenerate a few `.meta` files on first
   import, which is normal).
4. Open the `MainMenu` scene from the Project window, or use
   `File > Build Settings` — the seven scenes are already registered there in
   the order above, with the **Windows PC** (StandaloneWindows64) target
   active.
5. Press Play to load `MainMenu` through the placeholder `GameManager`.

## Adding owner-supplied graphical assets

1. Place models under `Assets/Art/Characters`, `Environments` or `Props`
   (FBX or OBJ; keep geometry low-poly to match the Minimal Low Poly style).
2. Place textures under `Assets/Art/Textures`, materials under
   `Assets/Art/Materials`, and animation clips under `Assets/Art/Animations`.
3. Convert frequently used objects to prefabs under the matching
   `Assets/Prefabs/...` folder.
4. Keep naming consistent (e.g. `nb_player_`, `nb_env_...`) so scripts and
   prefabs stay easy to find as content grows.
5. Audio: music → `Assets/Audio/Music`, effects → `Assets/Audio/SFX`,
   dialogue → `Assets/Audio/Voice`.
6. UI: Persian fonts → `Assets/UI/Fonts`, panels/screens → `Assets/UI/Panels`,
   sprites → `Assets/UI/Sprites`.

## Placeholder notes

- No gameplay, missions, puzzles, story events, levels or rooms exist yet.
- Movement, camera behaviour and interactions are **architecture-only**;
  each script documents its intended design with TODO comments.
- No custom fonts, art, audio or level content is included — the folders are
  ready for the owner's assets.
