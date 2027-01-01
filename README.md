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

| System | Decision | Status |
| --- | --- | --- |
| Camera | **Follow** camera — smooth follow, mouse rotation | **Implemented (Phase 1)** in `SecurityOperationsCenter` — `Assets/Scripts/Camera/CameraFollow.cs` |
| Movement | **Relative to camera** — WASD, computed from the Follow camera | **Implemented (Phase 1)** — `Assets/Scripts/Player/PlayerController.cs` |
| Interaction | **Hybrid** — E-key proximity interaction, simple animations later | **Implemented (Phase 2)** — `Assets/Scripts/Interaction/InteractionSystem.cs`, `IInteractable.cs`, `InteractableObject.cs`, `Assets/Scripts/UI/InteractionPrompt.cs` |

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

**`SecurityOperationsCenter`** is fully built out with the Phase 1 test
environment **and** the Phase 2 interaction system. The other six scenes are
**empty placeholders** (a single empty root GameObject). No rooms, level
geometry or layout are designed yet for the remaining scenes.

## Script responsibilities (placeholders)

| Script | Responsibility |
| --- | --- |
| `Scripts/Core/GameManager.cs` | Global singleton; future owner of game state and cross-scene services. Boots the start scene. |
| `Scripts/Core/SceneLoader.cs` | Central scene loading by name or Build-Settings index; future async loading & transitions. |
| `Scripts/Player/PlayerController.cs` | Third-person player **Arin (آرین)**; camera-relative WASD movement, gravity, grounded detection, cursor lock (Escape). Classic Input Manager only. |
| `Scripts/Camera/CameraFollow.cs` | Smooth third-person Follow camera; mouse orbit with clamped pitch, yaw-coupled to player movement. Classic Input Manager only. |
| `Scripts/Interaction/InteractionSystem.cs` | E-key proximity interaction. Detects interactables within range, blocks line-of-sight with walls, picks the object nearest the player's view center, triggers interaction once per E press. |
| `Scripts/Interaction/IInteractable.cs` | Reusable interface (`DisplayName`, `Instruction`, `InteractionMessage`, `Interact()`) implemented by all interactable objects. |
| `Scripts/Interaction/InteractableObject.cs` | Reusable MonoBehaviour implementing `IInteractable`; serialized text fields drive the prompt and interaction response. |
| `Scripts/UI/InteractionPrompt.cs` | Temporary interaction prompt UI (TextMeshPro-free, classic `UnityEngine.UI.Text`); driven by `InteractionSystem` events, shows display name + instruction, auto-hides when no target. |
| `Scripts/UI/UIManager.cs` | UI panels, Persian/RTL handling, TextMeshPro font assignment. Placeholder only. |

**Phase 1 scripts** (`PlayerController.cs`, `CameraFollow.cs`) are fully
implemented. **Phase 2 scripts** (`InteractionSystem.cs`, `IInteractable.cs`,
`InteractableObject.cs`, `InteractionPrompt.cs`) are implemented and wired
into the `SecurityOperationsCenter` scene. **No scripts were modified in
Phase 3** — all visual improvements are scene- and material-level.
`GameManager.cs`, `SceneLoader.cs` and `UIManager.cs` remain placeholders
for later phases.

## Phase 1 — Player & Camera (implemented)

A playable third-person foundation now exists in the **SecurityOperationsCenter**
scene (the other six scenes remain placeholders):

- **Arin (آرین)** — a capsule character made from Unity built-in primitives
  (capsule mesh + capsule collider), moved by a `CharacterController`
  (radius 0.5, height 2) so collision, sliding and grounded detection are
  handled by Unity.
- **Movement** — WASD relative to the Follow camera (camera forward/right
  projected onto the XZ plane), with responsive smooth acceleration, gravity
  and grounded detection. The floor and walls keep Arin from falling or
  walking through geometry.
- **Camera** — smooth Follow camera that orbits behind Arin; mouse rotation
  (horizontal orbit + clamped vertical tilt, no flipping). The camera
  orientation is the single source of the player's movement direction, so
  camera and movement stay coupled.
- **Test environment** — floor plane, four wall cubes (16×16 play area),
  Arin, Main Camera (tag `MainCamera`) and a Directional Light with simple
  colored materials (`Assets/Art/Materials`).

**Controls (classic Input Manager):**

| Action | Input |
| --- | --- |
| Move | `W` / `A` / `S` / `D` (relative to camera) |
| Rotate camera | Mouse movement while cursor is locked, **or** hold right mouse button |
| Lock / unlock cursor | `Escape` |

> Runtime testing has **not** been performed — the Unity Editor is not
> available in the build environment. The scene, scripts and references have
> been verified with static checks only.

## Phase 2 — Core Interaction System (implemented)

A reusable, data-driven interaction system is now implemented in
`SecurityOperationsCenter`. It is built on the existing Phase 1 player and
camera and adds no third-party dependencies.

