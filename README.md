# Lost Bitcoin — Mod Menu

A MelonLoader (`v0.7.3+`, .NET 6 IL2CPP) mod menu for **Lost Bitcoin** (`Scrap Fortune`, Unity 6).

## Features
- **Economy**:
  - Quick-add coins (`+10K`, `+1M`, `+100M`, `+1B`) and custom coin amount (`Add` / `Set`)
  - **Max All Upgrades**, **Free Upgrades (0% Price)** toggle, and paged per-upgrade `+1` / `Max` controls
- **Player**:
  - **Infinite Jet Fuel**
  - **Fly Mode** (`WASD` + `Space` / `Ctrl`, hold `Shift` for 2.5x) with adjustable speed
  - **X-Ray Pulse No Cooldown**
  - **Walk Speed**, **Jump Height**, and **Reach** stat multipliers
  - **Clear Backpack**
- **World**:
  - **Lost Bitcoin Locator**: live coordinates, distance in meters, and **Teleport to Lost Bitcoin**
  - **Waypoint Teleport** (Save / Teleport) and **Teleport to Furnace**
- **System**:
  - **Time Scale** (`0.25x` – `5.0x`)
  - **Force Save Game**

## Installation
1. Install [MelonLoader](https://github.com/LavaGang/MelonLoader/releases) (`x64`, v0.7.3+) into your `Lost Bitcoin` game directory and run the game once so `MelonLoader/Il2CppAssemblies/` is generated.
2. Copy `Releases/LostBitcoinModMenu.dll` into `<GameDir>/Mods/LostBitcoinModMenu.dll`.
3. Launch the game and press **`Insert`** or **`F1`** to toggle the mod menu.
   - *(Optional)* To hide the MelonLoader console window, set `hide_console = true` in `UserData/Loader.cfg`.

## Building from Source
```powershell
dotnet build -c Release -p:GameDir="C:\Path\To\Lost Bitcoin"
```
