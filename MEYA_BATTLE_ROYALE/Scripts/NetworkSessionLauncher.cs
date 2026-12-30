using System.Threading.Tasks;
using Fusion;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MeyaBattleRoyale
{
    // Starter connection menu. Requires Photon Fusion 2 in the Unity project.
    // The first peer creates the room as Host; later peers join as Clients.
    public class NetworkSessionLauncher : MonoBehaviour
    {
        [SerializeField] private string sessionName = "MEYA-BATTLE-ROOM";
        [SerializeField, Range(2, 50)] private int maxPlayers = 50;

        private NetworkRunner runner;
        private bool starting;
        private string status = "Not connected";

        private async Task StartSession()
        {
            if (starting || runner != null)
                return;

            starting = true;
            status = "Connecting...";
            runner = gameObject.AddComponent<NetworkRunner>();
            runner.ProvideInput = true;

            var sceneRef = SceneRef.FromIndex(SceneManager.GetActiveScene().buildIndex);
            var sceneInfo = new NetworkSceneInfo();
            if (sceneRef.IsValid)
                sceneInfo.AddSceneRef(sceneRef, LoadSceneMode.Single);

            var sceneManager = gameObject.AddComponent<NetworkSceneManagerDefault>();
            var result = await runner.StartGame(new StartGameArgs
            {
                GameMode = GameMode.AutoHostOrClient,
                SessionName = sessionName,
                PlayerCount = maxPlayers,
                Scene = sceneInfo,
                SceneManager = sceneManager
            });

            starting = false;
            status = result.Ok
                ? "Connected to room: " + sessionName
                : "Connection failed: " + result.ShutdownReason;

            if (!result.Ok)
            {
                Destroy(runner);
                runner = null;
            }

            Debug.Log("[MEYA BATTLE ROYALE] " + status);
        }

        private void OnGUI()
        {
            const int width = 260;
            const int height = 54;
            int left = 20;
            int top = 20;

            GUI.Label(new Rect(left, top, width + 100, 28), "MEYA BATTLE ROYALE - NETWORK");
            GUI.Label(new Rect(left, top + 30, width + 100, 28), status);

            GUI.enabled = !starting && runner == null;
            if (GUI.Button(new Rect(left, top + 65, width, height), "PLAY ONLINE"))
                _ = StartSession();
            GUI.enabled = true;
        }
    }
}
