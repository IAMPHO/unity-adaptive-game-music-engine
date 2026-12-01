# Unity Adaptive Game Music Engine (C# — Open Source MIT)

[![Unity 2021.3 / 2022.3 / Unity 6](https://img.shields.io/badge/Unity-2021.3%20%7C%202022.3%20%7C%206000+-black?logo=unity)](https://assetstore.unity.com/packages/audio/music/electronic/adaptive-game-music-engine-multi-genre-soundtrack-suite-425634)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)
[![Unity Asset Store](https://img.shields.io/badge/Full%20240--WAV%20Suite-Unity%20Asset%20Store-00AEEF?logo=unity)](https://assetstore.unity.com/packages/audio/music/electronic/adaptive-game-music-engine-multi-genre-soundtrack-suite-425634)

A lightweight, **zero-dependency C# Adaptive Game Music Engine** for Unity (Built-in, URP, HDRP) featuring dual-source equal-power crossfading, combat intensity scaling, dedicated one-shot stinger channel, and ScriptableObject-driven soundtrack presets.

> **Want 60 ready-to-use Multi-Genre Tracks (240 Lossless 16-bit 44.1 kHz Stereo WAVs: Full, Seamless Loop, 16-Bar Action Loop & Stinger) pre-wired into this engine?**
> - **Full Suite on Unity Asset Store:** [Adaptive Game Music Engine & Multi-Genre Soundtrack Suite v1.1.0](https://assetstore.unity.com/packages/audio/music/electronic/adaptive-game-music-engine-multi-genre-soundtrack-suite-425634)
> - **Free 16-WAV Starter Pack on itch.io:** [Download Free Starter Pack](https://iampopo.itch.io/free-10-seamless-game-bgm-starter-pack)
> - **YouTube Live C# Engine Demo (64s):** [Watch Live Demo on YouTube](https://youtu.be/8Qo3NPuFr3Y) | [@IAMPOPOStudio](https://www.youtube.com/@IAMPOPOStudio)

---

## Included C# Scripts (`Assets/AdaptiveGameMusicSuite/Scripts/`)

- `AdaptiveMusicManagerEditor.cs`
- `AdaptiveMusicDemoUI.cs`
- `AdaptiveMusicEventBridge.cs`
- `AdaptiveMusicManager.cs`
- `AdaptiveMusicMixerProfile.cs`
- `AdaptiveMusicStingerCue.cs`
- `AdaptiveMusicTriggerZone.cs`

## Key Features
- **Dual-Source Seamless Crossfade:** Switch smoothly between Exploration, Stealth, and Boss Combat music with zero audio pops.
- **Dedicated Stinger Channel:** Trigger Victory, Defeat, or Discovery stingers on top of your BGM without interrupting loop timing.
- **Combat Intensity Scaling:** Dynamically adjust music layers and volume curves from gameplay events.
- **ScriptableObject Architecture:** Drag-and-drop track definitions and reusable audio presets across scenes.
- **Zero External Dependencies:** Pure UnityEngine C# — works on PC, Console, Mobile, and WebGL across Built-in, URP, and HDRP.

## Quick Start
1. Copy `Assets/AdaptiveGameMusicSuite/Scripts/` into your Unity project (or import the [Free Starter `.unitypackage`](https://iampopo.itch.io/free-10-seamless-game-bgm-starter-pack) / [Full 240-WAV Unity Asset Store Package](https://assetstore.unity.com/packages/audio/music/electronic/adaptive-game-music-engine-multi-genre-soundtrack-suite-425634)).
2. Create a Soundtrack ScriptableObject via **Right-Click → Create → Adaptive Music**.
3. Drop `AdaptiveMusicManager` onto a persistent GameObject in your scene and trigger transitions from any gameplay script!

## License
The C# scripts in this repository are released under the **MIT License**.
Audio tracks in the full Unity Asset Store suite are licensed under the **Standard Unity Asset Store EULA**.