### Architecture

| Component | Location | Role |
| --- | --- | --- |
| `InteractionSystem.cs` | `Arin` GameObject | Owns the interaction loop: range query, line-of-sight check, target selection, E-key handling. |
| `IInteractable.cs` | Assets/Scripts/Interaction/ | Interface contract: `DisplayName`, `Instruction`, `InteractionMessage`, `Interact()`. |
| `InteractableObject.cs` | Assets/Scripts/Interaction/ | Reusable MonoBehaviour implementing `IInteractable` with serialized text fields; no hardcoded per-object logic. |
| `InteractionPrompt.cs` | `InteractionCanvas` GameObject | Temporary on-screen prompt driven by `InteractionSystem` events. |

### How it works

1. **Range query** — each frame, an `OverlapSphere` (radius
   `interactionDistance` = 4 m, origin at the player's eye height offset by
   `rayOriginHeight` = 0.6 m) finds all colliders on the configured
   `interactableLayers`.
2. **Line-of-sight** — a `Physics.Linecast` from the ray origin to each
   candidate blocks interaction through walls and geometry.
3. **Target selection** — candidates are scored by the dot product of the
   camera forward direction and the direction to the candidate; the highest
   score (closest to the center of view) wins.
4. **Prompt** — the prompt shows `DisplayName` + `Instruction` when a target
   is active, hides when none is in range, and updates on target change via
   the `OnTargetChanged` event.
5. **E key** — `Input.GetKeyDown(KeyCode.E)` fires once per press. With a
   valid target it calls `Interact()` and raises `OnInteractionTriggered`;
   with no target it does nothing. Holding E does not repeat.

### Temporary test objects

Three primitive interactables are placed in `SecurityOperationsCenter` for
validation, each with a distinct name and interaction message:

| Object | Material | Interaction message |
| --- | --- | --- |
| **Computer Terminal** | `ComputerTerminalMaterial` | Access log downloaded from the terminal. |
| **Security Monitor** | `SecurityMonitorMaterial` | Monitor feed reviewed for suspicious activity. |
| **Access Panel** | `AccessPanelMaterial` | Access panel opened for inspection. |

These are primitives with basic materials only — not final art.

### Serialization repair (Phase 1 defect fixed)

The original Phase 1 scenes and materials were serialized with **incorrect
Unity class IDs and field sets** (wrong `!u!` class IDs on components, a
`script:` key instead of `m_Script:`, malformed mesh references, missing
settings documents). All serialization has been rewritten to the correct
Unity **2022.1.24f1** format:

- **All 7 scenes** regenerated with correct `!u!` class IDs, `m_Script`
  keys, proper GameObject/Transform/Camera/Light/MeshRenderer/Collider/
  Canvas field sets, and embedded MonoBehaviour serialized values.
- **All 6 materials** rewritten in valid `!u!21` sv6 format with the 2022.1
  Standard shader reference (`fileID: 48`).
- **`ProjectSettings/TagManager.asset`** created (`!u!78` sv2) with the
  `MainCamera` tag, the standard 32 layers, and the Default sorting layer.
- **`ProjectSettings/InputManager.asset`** created (`!u!13` sv2) with the
  default classic input axes.
- **`Packages/manifest.json`** now includes `com.unity.ugui 1.0.0` (native
  to 2022.1, required for `UnityEngine.UI.Text`).

### Acceptance criteria (static validation only)

