using UnityEngine;
using UnityEngine.Events;

namespace MeyaBattleRoyale
{
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private UnityEvent onDeath;

        public float CurrentHealth { get; private set; }

        private void Awake()
        {
            CurrentHealth = maxHealth;
        }

        public void TakeDamage(float amount)
        {
            if (amount <= 0f || CurrentHealth <= 0f) return;

            CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
            if (CurrentHealth <= 0f)
                onDeath?.Invoke();
        }

        public void Heal(float amount)
        {
            if (amount <= 0f || CurrentHealth <= 0f) return;
            CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
        }

        public void ResetHealth()
        {
            CurrentHealth = maxHealth;
        }
    }
}
