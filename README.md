# 🚨 Siren Chase

**A 3D timed racing and police chase game built in Unity 6.** Outrun pursuing police cars across two contrasting tracks—a daytime forest and a snowy Christmas night village—clear all checkpoints, and cross the finish line before time runs out. If the clock hits zero or a police car catches you, you're **BUSTED!**

> Final Group Project · **Fundamental of Game Development** · CADT (Institute of Digital Technology)

| | |
|---|---|
| **Engine** | Unity `6000.3.8f1` |
| **Language** | C# |
| **Render Pipeline** | Universal Render Pipeline (URP `17.3.0`) |
| **Input** | Unity Input System (`1.18.0`, keyboard & mouse) |
| **Platform** | Windows Standalone Build (`x86_64`) |
| **Team Size** | 4 students |

---

## Quick Links

| Deliverable | Link |
|---|---|
| **Latest Gameplay Demo Video** | https://youtu.be/Wykzh-Q1XeI |
| **Playable Windows Build (ZIP) and project report** |https://drive.google.com/drive/folders/1nJjk2ZHIHlBz-Fy7pWQ4f86yCS1QSdtV?usp=sharing1kFggliEfVPwXmfdwr_ZWk_31l5Kly5Ty?usp=sharing |
| **GitHub Repository** | https://github.com/John88897/Siren_Chase_Game.git |

> *Previous mid-term video:* https://youtu.be/oSlNgdebAno

---

## Project Overview

In **Siren Chase**, you play as a getaway driver racing to escape active police pursuit before the timer expires. The game spans **four connected scenes** in Build order:

`Welcome (0)` → `RaceArea01 (1)` → `Level2_ChristmasEscape (2)` → `ResultScreen (3)`

- **Welcome Screen (`Welcome.unity`):** Looping video background with falling snow, animated title, **Play**, **Select** (Level 1 / Level 2), and **Quit**.
- **Level 1 — Daytime Forest (`RaceArea01.unity`):** Bright daytime terrain track with hills, 1 halfway checkpoint, 1 police car, and a 90-second timer.
- **Level 2 — Christmas Escape (`Level2_ChristmasEscape.unity`):** Night-time snowy village with fog, falling snow particles, 126 winter fences, 7 lit lampposts, cabins, 2 checkpoints, 2 staggered police cars, and a 70-second timer.
- **Final Result Screen (`ResultScreen.unity`):** Combines remaining time from both levels using `GameProgress` and displays your overall star rating, with **Play Again** and **Main Menu**.

---

## Gameplay, Rules & Scoring

### Win & Lose Conditions

| Outcome | Condition | On-Screen Feedback |
|---|---|---|
| **Win Level** | Pass all required checkpoints, then cross the finish line with time left | **LEVEL COMPLETE!** / **YOU WIN!** (green) + 1–3 stars, confetti & time left |
| **Lose: Time's Up** | Countdown reaches `0` | **TIME'S UP!** (red) + Game Over overlay with flashing red/blue siren lights |
| **Lose: Busted** | Any police car collides with the player | **BUSTED!** (red) + Game Over overlay with flashing red/blue siren lights |
| **Early Finish** | Cross finish line before clearing all checkpoints | Orange warning — round continues |

### Star Rating System

Every second remaining on the clock becomes your score:

| Stars | Single Level | Final Total (Both Levels) |
|---|---|---|
| ⭐ | Finish in time (< 20 s left) | Under 40 s total |
| ⭐⭐ | 20 s or more left | 40 s or more total |
| ⭐⭐⭐ | 40 s or more left | 80 s or more total |

### Level Comparison

| Feature | Level 1 (`RaceArea01`) | Level 2 (`Level2_ChristmasEscape`) |
|---|---|---|
| **Timer** | `90 s` | `70 s` |
| **Start Countdown** | `3 s` lock | `3 s` lock |
| **Checkpoints Required** | `1` (`HalfPointTrigger`) | `2` (`HalfPointTrigger`, `nextLine`) |
| **Police Cars** | `1` (starts at `3 s`) | `2` (start delays: `3 s` and `10 s`) |
| **Player Speed / Accel / Turn** | `13` / `12` / `60°/s` | `20` / `19` / `75°/s` |
| **Police Speed / Accel / Turn** | `8` / `10` / `2` (Slerp) | `15` / `16` / `4` & `2` (Slerp) |
| **Setting & Lighting** | Daytime forest, no fog | Night Christmas village, fog, snow, warm point lights |

---

## Controls

| Key / Input | Action |
|---|---|
| **W** or **↑** | Accelerate |
| **S** or **↓** | Brake / Reverse (`60%` acceleration) |
| **A** or **←** | Steer left (inverts when reversing) |
| **D** or **→** | Steer right (inverts when reversing) |
| **R** | Manually reset car upright |
| **Mouse** | Navigate menus, Level Select, and Result overlays |

