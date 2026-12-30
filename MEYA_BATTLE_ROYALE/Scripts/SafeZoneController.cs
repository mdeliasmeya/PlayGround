using UnityEngine;

namespace MeyaBattleRoyale
{
    // Local prototype only. A networked game must have the server control zone state.
    public class SafeZoneController : MonoBehaviour
    {
        [SerializeField] private Transform zoneVisual;
        [SerializeField] private Vector3 center;
        [SerializeField] private float startRadius = 180f;
        [SerializeField] private float endRadius = 12f;
        [SerializeField] private float shrinkDelay = 45f;
        [SerializeField] private float shrinkDuration = 300f;
        [SerializeField] private float outsideDamagePerSecond = 5f;

        private float elapsed;
        public float CurrentRadius { get; private set; }

        private void Start()
        {
            CurrentRadius = startRadius;
            UpdateVisual();
        }

        private void Update()
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01((elapsed - shrinkDelay) / Mathf.Max(1f, shrinkDuration));
            CurrentRadius = Mathf.Lerp(startRadius, endRadius, t);
            UpdateVisual();
        }

        public bool IsInside(Vector3 position)
        {
            Vector2 a = new Vector2(position.x, position.z);
            Vector2 b = new Vector2(center.x, center.z);
            return Vector2.Distance(a, b) <= CurrentRadius;
        }

        public float DamageForFrame(Vector3 position)
        {
            return IsInside(position) ? 0f : outsideDamagePerSecond * Time.deltaTime;
        }

        private void UpdateVisual()
        {
            if (zoneVisual == null) return;
            zoneVisual.position = center;
            zoneVisual.localScale = new Vector3(CurrentRadius * 2f, zoneVisual.localScale.y, CurrentRadius * 2f);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(center, Application.isPlaying ? CurrentRadius : startRadius);
        }
    }
}
