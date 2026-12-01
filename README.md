# VR Shape Matching Puzzle

A VR application developed for a Unity VR Developer technical assessment using Unity and the Meta XR All-in-One SDK. The objective is to grab three shapes, place them in their matching holders and unlock the exit door.

## Technical Specifications

| Technology | Details |
|---|---|
| Engine | Unity 6.3 (6000.3.0f1) |
| SDK | Meta XR All-in-One SDK 209.0.0 |
| Language | C# |
| Render Pipeline | Universal Render Pipeline (URP) |
| XR Runtime | OpenXR |
| Target Devices | Meta Quest 3, Quest 3S and Quest Pro |
| Testing Environment | Meta XR Simulator |

## Implemented Features

- Hand and controller grab interactions using Meta Interaction SDK.
- Three physics-based interactable shapes: cube, sphere and cylinder.
- Shape detection, matching and placement validation.
- Smooth snapping and locking of correctly placed shapes.
- Red and green holder outlines for incorrect and correct matches.
- Automatic return to the starting position after incorrect placement.
- World-space dashboard with elapsed time, remaining shapes and individual shape status.
- Background music and hover, grab, placement and completion sound effects.
- Animated sliding door and fading completion panel.
- Restart functionality for shapes, holders, timer, dashboard and door.
- Reusable prefabs and an illustrated instruction board.

## Gameplay

1. Pick up a shape using a hand or controller.
2. Move the shape towards its matching holder.
3. Release the shape. A correct match snaps and locks into place; an incorrect match produces error feedback and returns the shape.
4. Repeat until all three shapes are matched.
5. The timer stops, the completion panel appears and the exit door opens.
6. Select Restart to begin a new timed run.

| Shape | Color |
|---|---|
| Cube | Blue |
| Sphere | Yellow |
| Cylinder | Purple |

## Script Architecture

The project uses an event-driven approach to separate puzzle logic, UI, audio and animation.

| Script | Responsibility |
|---|---|
| `PuzzleManager` | Manages placement validation, progress, completion and restart. |
| `PuzzleTimer` | Tracks elapsed time and notifies the UI when the displayed second changes. |
| `PuzzleDashboard` | Updates progress, timer and shape status. |
| `ShapeStatusRow` | Displays the status of an individual shape. |
| `FeedbackBanner` | Displays gameplay feedback and error messages. |
| `CompletionPanel` | Displays the final result. |
| `CanvasGroupFader` | Handles reusable UI fade transitions. |
| `AudioManager` | Manages background music and sound effects. |
| `DoorController` | Controls the door Animator on completion and restart. |

```text
     PuzzleManager
          |
          +-- PuzzleTimer
          +-- PuzzleDashboard
          +-- CompletionPanel
          +-- AudioManager
          +-- DoorController
```

## Project Structure

```text
Shiny_Dasceq_VR_Assessment/
├── README.md
└── VR_ShapePuzzle/
    ├── Assets/
    │   ├── Animations/
    │   ├── Audio/
    │   ├── Materials/
    │   ├── Models/
    │   ├── Prefabs/
    │   ├── Scenes/
    │   └── Scripts/
    │       ├── Audio/
    │       ├── Environment/
    │       ├── Puzzle/
    │       └── UI/
    ├── Packages/
    └── ProjectSettings/
```

## Setup Instructions

1. Clone or download this repository. Private repository access is required if it remains private.
2. Install Unity 6000.3.0f1 through Unity Hub. Git and internet access are required for initial package resolution.
3. Add the inner `VR_ShapePuzzle` folder to Unity Hub and open it.
4. Wait for the packages and assets to finish importing.
5. Open `Assets/Scenes/SampleScene.unity`.
6. Install and activate Meta XR Simulator through the Unity Meta menu if required.
7. Confirm OpenXR is enabled in XR Plug-in Management for the Editor platform.
8. Enter Play mode and use the simulator's hand or controller inputs.

For Android builds, install Android Build Support with SDK/NDK Tools and OpenJDK. The project includes Android-oriented settings; a successful device build and deployment have not been verified here.

An Editor-only `MetaInteractionSdkDllWorkaround` script is included for a native SDK loading issue on Windows. It is excluded from builds.

## Performance Optimization

- Event-driven gameplay and UI updates instead of continuous runtime `Update()` loops.
- Cached component references, wait instructions and Animator parameter hash.
- Timer UI refreshed only when the displayed second changes.
- Low-poly meshes, reusable materials and primitive detection colliders.
- Single Pass Instanced / Multiview rendering configuration and SRP Batcher.
- Static batching, GPU instancing and mobile-oriented URP settings.
- Reduced unnecessary shadows, UI raycast targets and camera post-processing.
- Compressed audio and event subscription cleanup.

These are reported project settings and code optimizations, not measured on-device performance results.

## Demonstration Video

The gameplay demonstration is provided separately with the assessment submission.

## Testing and Limitations

- Testing was performed using Meta XR Simulator; physical Meta Quest hardware testing was not performed.
- The 72+ FPS target has not been verified on standalone Quest hardware.
- Shapes dropped outside holders remain under normal physics; Restart can recover them.
- Custom controller haptic feedback is not implemented.
- Wrist menu, configured hand grab snap poses and seamless automatic hand/controller switching are not confirmed in the current documentation.
- Automated tests and persistent progress saving are not included.

## Development Tools

Unity, Meta XR SDK, Meta XR Simulator, Visual Studio, Git and GitHub Desktop were used during development. ChatGPT provided scripting guidance, and Unity MCP assisted with parts of the environment, dashboard and door animation. Manual configuration and simulator testing were also part of the development workflow.