---

## Player Feedback (UI)

| UI Element | Purpose |
|---|---|
| **Timer** (top left) | Remaining time; switches from white to **red** in the final `10 s` |
| **Status Text** (top centre) | Colour-coded instructions, checkpoints, warnings, win & lose states |
| **Countdown UI** | `3 → 2 → 1 → GO!` start sequence synchronized with the `3 s` car lock |
| **Controls Hint** (bottom left) | Quick reminder (`W/S = drive`, `A/D = steer`, `R = reset car`) |
| **Result Overlay** | Animated card (`ResultPanel.prefab`) with stars, confetti, garland/siren bulbs, and action buttons |

Status colours: ⚪ Instructions · 🟡 Checkpoint reached · 🟠 Early-finish warning · 🟢 Win · 🔴 Lose

---

## Key Technical Features

- **Force-Based Car Physics (`CarController.cs`):** Custom `Rigidbody` controller (no `WheelCollider`) using flattened forward `AddForce` (`ForceMode.Acceleration`) so hills don't launch the car upward, horizontal-only XZ speed cap, steering gated above `0.5` speed, sideways velocity damping (`× 0.9`), lowered centre of mass (`y = -0.8`), extra gravity (`+8` on top of Unity's `9.81`), `Interpolate`, and `ContinuousDynamic` collision detection.
- **Car Recovery (`CarRecovery.cs`, `FallRespawn.cs`):** Manual `R`-key reset and automatic flip recovery after `1.5 s` tilted past `50°`; respawns any car that drops below `y = -20`.
- **Police Pursuit AI (`PoliceChase.cs`):** Waits for `startDelay` (`3 s` / `10 s`), smoothly turns toward the player's horizontal position via `Quaternion.Slerp`, pushes forward up to `speed`, and calls `GameManager.Busted()` on collision with the `Player` tag.
- **Low-Friction Hull Material (`carSlide.physicMaterial`):** `0.1` friction (`Minimum` combine) and `0` bounciness so cars slide along fences instead of snagging.
- **Ordered Triggers (`LapTrigger.cs`):** Child-collider-safe `Player` tag check with once-only checkpoint guard supporting variable checkpoint counts per level.
- **State, Audio & Progression:** `GameManager.cs` freezes time and gameplay audio on round end while keeping result jingles, star chimes, victory music, and button clicks audible (`ignoreListenerPause = true`). `GameProgress.cs` stores per-level time left across scenes for `FinalResultScreen.cs`.
- **Procedural UI & Effects:** `ChristmasDecor.cs`, `ResultAnimator.cs`, `Chunky Button.cs`, and `Animated Text.cs` generate falling snow, twinkling/siren garland lights, confetti, glossy rounded buttons, and star pop-ins at runtime using unscaled time.

---

## How to Play

### Option A — Play the Built Game (Easiest)

1. Download the Windows build ZIP from the **Playable Windows Build** link above.
2. **Extract the entire ZIP** into a folder (do not run it from inside the archive).
3. Open the extracted folder and run the `.exe` file (keep the `_Data` folder, `UnityPlayer.dll`, and other files next to it).
4. If Windows SmartScreen appears, click **More info → Run anyway**.

### Option B — Open the Project in Unity

1. Install **Unity Hub** and Unity **`6000.3.8f1`** (exact version).
2. Clone the repository:
   ```bash
   git clone https://github.com/John88897/Siren_Chase_Game.git
   ```
3. In Unity Hub, click **Add → Add project from disk** and select the cloned folder.
4. Open `Assets/Scenes/Welcome.unity` and press **Play**.

### Building from Unity

1. Open **File → Build Profiles** and select **Windows**.
2. Confirm all 4 scenes are enabled in order (`Welcome`, `RaceArea01`, `Level2_ChristmasEscape`, `ResultScreen`).
3. Click **Build** and choose an empty output folder.

---

## Project Structure

