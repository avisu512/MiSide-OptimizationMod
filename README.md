# MiSide Optimization Mod

[![GitHub release](https://img.shields.io/github/release/Р’РђРЁ_РќРРљ/MiSide-OptimizationMod.svg)](https://github.com/avisu512/MiSide-OptimizationMod/releases)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
![Game](https://img.shields.io/badge/game-MiSide-purple)
![BepInEx](https://img.shields.io/badge/BepInEx-6%20IL2CPP-orange)

Performance/optimization mod for [MiSide](https://store.steampowered.com/app/2527500/MiSide/) for **weak PCs**.
A BepInEx 6 (IL2CPP) plugin that adds an **OPTIMIZATION** section to the in-game mod menu.

![Mod menu screenshot](docs/menu.png)

## Features

- **Master switch** вЂ” `OPTIMIZATION: OFF` restores the game's original settings (FPS, VSync, shadows, textures, MSAA, resolution, HDR/post-processing) exactly as they were before enabling.
- **Presets** вЂ” `LOW (weak PC)`, `MEDIUM`, `HIGH`, `RESTORE GAME DEFAULTS`. Applied instantly, saved to disk.
- **Graphics settings** вЂ” each changed by clicking the row:
  - FPS limit (game default / 30 / 45 / 60 / 75 / 90 / 120 / 144)
  - VSync
  - **Resolution scale** 25вЂ“100% (renders at reduced resolution вЂ” the biggest lever on weak GPUs)
  - Texture quality (full / half / quarter / eighth)
  - Shadows (off / hard / hard+soft)
  - Anti-aliasing (MSAA off / 2x / 4x / 8x)
  - Post-processing (PostProcessLayer + camera HDR)
  - Realtime reflection probes
- **Keeps settings enforced** вЂ” the game likes to reset quality when its own preset changes or new scenes/cameras load; the mod re-applies your values on scene load and every 2 seconds.
- **Persistence** вЂ” all values live in `BepInEx/config/SliceCraft.OptimizationMod.cfg` and are re-applied on every launch while the master switch is ON.

The mod is **disabled by default** and changes nothing until you turn it on.

## Install

1. Install [BepInEx 6 IL2CPP builds](https://builds.bepinex.dev/projects/bepinex_be) for MiSide (already installed if you use SpeedrunMod).
2. Download the latest release zip from the [Releases](https://github.com/avisu512/MiSide-OptimizationMod/releases) page.
3. Copy `SliceCraft.OptimizationMod.dll` and `SliceCraft.MenuLib.dll` into a folder:
   ```
   <MiSide>/BepInEx/plugins/OptimizationMod/
   ```
4. Launch the game and open: **Settings в†’ Mods в†’ OPTIMIZATION**.

Standalone mod вЂ” does **not** require SpeedrunMod, but is fully compatible with it (both can run side by side; keep `FPS LIMIT: GAME DEFAULT` if you use SpeedrunMod's FPS toggles).

## What gives the biggest win on a weak PC

1. `SHADOWS: OFF` вЂ” usually the single largest gain
2. `POST-PROCESSING: OFF` вЂ” removes full-screen effects
3. `RESOLUTION SCALE` 50вЂ“75% вЂ” most effective on weak GPUs
4. `TEXTURE QUALITY` вЂ” saves VRAM (relevant with 2вЂ“4 GB cards)
5. `FPS LIMIT 60` вЂ” smooths frame pacing if FPS fluctuates

## Notes

- `RESOLUTION SCALE` shrinks the window in windowed mode; in fullscreen it renders at a lower resolution (image looks softer). 100% = game default.
- Mod settings are never written into the game's own settings; disabling the mod puts everything back.
- `POST-PROCESSING: OFF` disables `PostProcessLayer` components and camera HDR; cameras are scanned on scene load and periodically.

## Build

Requires .NET SDK 8+ and MiSide with BepInEx 6 installed:

```cmd
build.cmd                                   :: if the game is at D:\SteamLibrary\steamapps\common\MiSide
build.cmd "C:\...\steamapps\common\MiSide"  :: custom game folder
```

Output: `bin/Release/SliceCraft.OptimizationMod.dll`.

## Credits

- [SliceCraft/MiSideSpeedrunMod](https://github.com/SliceCraft/MiSideSpeedrunMod) вЂ” the **MenuLib** library this mod uses for its menus.

## License

This mod's code is [MIT](LICENSE) вЂ” see the note about third-party `SliceCraft.MenuLib.dll` there.
