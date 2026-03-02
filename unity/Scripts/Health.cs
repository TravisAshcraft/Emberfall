using System;
using UnityEngine;

namespace Emberfall.Core
{
    public class Health : MonoBehaviour
    {
        [SerializeField] private int maxHealth = 100;
        [SerializeField] private bool destroyOnDeath;

        private int _currentHealth;

        public int CurrentHealth => _currentHealth;
        public int MaxHealth => maxHealth;
        public bool IsDead => _currentHealth <= 0;

        public event Action<Health> OnDied;
        public event Action<int, int> OnHealthChanged;

        private void Awake()
        {
            _currentHealth = Mathf.Max(1, maxHealth);
            OnHealthChanged?.Invoke(_currentHealth, maxHealth);
        }

        public void ApplyDamage(int amount)
        {
            if (IsDead || amount <= 0)
            {
                return;
            }

            _currentHealth = Mathf.Max(0, _currentHealth - amount);
            OnHealthChanged?.Invoke(_currentHealth, maxHealth);

            if (_currentHealth == 0)
            {
                HandleDeath();
            }
        }

        public void Heal(int amount)
        {
            if (IsDead || amount <= 0)
            {
                return;
            }

            _currentHealth = Mathf.Min(maxHealth, _currentHealth + amount);
            OnHealthChanged?.Invoke(_currentHealth, maxHealth);
        }

        public void ResetHealthToFull()
        {
            _currentHealth = Mathf.Max(1, maxHealth);
            OnHealthChanged?.Invoke(_currentHealth, maxHealth);
        }

        private void HandleDeath()
        {
            OnDied?.Invoke(this);

            EnemyAIBase enemyAi = GetComponent<EnemyAIBase>();
            if (enemyAi != null)
            {
                enemyAi.OnDeath();
            }

            if (destroyOnDeath)
            {
                Destroy(gameObject, 0.05f);
            }
        }
    }
}