```text
Siren_Chase_Game/
├─ Assets/
│  ├─ Audio/                  Music tracks, SFX, and Rotary x8 Free engine pack
│  ├─ Awbmecreations/         Low-poly player, police, and menu car models
│  ├─ CartoonTracksPack1/     Forest track props and cartoon trees
│  ├─ Fonts/                  LilitaOne-Regular font and SDF asset
│  ├─ Handpainted_Grass_and_Ground_Textures/  Snow and ground textures
│  ├─ Material/               Custom materials and carSlide.physicMaterial
│  ├─ Objects/                Christmas village and winter environment prefabs
│  ├─ Prefabs/                N_Muscle Car_10.prefab, ResultPanel.prefab
│  ├─ Scenes/                 Welcome, RaceArea01, Level2_ChristmasEscape, ResultScreen
│  ├─ Scripts/                All 24 custom C# scripts
│  ├─ Settings/               URP pipeline assets and volume profiles
│  ├─ TextMesh Pro/           TextMeshPro resources and LiberationSans font
│  ├─ Texture/                Terrain layers and grass/gravel/ground maps
│  ├─ UI/                     Welcome background video and fallback screenshot
│  ├─ Yury_Vladyka/           Low Poly Christmas Cabin Free Pack
│  ├─ InputSystem_Actions.inputactions
│  └─ New Terrain.asset       Shared terrain asset (+ brushes/layers)
├─ Packages/
├─ ProjectSettings/
├─ .gitignore
└─ README.md
```

---

## Team Members & Contributions

| Member | Key Contributions |
|---|---|
| **Chan Veasna** | Player car setup (`N_Muscle Car_10`), `CarController.cs`, `FollowCamera.cs`, `CarRecovery.cs`, `FallRespawn.cs`, initial terrain/layers/fences, Level 2 fog & snow particles |
| **Roth Sorayuth** | Police car setup (`Police Car N_4`), `PoliceChase.cs`, `LapTrigger.cs`, `FinalResultScreen.cs`, scene-to-scene game flow integration, Level 2 police cars & speed balancing |
| **Sarong Kimsorng** | `Welcome.unity` menu design, Level Select panel, track/environment layout, checkpoints & finish-line placement, video/snow welcome polish |
| **Heng Sreyka** | `GameManager.cs`, HUD UI, `ResultScreen.unity` & Christmas result overlay (`ResultPanel.prefab`), audio mixing/SFX, timer tuning, GitHub setup, Windows build & demo video |

*All members participated in playtesting, pull request reviews, and debugging across 24 merged PRs.*

---

## Known Limitations

- Police uses straight-line steering without NavMesh pathfinding, so cruisers can snag on trees or fences (no automatic unstick routine is active in the current build).
- Keyboard and mouse controls only (no gamepad/touch input, pause menu, or volume sliders).
- `CarEngineSound.cs` (dynamic pitch/volume scaling) is included in `Assets/Scripts/` but not yet attached to the player car in the level scenes.
- Minor Inspector polish items remain on Level 2's `ResultScreen` override (`decor`/`sound` links), `FinishLine` collider thickness (`size.x = 0`), and `ResultScreen.unity` Canvas Scaler mode (`Constant Pixel Size`).

---

## Credits & References

### Tutorial
- Jimmy Vegas — *How To Make A Driving & Racing Game In Unity (Tutorial 01)*: https://youtu.be/MQ5GJPlAGS4?si=eP2PhBgGOCzVfSzk

### Assets, Audio & Fonts
| Asset | Creator | Source |
|---|---|---|
| Player & police vehicles (`N_Muscle Car_10`, `Police Car N_4`, menu cars) | Awbmecreations | [Low Poly Vehicles-Optimized Package (Free)](https://assetstore.unity.com/packages/3d/vehicles/low-poly-vehicles-optimized-package-322946) |
| Forest track props & trees | RCC Design | [Cartoon Race Track - Oval](https://assetstore.unity.com/packages/3d/environments/roadways/cartoon-race-track-oval-175061) |
| Christmas cabin, fences, lampposts, snowman, sled, gifts & trees | Yury Vladyka | [Low Poly Christmas Cabin Free Pack (Unity Asset Store)](https://surl.li/eikdsr) |
| Grass, gravel & ground terrain textures | Objective Environment | [Realistic Terrain Textures FREE](https://assetstore.unity.com/packages/2d/textures-materials/floors/realistic-terrain-textures-free-279940) |
| Snow & ground textures | Third-party | [Handpainted Grass and Ground Textures (Unity Asset Store)](https://surl.li/eikdsr) |
| Car engine sound clips (`Rotary x8 Free`) | Skril Studio | [Rotary x8 - Free Engine Sound Pack](https://assetstore.unity.com/packages/audio/sound-fx/transportation/rotary-x8-free-engine-sound-pack-106119) |
| Background music & SFX | Pixabay / Freesound / Mixkit | `lnplusmusic`, `gr0za`, `starostin`, `chisper`, `soundreality`, `benkirb`, `u_8g40a9z0la`, `freesound_community`, [Mixkit](https://surl.li/eikdsr)) |
| Fonts | Google Fonts / Red Hat | *Lilita One* & *Liberation Sans* (SIL OFL 1.1) |

### AI Assistance Declaration
- **Claude (Anthropic):** Assisted with C# scripting explanations, and debugging

All code, scenes, tuning values, and builds were reviewed, integrated, and tested by the team.
