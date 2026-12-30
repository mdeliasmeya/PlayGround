# MEYA BATTLE ROYALE

A Unity C# starter scaffold for a third-person battle-royale prototype.

## Current scope
- Basic third-person character movement and jump.
- Simple follow camera.
- Player health and damage handling.
- Basic hitscan weapon prototype with ammo and reload.
- Starter scripts only; no finished game assets or APK.

## Unity setup
1. Create a new Unity 3D project (Unity 2022.3 LTS or a compatible newer LTS).
2. Copy the contents of the `Scripts` folder into your project's `Assets/Scripts` folder.
3. Add a CharacterController to the player object.
4. Attach PlayerMovement and PlayerHealth to the player.
5. Add a Camera to the scene and attach ThirdPersonCamera; assign the player as target.
6. Attach WeaponController to the player and assign a camera transform as the aim origin.

## Important
This is an initial local prototype scaffold. Photon Fusion 2 networking, matchmaking, server-authoritative hit validation, safe zone, inventory, map, art, audio, animations, anti-cheat and Android build are not included yet. Do not treat this as a completed online game.

The scripts have not been compiled in Unity in this environment. Unity Editor and the Fusion SDK are required for actual project validation and multiplayer implementation.