The Unity Editor is **not available** in this environment, so all
acceptance criteria have been verified statically (YAML structure, class-ID
integrity, GUID reference resolution, C# syntax balance). The following
criteria **could not be runtime-tested** and require a live Unity session:

- (1) approaching an interactable activates the prompt
- (2) prompt shown when in range
- (3) prompt hidden when out of range
- (4) prompt updates when looking at a different object
- (5) E key activates the interaction
- (6) holding E does not repeat
- (7) E with no target does nothing
- (8) no interaction through walls
- (9) three distinct interaction responses
- (10) WASD/camera behaviour unchanged

> Runtime testing has **not** been performed — the Unity Editor is not
> available in the build environment. All verification is static.

## Phase 3 — Visual Design & Environment Art (implemented)

The `SecurityOperationsCenter` scene has been redesigned with a coherent
visual identity. **No scripts were modified** — all changes are scene- and
material-level, so all existing gameplay functionality (movement, camera,
interaction) is preserved.

### Art direction — "Professional NOC"

A believable, modern **Network Operations Center** rather than a generic
neon cyberpunk scene. The visual language communicates cybersecurity,
network monitoring and digital investigation through a restrained,
professional palette:

- **Primary palette** — deep slate-blue floor and walls, cool steel-grey
  equipment. Calm, institutional, readable.
- **Tech accents** — cyan-teal emissive on screens, the holographic
  assistant and activity indicators. Reads as "active monitoring".
- **Warm highlights** — amber emissive on the Access Panel and the player
  (Arin), drawing the eye to interactive elements without neon overload.
- **Materials** — Unity Standard shader only, no textures, no custom
  shaders. Emissive (`_EmissionColor`) provides screen/hologram glow;
  metallic/glossiness values differentiate steel equipment from matte
  surfaces.
- **Lighting** — a cool directional key light with shadows, supplemented
  by three point lights (cyan monitor glow, warm workstation accent, cool
  rack accent) for local atmosphere without excessive post-processing.

### Environment layout

The 16×16 room is organised as a coherent operations floor:

| Area | Objects |
| --- | --- |
| **North wall** | Large `Security Monitor` display (interactable) with cyan glow, wall accent strip |
| **Workstation row (centre-north)** | `Desk1` (left) with `Computer Terminal` (interactable); `Desk2` (right) with a monitor on a stand; `Chair1`/`Chair2` behind the desks |
| **East wall** | `ServerRack` (metallic) with `Access Panel` (interactable, amber) and three emissive activity indicators |
| **South wall** | `LiaHologramBase` — the guide assistant's projector |
| **Floor** | Slate-blue floor plane, three cable runs connecting the rack to the desks |
| **Arin** | Capsule body (amber) with a sphere `ArinHead` child |

The three interactables remain recognisable, accessible and unchanged in
behaviour — only their positions, proportions and materials were improved.

### Lia — holographic guide assistant

Lia (لیا) is established as a **holographic assistant**: a projector base
(cylinder, dark frame material) on the south wall, a glowing beam cylinder
and a floating translucent cyan sphere (the hologram). This is a clean,
visually consistent alternative to a full character model — achievable with
primitives and emissive materials, and it fits the NOC aesthetic. No
dialogue system is implemented in this phase.

### Materials (all in `Assets/Art/Materials/`)

**Updated in place (GUIDs preserved):**
`FloorMaterial`, `WallMaterial`, `ArinMaterial`,
`ComputerTerminalMaterial`, `SecurityMonitorMaterial`, `AccessPanelMaterial`.

**New for Phase 3:**
`DeskMaterial`, `MonitorFrameMaterial`, `ServerRackMaterial`,
`ChairMaterial`, `LiaHologramMaterial`, `CableMaterial`, `ArinHeadMaterial`.

### Lighting

- **Directional Light** — cool white (0.92, 0.96, 1.0), intensity 1.2,
  shadow-casting (soft shadows). The primary key light.
- **PointLight_Monitor** — cyan (0.25, 0.70, 0.85), intensity 1.0,
  range 8 m. Glow at the large Security Monitor.
- **PointLight_Workstation** — warm amber (1.0, 0.70, 0.35), intensity
  0.8, range 7 m. Focused warmth over the workstation desks.
- **PointLight_Rack** — cool blue (0.35, 0.65, 0.90), intensity 0.8,
  range 6 m. Accent at the server rack.

Ambient intensity was set to 0.75 with a slate-blue sky/ground/equator
gradient so the scene is atmospheric but never unnecessarily dark.

### UI

The interaction prompt retains its existing behaviour and wiring (driven by
`InteractionSystem` events). The Text element was restyled for the NOC
identity: larger font (24), centred, with a cool near-white colour
(0.90, 0.95, 1.0) for readability against the dark scene. No new UI
framework or animation was added.

### Static validation

All changes were validated statically (the Unity Editor is not available in
the build environment):

- **YAML structure** — all 19 Unity files parse cleanly.
- **Class-ID integrity** — every `!u!N` header matches its component type.
- **GUID reference resolution** — all `m_Script` GUIDs and material GUIDs
  resolve to `.meta` files.
- **FileID reference integrity** — all scene-internal fileID references
  resolve to defined documents.
- **C# syntax balance** — all 9 scripts remain balanced (unchanged).
- **Interaction preservation** — `InteractionSystem`, `IInteractable`,
  `InteractableObject`, `InteractionPrompt`, `PlayerController` and
  `CameraFollow` are byte-identical to Phase 2; all three interactables
  retain their `InteractableObject` components and serialized text.

> Runtime testing has **not** been performed — the Unity Editor is not
> available in the build environment. Visual appearance, lighting behaviour
> and atmospheric quality **could not be runtime-verified** and require a
> live Unity session.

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

- No missions, puzzles, dialogue, menus or additional gameplay exist yet.
- The **UIManager** script is still a placeholder with TODO comments; the
  full Persian/RTL UI system will be built in later phases. **GameManager**
  and **SceneLoader** are also placeholders.
- The other six scenes are empty placeholders; only `SecurityOperationsCenter`
  contains the Phase 1 player/camera, Phase 2 interaction system and Phase 3
  visual design.
- The SOC environment uses primitive geometry and Standard-shader materials
  with emissive glow — not final art. Owner-supplied models, textures and
  final lighting can replace these in later phases.
- No custom fonts, art, audio or level content is included — the folders are
  ready for the owner's assets.
