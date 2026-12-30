# MEYA BATTLE ROYALE

Unity C# prototype scaffold for a third-person battle-royale game.

## Included prototype scripts
- PlayerMovement: third-person movement, sprint and jump.
- ThirdPersonCamera: follow camera with mouse and touch-look input.
- PlayerHealth: health, damage and healing.
- WeaponController: local hitscan firing, magazine and reload.
- MobileInput: shared touch input state.
- MobileJoystick: UI joystick component.
- MobileLookArea: touch-drag camera control.
- MobileActionButton: fire, sprint, jump and reload UI actions.
- SafeZoneController: local shrinking-zone prototype and outside-zone damage query.
- SupplyPickup: simple health pickup.
- NetworkSessionLauncher: starter Photon Fusion 2 host/client room launcher (requires the Fusion 2 SDK).

## Unity setup
1. Create a Unity 2022.3 LTS 3D project.
2. Copy this folder's Scripts directory into Assets/Scripts.
3. Add a CharacterController to a player object. Add PlayerMovement and PlayerHealth.
4. Add a Camera and ThirdPersonCamera; assign the player as target. Assign the camera to PlayerMovement and WeaponController.
5. Create a Canvas with an EventSystem. Add a joystick background and handle; attach MobileJoystick to the background and assign both RectTransforms.
6. Add a transparent UI panel on the right side for camera dragging; attach MobileLookArea.
7. Add four UI buttons and attach MobileActionButton. Select Fire, Sprint, Jump and Reload in the Inspector.
8. For the safe zone, create a flat cylinder/ring visual and assign it to SafeZoneController.zoneVisual. Add the component to an empty scene object.
9. For a health pickup, create a trigger collider, attach SupplyPickup, and set its amount.

## Important limitations
This repository is source code, not a complete Unity project. It does not contain scenes, character models, animation clips, terrain, final weapon assets, audio, UI prefabs, or an Android APK.

The current movement and weapon scripts are local prototypes. They are not network-authoritative and must not be used as-is for a competitive online game. Safe-zone state and damage must be controlled by the server in multiplayer. The NetworkSessionLauncher is only a room-connection starter. Network player spawning, replicated movement, server-side hit validation, anti-cheat, reconnect handling, matchmaking UI and full 50-player testing still need implementation with the Fusion SDK.

No Unity Editor compile, device test, multiplayer test, or APK build has been performed in this environment. GitHub Codespaces is a cloud code editor, not a Unity graphical build machine.
