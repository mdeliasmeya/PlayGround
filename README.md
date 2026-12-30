# MEYA Battle Royale — Unity / Photon Fusion foundation

A first playable third-person multiplayer prototype foundation lives in [`Unity/`](Unity/README.md). It contains reusable Unity C# scripts for Fusion Host-mode sessions, an authoritative movement/combat loop, health/death/respawn, basic touch controls, and a deterministic low-poly test island.

**Quick start:** create a Unity 2022.3 LTS 3D project, import Photon Fusion 2, configure your Photon App ID, copy `Unity/Assets/MEYABattleRoyale` into the project, create/register the network player prefab, and follow the two-independent-client test in [`Unity/README.md`](Unity/README.md).

This repository does not include Unity or a Photon App ID, so no successful online match or 50-player performance result is claimed. Host mode is server-authoritative gameplay on the host player's machine, not a dedicated trusted server. The README documents the setup, limits, and production gates. No fake multiplayer is presented as online play.
