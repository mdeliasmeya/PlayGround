using System;
using System.Collections.Generic;
using Fusion;
using Fusion.Sockets;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MEYA.BattleRoyale
{
    /// <summary>
    /// Fusion Host-mode session bootstrap, 50-player room configuration, spawning and connection UX.
    /// Host mode means the creating player's machine is authoritative; use a dedicated Fusion
    /// Server/Cloud deployment for ranked or cheat-sensitive production matches.
    /// </summary>
    public sealed class MeyaSessionManager : MonoBehaviour, INetworkRunnerCallbacks
    {
        private const int RoomCapacity = 50;
        private const string QuickMatchRoom = "MEYA-QUICKMATCH-01";
        public static MeyaSessionManager Instance { get; private set; }

        [SerializeField] private NetworkPrefabRef playerPrefab;
        [SerializeField] private string defaultRoom = QuickMatchRoom;

        private NetworkRunner _runner;
        private string _room = QuickMatchRoom;
        private string _status = "Offline — choose Quick Match or enter a room code";
        private string _error = string.Empty;
        private bool _connecting;
        private int _connectedPlayers;
        private MeyaNetworkPlayer _localAvatar;

        public static Vector3 PickSpawnPosition()
        {
            // Simple deterministic-safe land points; avoids the shelters and center landing pad.
            for (int attempt = 0; attempt < 20; attempt++)
            {
                Vector2 p = UnityEngine.Random.insideUnitCircle * 92f;
                if (p.sqrMagnitude < 500f) continue;
                return new Vector3(p.x, 1.2f, p.y);
            }
            return new Vector3(28f, 1.2f, 24f);
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            _room = string.IsNullOrWhiteSpace(defaultRoom) ? QuickMatchRoom : defaultRoom;
            if (GetComponent<MeyaMobileControls>() == null) gameObject.AddComponent<MeyaMobileControls>();
        }

        private async void StartSession(string requestedRoom)
        {
            if (_connecting || (_runner != null && _runner.IsRunning)) return;
            if (!playerPrefab.IsValid)
            {
                _error = "Assign the MeyaNetworkPlayer prefab in MeyaSessionManager.";
                _status = "Setup required";
                return;
            }

            _connecting = true;
            _error = string.Empty;
            _status = "Connecting to Photon Cloud…";
            _room = NormalizeRoom(requestedRoom);
            if (_runner != null) await StopRunner();

            var runnerObject = new GameObject("MEYA_NetworkRunner");
            runnerObject.transform.SetParent(transform);
            _runner = runnerObject.AddComponent<NetworkRunner>();
            _runner.ProvideInput = true;
            _runner.AddCallbacks(this);
            var sceneManager = runnerObject.AddComponent<NetworkSceneManagerDefault>();

            try
            {
                StartGameResult result = await _runner.StartGame(new StartGameArgs
                {
                    GameMode = GameMode.AutoHostOrClient,
                    SessionName = _room,
                    PlayerCount = RoomCapacity,
                    Scene = SceneRef.FromIndex(SceneManager.GetActiveScene().buildIndex),
                    SceneManager = sceneManager
                });

                _connecting = false;
                if (result.Ok)
                {
                    _status = $"Connected · {_room} · {( _runner.IsServer ? "Host / server authority" : "Client")}";
                    _error = string.Empty;
                }
                else
                {
                    _status = "Connection failed";
                    _error = $"{result.ShutdownReason}: {result.ErrorMessage}";
                    await StopRunner();
                }
            }
            catch (Exception exception)
            {
                _connecting = false;
                _status = "Connection failed";
                _error = exception.Message;
                await StopRunner();
            }
        }

        private async System.Threading.Tasks.Task StopRunner()
        {
            NetworkRunner oldRunner = _runner;
            _runner = null;
            _connectedPlayers = 0;
            _localAvatar = null;
            if (oldRunner != null)
            {
                oldRunner.RemoveCallbacks(this);
                if (oldRunner.IsRunning) await oldRunner.Shutdown();
                Destroy(oldRunner.gameObject);
            }
        }

        private static string NormalizeRoom(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return QuickMatchRoom;
            string clean = string.Empty;
            foreach (char c in value.Trim().ToUpperInvariant())
                if (char.IsLetterOrDigit(c) || c == '-') clean += c;
            return string.IsNullOrEmpty(clean) ? QuickMatchRoom : clean.Substring(0, Mathf.Min(clean.Length, 24));
        }

        private void OnGUI()
        {
            if (_runner != null && _runner.IsRunning)
            {
                GUI.Box(new Rect(18, 18, 310, 106), "MEYA BATTLE ROYALE  /  ONLINE");
                GUI.Label(new Rect(34, 48, 280, 24), _status);
                GUI.Label(new Rect(34, 73, 280, 24), $"Players: {_connectedPlayers} / {RoomCapacity}  ·  Room: {_room}");
                GUI.Label(new Rect(34, 96, 280, 22), _localAvatar != null ? $"HP {_localAvatar.Health}  ·  {_localAvatar.Alive ? "ALIVE" : "RESPAWNING"}" : "WASD / left stick · drag to aim · hold FIRE");
                GUI.Box(new Rect(Screen.width - 188, 18, 170, 52), "SERVER AUTHORITY\nPhoton Fusion 2");
                return;
            }

            float panelWidth = Mathf.Min(510f, Screen.width - 32f);
            float panelHeight = Mathf.Min(400f, Screen.height - 32f);
            Rect panel = new Rect((Screen.width - panelWidth) * 0.5f, (Screen.height - panelHeight) * 0.5f, panelWidth, panelHeight);
            GUI.Box(panel, "");
            GUILayout.BeginArea(new Rect(panel.x + 24, panel.y + 20, panel.width - 48, panel.height - 40));
            GUILayout.Label("MEYA  /  BATTLE ROYALE", BigLabel());
            GUILayout.Label("ONLINE PLAYTEST  ·  PHOTON FUSION 2", MutedLabel());
            GUILayout.Space(12);
            GUILayout.Label(_status);
            if (!string.IsNullOrEmpty(_error)) GUILayout.Label(_error, ErrorLabel());
            GUILayout.Space(12);
            GUI.enabled = !_connecting;
            if (GUILayout.Button(_connecting ? "CONNECTING…" : "QUICK MATCH  ·  50 PLAYER ROOM", GUILayout.Height(48)))
                StartSession(QuickMatchRoom);
            GUILayout.Space(8);
            GUILayout.Label("Room code");
            _room = GUILayout.TextField(_room, 24);
            if (GUILayout.Button("JOIN / CREATE ROOM", GUILayout.Height(40))) StartSession(_room);
            if (_runner != null && GUILayout.Button("RECONNECT", GUILayout.Height(34))) StartSession(_room);
            GUI.enabled = true;
            GUILayout.FlexibleSpace();
            GUILayout.Label("Real Photon sessions only — no local multiplayer simulation.", MutedLabel());
            GUILayout.EndArea();
        }

        private static GUIStyle BigLabel() => new GUIStyle(GUI.skin.label) { fontSize = 24, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
        private static GUIStyle MutedLabel() => new GUIStyle(GUI.skin.label) { fontSize = 12, normal = { textColor = new Color(0.65f, 0.75f, 0.75f) } };
        private static GUIStyle ErrorLabel() => new GUIStyle(GUI.skin.label) { wordWrap = true, normal = { textColor = new Color(1f, 0.5f, 0.4f) } };

        public void OnPlayerJoined(NetworkRunner runner, PlayerRef player)
        {
            _connectedPlayers++;
            if (!runner.IsServer) return;
            Vector3 position = PickSpawnPosition();
            NetworkObject avatar = runner.Spawn(playerPrefab, position, Quaternion.identity, player);
            runner.SetPlayerObject(player, avatar);
        }

        public void RegisterLocalAvatar(MeyaNetworkPlayer avatar) => _localAvatar = avatar;

        public void OnPlayerLeft(NetworkRunner runner, PlayerRef player)
        {
            _connectedPlayers = Mathf.Max(0, _connectedPlayers - 1);
            if (runner.IsServer && runner.TryGetPlayerObject(player, out NetworkObject avatar))
                runner.Despawn(avatar);
        }

        public void OnInput(NetworkRunner runner, NetworkInput networkInput)
        {
            MeyaMobileControls controls = MeyaMobileControls.Instance;
            var input = new MeyaNetworkInput
            {
                Move = controls != null ? controls.Move : new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")),
                Look = controls != null ? controls.ConsumeLook() : Vector2.zero,
                Buttons = default
            };
            input.Buttons.Set(MeyaButtons.Fire, controls != null && controls.FireHeld || Input.GetMouseButton(0));
            input.Buttons.Set(MeyaButtons.Jump, controls != null && controls.JumpPressed);
            networkInput.Set(input);
        }

        public void OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input) { }
        public void OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason)
        {
            _connecting = false;
            _status = "Disconnected";
            _error = shutdownReason.ToString();
            _connectedPlayers = 0;
        }
        public void OnConnectedToServer(NetworkRunner runner) { _status = "Connected — syncing island…"; }
        public void OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason)
        {
            _status = "Disconnected — use Reconnect to rejoin";
            _error = reason.ToString();
            _connectedPlayers = 0;
        }
        public void OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token) => request.Accept();
        public void OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason)
        {
            _status = "Could not reach Photon Cloud";
            _error = reason.ToString();
            _connecting = false;
        }
        public void OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message) { }
        public void OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList) { }
        public void OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data) { }
        public void OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken)
        {
            _status = "Host migration required — reconnect to continue";
            _error = "This prototype uses player-hosted rooms. Enable Fusion host migration for live service.";
        }
        public void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, ArraySegment<byte> data) { }
        public void OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey key, float progress) { }
        public void OnSceneLoadDone(NetworkRunner runner) { }
        public void OnSceneLoadStart(NetworkRunner runner) { }
        public void OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
        public void OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }

        private async void OnDestroy()
        {
            if (Instance == this) Instance = null;
            if (_runner != null) await StopRunner();
        }
    }
}
