using System;
using UnityEngine;

namespace _Root.Scripts
{
    public class Health : MonoBehaviour
    {
        [SerializeField] private float maxHealth = 100f;

        public float MaxHealth => maxHealth;
        public float CurrentHealth { get; private set; }
        public float NormalizedHealth  => CurrentHealth / maxHealth;
        public bool IsDead => CurrentHealth <= 0f;

        public event Action OnDeath;
        public event Action<float> OnHealthChanged;
        public event Action<float> OnDamaged;

        private void Awake()
        {
            CurrentHealth = maxHealth;
        }

        public void TakeDamage(float amount)
        {
            if (IsDead) return;

            CurrentHealth = Mathf.Max(0f, CurrentHealth - Mathf.Abs(amount));
            OnHealthChanged?.Invoke(CurrentHealth);
            OnDamaged?.Invoke(Mathf.Abs(amount));

            if (IsDead)
                OnDeath?.Invoke();
        
            Debug.Log($"{gameObject.name} took {amount} damage. Current health: {CurrentHealth}/{maxHealth}");
        }

        public void Heal(float amount)
        {
            if (IsDead) return;

            CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + Mathf.Abs(amount));
            OnHealthChanged?.Invoke(CurrentHealth);
        }

        public void RestoreFull()
        {
            CurrentHealth = maxHealth;
            OnHealthChanged?.Invoke(CurrentHealth);
        }

        public float GetHealthPercentage() => CurrentHealth / maxHealth;
    }
}
