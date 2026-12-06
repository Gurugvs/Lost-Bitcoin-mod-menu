# Lost Bitcoin — Mod Menu

A feature-rich, native-styled in-game mod menu for **Lost Bitcoin** (internal game assembly: `Scrap Fortune`), built for **Unity 6 (`6000.3.25f1`) IL2CPP x64** using **MelonLoader (`v0.7.3+`, .NET 6)**.

---

## Overview

This mod menu integrates directly with the game's IL2CPP runtime (`Il2CppScrapFortune.dll`) and Unity's Input System (`Unity.InputSystem`) to provide real-time economy, movement, world locator, and system utilities inside a custom dark-charcoal & Bitcoin-gold IMGUI overlay that matches the game's HUD aesthetic.

---

## Features

### 1. Economy (`Wallet` & `UpgradeSystem`)
- **Live Wallet Display**: Shows current `Coins` and `TotalEarned`.
- **Quick-Add Presets**: `+10K`, `+1M`, `+100M`, and `+1B` coins with one click.
- **Custom Coin Amount**: Enter any custom value and click **Add** (adds to current balance) or **Set** (sets exact balance).
- **Upgrade Manager**:
  - **Max All Upgrades**: Sets every upgrade in `UpgradeSystem` to its `maxLevel` and reapplies `PlayerStats`.
  - **Free Upgrades (0% Price)**: Toggles upgrade shop pricing between `0%` and `100%`.
  - **Per-Upgrade Controls**: Paged list of all upgrades with individual `+1` and `Max` buttons.

### 2. Player (`PlayerController`, `PlayerStats`, `Backpack`)
- **Infinite Jet Fuel**: Keeps `jetFuel` and `_JetFuel01` topped up continuously.
- **Fly Mode**: Free 3D flight using `WASD` + `Space` (up) / `Ctrl` or `C` (down), hold `Shift` for `2.5x` boost, with adjustable fly speed (`5`–`100`).
- **X-Ray Pulse No Cooldown**: Resets `XrayPulse._CooldownLeft` every frame.
- **Stat Multipliers**: Live `-` / `+` multipliers for **Walk Speed**, **Jump Height**, and **Reach** (`0.5x` – `10.0x`), plus a **Reset Stat Multipliers** button.
- **Backpack**: Displays `Count / Capacity` and includes a **Clear Backpack** button.

### 3. World & Locator (`StickBeacon`, `Furnace`)
- **Lost Bitcoin Locator**: Displays whether the Lost Bitcoin (`StickBeacon`) is currently spawned, its exact `(X, Y, Z)` coordinates, and live distance in meters from the player.
- **Teleport to Lost Bitcoin**: Safely teleports the player (`CharacterController` disabled/re-enabled around position update) directly to the Lost Bitcoin.
- **Waypoints**: Save your current position and teleport back to it anytime, or **Teleport to Furnace** in one click.

### 4. System
- **Time Scale**: Adjust game speed from `0.25x` to `5.0x` (or reset to `1.0x`).
- **Force Save Game**: Triggers `Game.I.Save()` on demand.

---

## Controls

| Action | Input |
| :--- | :--- |
| Toggle Mod Menu | `Insert` or `F1` |
| Move Window | Drag the top header bar |
| Fly Mode Movement | `W A S D` + `Space` (Up) / `Ctrl` or `C` (Down) |
| Fly Speed Boost | Hold `Left Shift` (`2.5x`) |

---

## Installation

1. Download and extract **MelonLoader v0.7.3+ (`x64`)** into your `Lost Bitcoin` game directory.
2. Launch `Lost Bitcoin.exe` once so MelonLoader generates `MelonLoader/Il2CppAssemblies/`, then close the game.
3. Download [Releases/LostBitcoinModMenu.dll](Releases/LostBitcoinModMenu.dll) and copy it into:
   ```
   <Lost Bitcoin Game Folder>\Mods\LostBitcoinModMenu.dll
   ```
4. Launch `Lost Bitcoin.exe` and press **`Insert`** or **`F1`** in-game to open the menu.

### Optional: Hide MelonLoader Console Window
To launch the game without the MelonLoader terminal window appearing, edit `UserData/Loader.cfg` in your game folder and set:
```toml
[console]
hide_console = true
```

---

## Building from Source

### Prerequisites
- [.NET 6+ SDK](https://dotnet.microsoft.com/download) (tested with .NET 9 SDK targeting `net6.0`)
- MelonLoader `v0.7.3+` installed in your `Lost Bitcoin` folder with generated `MelonLoader/Il2CppAssemblies/`

### Build Command
```powershell
dotnet build LostBitcoinModMenu.csproj -c Release -p:GameDir="C:\Path\To\Lost Bitcoin"
```
The compiled `LostBitcoinModMenu.dll` will be output to `bin/Release/net6.0/LostBitcoinModMenu.dll`.

---

## Project Structure

```text
Lost-Bitcoin-Mod-Menu/
├── ModMenu.cs                  # Main MelonMod implementation (UI, input, game hooks)
├── LostBitcoinModMenu.csproj   # .NET 6 project referencing MelonLoader & Il2CppAssemblies
├── Releases/
│   └── LostBitcoinModMenu.dll  # Prebuilt release binary
├── README.md                   # Project documentation
└── .gitignore                  # Ignores bin/, obj/, and IDE artifacts
```

## Technical Notes
- **No `GUILayout`**: Unity IL2CPP strips `GUILayout` methods in this build; all UI elements use explicit `Rect`-based `GUI.Box`, `GUI.Button`, `GUI.Label`, and `GUI.TextField` calls.
- **Cursor & Input Handling**: Combines `Game.SetUiOpen` / `Game.LockCursor` with per-frame `Cursor.lockState = CursorLockMode.None` in `OnUpdate` / `OnLateUpdate` and a `Unity.InputSystem.Mouse.current` click/drag fallback so the menu remains responsive even when the game's update loop locks the cursor.