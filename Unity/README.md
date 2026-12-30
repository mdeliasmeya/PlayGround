# MEYA Battle Royale — Fusion prototype foundation

This folder contains the first playable Unity prototype foundation. It uses **real Photon Fusion sessions**: it does not fabricate remote players or simulate a network when Photon is unavailable. The project root has no Unity installation or Photon App ID, so these scripts cannot be run or validated against independent clients from this workspace. Follow the setup and two-client test below before treating a build as verified.

## Included

- Third-person controller with desktop keyboard/mouse and mobile touch zones.
- Photon Fusion 2 `AutoHostOrClient` sessions, a 50-player room limit, room-code joining, quick match, disconnect status and manual reconnect.
- Host/State-Authority movement, hitscan validation, damage, death and timed respawn.
- Fusion `NetworkTransform` interpolation and replicated movement/health/animation parameters.
- Runtime low-poly island with shelters, rocks, trees, water and local lighting.
- Lightweight legacy OnGUI lobby/HUD so there are no UI asset dependencies.

> **Authority note:** this prototype runs in Fusion Host mode. The creator's client is the State Authority; this is authoritative simulation, but it is not a trusted dedicated server. Do not use host mode for ranked/monetized play without a dedicated server deployment, identity/authentication, anti-cheat policy and host-migration design.

## 1. Create the Unity project and install Fusion

1. Create a **Unity 2022.3 LTS** project (3D Core or URP). Copy this `Assets/MEYABattleRoyale` folder into the project's `Assets/` folder.
2. Download **Photon Fusion 2** from the Photon dashboard and import its Unity SDK. Fusion is distributed through Photon, so it is intentionally not represented as a guessed UPM package dependency here.
3. Create a Fusion App ID in the Photon dashboard. In Unity open **Fusion > Realtime Settings** (or the Fusion project setup wizard for the installed SDK) and enter the App ID. Use the same App ID and region for every test client.
4. Keep the legacy Input Manager available (`Project Settings > Player > Active Input Handling = Input Manager` or `Both`). This small prototype polls Unity's legacy axes and mouse/touch APIs.
5. Create a scene, add it to **Build Settings**, then add:
   - an empty `MEYA_Session` object with `MeyaSessionManager`;
   - an empty `MEYA_Island` object with `MeyaIslandBootstrap`.

## 2. Make and register the player prefab

Create a root object named `MEYA_Player` and configure it as follows:

1. Add Fusion `NetworkObject`, Fusion `NetworkTransform`, Unity `CharacterController`, and `MeyaNetworkPlayer` to the root. Keep the `NetworkTransform` on the same root as the `NetworkObject`.
2. Set the Character Controller to approximately **Height 2, Radius 0.38, Center (0, 1, 0), Slope Limit 45, Step Offset 0.3**. Do not add a Rigidbody.
3. Add a child called `VisualRoot`, positioned around `(0, 1, 0)`. For a placeholder, add a Capsule mesh as its child, remove the capsule's generated Collider, and scale it to about `(0.75, 0.95, 0.75)`. Optional: use a rigged character and Animator instead.
4. Assign `VisualRoot` to the player's `visualRoot` field. Assign its Animator if it has parameters named `MoveSpeed` (float) and `IsDead` (bool). Optional: create a child `Muzzle` around `(0, 1.35, 0.45)` and assign it to `muzzle`.
5. Make it a prefab under `Assets/Resources` or another project folder. Register it in Fusion's **Network Project Config / Prefab Table** as required by the imported Fusion 2 SDK.
6. Drag that prefab into `MeyaSessionManager.playerPrefab` (a `NetworkPrefabRef`). Save the scene.

The player script creates the local follow camera at runtime. `NetworkTransform` replicates/interpolates the root; the Character Controller only runs on State Authority. Since no custom prediction motor is included, client movement latency is governed by host RTT.

## 3. Play and test with independent clients

1. Open the configured scene and press Play. Select **Quick Match** to create/join `MEYA-QUICKMATCH-01`; or enter the same room code in two clients and select **Join / Create Room**.
2. Run a second **independent client process**: use a second machine, a standalone build, or an Editor plus a standalone build. Two windows controlling one shared Unity process do not count as separate network clients.
3. Confirm both players appear and move, hold fire and verify a hit reduces the target's health, then verify death and respawn after five seconds. Close one client and confirm the other remains connected. Rejoin using **Reconnect** (it rejoins the room as a fresh avatar; identity/state persistence is not included).
4. For Android, build an APK and test on real devices over Wi-Fi/mobile data. The left touch zone moves, upper-right drag aims, and lower-right hold fires. The on-screen hints are deliberately basic; replace them with Canvas controls when integrating production UX.

## Scripts and locations

| File | Unity location | Responsibility |
|---|---|---|
| `MeyaNetworkInput.cs` | `Assets/MEYABattleRoyale/Scripts/Networking/` | Tick input data and button identifiers |
| `MeyaSessionManager.cs` | `Assets/MEYABattleRoyale/Scripts/Networking/` | Lobby, Fusion runner, room start, player spawn/leave, status and reconnect |
| `MeyaNetworkPlayer.cs` | `Assets/MEYABattleRoyale/Scripts/Player/` | Authoritative movement, replicated state, validated hitscan, health/death/respawn, local camera |
| `MeyaMobileControls.cs` | `Assets/MEYABattleRoyale/Scripts/Controls/` | Touch-zone and desktop input source |
| `MeyaIslandBootstrap.cs` | `Assets/MEYABattleRoyale/Scripts/World/` | Deterministic local test island and low-cost materials |

## Prototype boundaries / production gates

- Quick Match intentionally targets one named Fusion session per region and admits at most 50 players. It is not a ranked queue or a matchmaking service; implement a lobby/session browser, skill/latency placement and overflow rooms before launch.
- A 50-player room limit is configured, **not benchmark-certified**. The prototype broadcasts character transforms without a tuned interest-management policy. Profile actual devices and network traffic; add area-of-interest culling, server capacity tests and a dedicated Fusion server before claiming 50-player production performance.
- Reconnect rejoins the same room but does not restore an authenticated account or prior avatar state. Add Photon/custom authentication, reconnect tokens, authoritative persistence and host migration before production.
- The test island is generated locally and deterministically; it has no loot, storm circle, inventory, teams, anti-cheat, server-side lag compensation or persistence yet.
- `MeyaNetworkPlayer` expects the supplied prefab to include a registered `NetworkObject` and `NetworkTransform`; forgetting either breaks spawning/synchronization. Assign the actual prefab reference in the scene before launch.
