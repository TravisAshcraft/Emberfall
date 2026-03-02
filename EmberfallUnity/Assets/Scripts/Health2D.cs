using System;
using UnityEngine;

namespace Emberfall.Core
{
    [DisallowMultipleComponent]
    public class Health2D : MonoBehaviour
    {
        [SerializeField] private Health health;

        public int CurrentHealth => health != null ? health.CurrentHealth : 0;
        public int MaxHealth => health != null ? health.MaxHealth : 0;
        public bool IsDead => health == null || health.IsDead;

        public event Action<Health2D> OnDied;
        public event Action<int, int> OnHealthChanged;

        private void Awake()
        {
            if (health == null)
            {
                health = GetComponent<Health>();
            }

            if (health == null)
            {
                health = gameObject.AddComponent<Health>();
            }

            health.OnDied += HandleDied;
            health.OnHealthChanged += HandleHealthChanged;
        }

        private void OnDestroy()
        {
            if (health != null)
            {
                health.OnDied -= HandleDied;
                health.OnHealthChanged -= HandleHealthChanged;
            }
        }

        public void ApplyDamage(int amount, Vector2 direction, GameObject source)
        {
            if (health == null)
            {
                return;
            }

            PlayerController2D player = GetComponentInParent<PlayerController2D>();
            if (player != null && player.IsInvulnerable)
            {
                return;
            }

            DamageInfo info = new DamageInfo
            {
                Amount = amount,
                HitPoint = transform.position,
                HitDirection = new Vector3(direction.x, 0f, direction.y),
                KnockbackForce = 0f,
                Source = source
            };

            health.ApplyDamage(info);
        }

        public void ResetHealthToFull()
        {
            if (health != null)
            {
                health.ResetHealthToFull();
            }
        }

        private void HandleDied(Health _)
        {
            OnDied?.Invoke(this);
        }

        private void HandleHealthChanged(int current, int max)
        {
            OnHealthChanged?.Invoke(current, max);
        }
    }
}
