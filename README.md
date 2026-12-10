# Robo Convoy (The Last Frontier)

A mobile 2D portrait shooter: a convoy of robots crawls toward a reactor, and you hold your finger down to fire the turret.

## Versions and dependencies

| What | Version / source |
|---|---|
| Unity | 6000.3.15f1 (`The Last Frontier/ProjectSettings/ProjectVersion.txt`) |
| Render pipeline | URP 2D 17.3.0 |
| Input | Input System 1.19.0 |
| UI | uGUI 2.0 + TextMeshPro (part of uGUI) |
| DI | **Zenject** (package `com.svermeulen.extenject`), installed through UPM git URL from the official repo `modesttree/Zenject`, pinned to commit `31f06cf81043f04301b1072ec81922b64149ea34` (master; the release tags have no `package.json`). The entry is in `Packages/manifest.json`, the lock in `packages-lock.json`. |

## Repository layout

- `The Last Frontier/` is the Unity project.
  - `Assets/RoboConvoy/Art` holds the Art Pack v0.2 sprites.
  - `Assets/RoboConvoy/Scripts` holds the code (asmdef `RoboConvoy`, editor code in `RoboConvoy.Editor`).
  - `Assets/RoboConvoy/Resources/ProjectContext.prefab` is the Zenject composition root.
  - `Assets/RoboConvoy/Scenes` holds `Bootstrap` (build index 0, forwards to the menu), `MainMenu` and `Gameplay`.
- `ArtSource/` holds screen references, source atlases and the Art Bible. They are not imported into Unity.

## First launch

1. Open `The Last Frontier/` in Unity 6000.3.15f1. The packages, Zenject included, download on their own.
2. If TMP resources have not been imported yet, run `Window > TextMeshPro > Import TMP Essential Resources`.
3. Scenes, configs and prefabs are already in the repository. To rebuild them, run `RoboConvoy > Setup > Generate Project Context And Scenes`. If the scenes are missing, the generator runs on its own after compilation and imports TMP Essentials if needed.
4. Open `Bootstrap` and press Play. `MainMenu` and `Gameplay` can also be started directly.

## DI architecture

```
ProjectContext (Resources/ProjectContext.prefab)
└── AppInstaller: SettingsStorage, SettingsService, AudioService, HapticsService, SceneFlow, AppBootstrap
    ├── MainMenu SceneContext → MainMenuInstaller: MainMenuView, SettingsPanelView, SettingsPresenter, MainMenuPresenter
    └── Gameplay SceneContext → GameplayInstaller: LevelConfig, LevelDefinition, PathProvider, ConvoyMotion, Convoy, DamageResolver, GameSession, ConvoyModuleView.Factory, ConvoyController, GameplayCoordinator (ITickable), placeholder HUD
```

## Status

- [x] Stage 1–2: Zenject, ProjectContext, scenes, SceneFlow, settings (PlayerPrefs `RoboConvoy.Settings.v1.*`), placeholder UI.
- [x] Stage 3: route (PathProvider, arc length), convoy, DamageResolver with weak point, GameSession outcome, 19 EditMode tests.
- [x] Stage 4: TurretInput (first touch, UI filter, mouse fallback), TurretController + FireCooldown, Projectile MonoMemoryPool, CircleCast sweep hits, 5 more EditMode tests.
- [x] Stage 5: DirectionalSpriteSet (frame order checked: offset 180°, clockwise), shadows, weak point marker, road from path polyline, pooled VFX (hit, explosion, muzzle, weak point pulse), HUD + hint, CameraFitter, environment props. 37 EditMode tests.
- [x] Stage 6: PausePresenter (HUD button, app background, timeScale 0, no auto-resume), Settings from pause, shared ResultPanel with Victory/Defeat themes, final main menu.
- [ ] Stage 7: editor tooling, QA, balancing, build.

## Known gaps in the art pack

- The turret has only `Turret/base.png`. There are no directional frames for the turret head.
- Combat VFX exist only as the source atlas `ArtSource/SourceAtlases/Combat_VFX.png` and are not cut into sprites.
- Standard and WeakPoint atlases checked by eye: 00 = facing the camera (down), 04 = left, 08 = back (up), 12 = right, consistent between the two. Pivots match (centred). Leader/Armored are not used and were not checked.
- `Combat_VFX.png` (including the 16 turret-head frames) sits on an opaque background, so it cannot be used without masking. Effects are built from particles on generated circles plus the debris sprites.
- The weak point back view (08) has no yellow, so the marker above the robot is a separate sprite.
