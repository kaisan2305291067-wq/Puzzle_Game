# Neon Vault Escape (Unity 6)

A top-down 3D stylized low-poly maze-runner puzzle game built in **Unity 6** (`6000.2.5f1`). Guide your glowing amber drone from the entry pad to the emerald **Extraction Pad** within **10 seconds** while dodging neon vault hazards.

---

## Project Structure

- `Assets/Scripts/Core/`
  - `GameManager.cs` — Central state machine (`Menu`, `Playing`, `GameOver`, `Win`), 10-second countdown timer, audio hooks, and scene flow.
  - `EndPoint.cs` — Rotating emerald extraction pad trigger.
  - `TabletopCameraFramer.cs` — Fixed angled top-down tabletop camera that automatically frames the maze bounds.
- `Assets/Scripts/Player/`
  - `PlayerController.cs` — Smooth physics-based movement (`Rigidbody.linearVelocity` on Unity 6+), supporting both New Input System and Legacy Input Manager plus an optional virtual joystick toggle.
- `Assets/Scripts/Hazards/`
  - `SweeperHazard.cs` (`R`) — Spinning dual-blade crimson energy bar.
  - `PlasmaPistonHazard.cs` (`S`) — Timed orange floor spikes/pistons.
  - `PhaseBarrierHazard.cs` (`N`) — Timed cyan forcefield walls.
  - `SentryBeamHazard.cs` (`L`) — Magenta laser beam with optional blink timing.
  - `SlidingGateHazard.cs` (`G`) — Gold sliding security gate (oscillating or switch-unlocked).
  - `PressureSwitch.cs` (`K`) — Floor pressure pad that unlocks linked `SlidingGateHazard` instances.
- `Assets/Scripts/UI/`
  - `UIManager.cs` — Controls `StartPanel`, `HUDPanel`, `GameOverPanel`, and `WinPanel` (only one visible at a time).
- `Assets/Scripts/Editor/`
  - `VaultLevelBuilder.cs` — One-click Editor builder.
- `Assets/Mats/`, `Assets/Prefabs/`, `Assets/Scenes/` — Generated materials, prefabs, and scenes (`Vault_Level_1`, `Vault_Level_2`, `Vault_Level_3`).

---

## Setup & One-Click Builder

1. Open `C:\Users\Admin\Downloads\ARVR Kaisan` in **Unity 6 (`6000.2.5f1`)**.
2. In the top menu bar, click:
   **`Tools -> Neon Vault Escape -> Build Full Game`**
3. The builder automatically:
   - Adds `"Hazard"` and `"EndPoint"` tags to `TagManager.asset`.
   - Auto-detects URP vs Built-in Render Pipeline and generates emissive neon materials in `Assets/Mats/`.
   - Generates prefabs for the player, walls, floor, EndPoint, death particle burst, and all hazards in `Assets/Prefabs/`.
   - Builds `Vault_Level_1`, `Vault_Level_2`, and `Vault_Level_3` in `Assets/Scenes/`.
   - Creates the `Canvas`, all 4 UI panels, `EventSystem`, and persistently wires every Button `onClick` event.
   - Adds all 3 scenes to **File -> Build Settings**.
4. Press **Play** in `Vault_Level_1` to start!

---

## Controls

- **Move:** `WASD` or `Arrow Keys` (also supports Gamepad Left Stick when New Input System is enabled, or on-screen virtual joystick via `PlayerController.UseVirtualJoystick`).
- **UI:** Click **Start**, **Restart**, or **Next Level** buttons.

---

## Adding New ASCII Levels

Open `Assets/Scripts/Editor/VaultLevelBuilder.cs` and add a new `string[]` layout using these tokens:

| Token | Meaning |
| :---: | --- |
| `#` | Slate-blue wall |
| `.` | Open obsidian floor |
| `P` | Player spawn |
| `E` | Emerald Extraction Pad (`EndPoint`) |
| `R` | Spinning crimson `SweeperHazard` |
| `S` | Timed orange `PlasmaPistonHazard` |
| `N` | Timed cyan `PhaseBarrierHazard` |
| `L` | Blinking magenta `SentryBeamHazard` |
| `G` | Gold `SlidingGateHazard` |
| `K` | `PressureSwitch` (links to all `G` gates in the level) |

Then call `BuildLevelScene("Vault_Level_4", "Level 4", Level4Layout, prefabs)` inside `BuildFullGame()` and re-run **Tools -> Neon Vault Escape -> Build Full Game**.
