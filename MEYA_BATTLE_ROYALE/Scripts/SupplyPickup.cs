using UnityEngine;

namespace MeyaBattleRoyale
{
    public class SupplyPickup : MonoBehaviour
    {
        public enum SupplyType { Health }
        [SerializeField] private SupplyType supplyType = SupplyType.Health;
        [SerializeField] private float amount = 25f;
        [SerializeField] private float rotateSpeed = 70f;

        private void Update()
        {
            transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
        }

        private void OnTriggerEnter(Collider other)
        {
            PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
            if (health == null) return;

            if (supplyType == SupplyType.Health)
                health.Heal(amount);

            Destroy(gameObject);
        }
    }
}
