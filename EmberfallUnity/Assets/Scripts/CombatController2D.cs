using System.Collections.Generic;
using UnityEngine;

namespace Emberfall.Core
{
    public class CombatController2D : MonoBehaviour
    {
        [SerializeField] private int baseDamage = 12;
        [SerializeField] private float attackCooldown = 0.25f;
        [SerializeField] private float comboResetSeconds = 0.8f;
        [SerializeField] private int maxComboSteps = 3;
        [SerializeField] private float attackRange = 1.35f;
        [SerializeField] private float comboDamageBonus = 2f;
        [SerializeField] private LayerMask targetLayers = ~0;
        [SerializeField] private Transform attackOrigin;

        private float _lastAttackTime = -999f;
        private int _comboStep;
        private Vector2 _lastAttackDirection = Vector2.right;

        private readonly HashSet<Health2D> _hitThisSwing = new HashSet<Health2D>();

        public bool CanAttack => Time.time >= _lastAttackTime + attackCooldown;
        public float CooldownRemaining => Mathf.Max(0f, (_lastAttackTime + attackCooldown) - Time.time);

        public void TryAttack(Vector2 attackDirection)
        {
            if (!CanAttack)
            {
                return;
            }

            if (Time.time > _lastAttackTime + comboResetSeconds)
            {
                _comboStep = 0;
            }

            _comboStep = (_comboStep % Mathf.Max(1, maxComboSteps)) + 1;
            _lastAttackTime = Time.time;

            if (attackDirection.sqrMagnitude > 0.001f)
            {
                _lastAttackDirection = attackDirection.normalized;
            }

            DealMeleeHit();
        }

        private int GetDamage()
        {
            return Mathf.RoundToInt(baseDamage + (_comboStep - 1) * comboDamageBonus);
        }

        private void DealMeleeHit()
        {
            _hitThisSwing.Clear();

            Vector2 origin = attackOrigin != null ? (Vector2)attackOrigin.position : (Vector2)transform.position;
            Vector2 swingCenter = origin + (_lastAttackDirection * (attackRange * 0.55f));
            Collider2D[] hits = Physics2D.OverlapCircleAll(swingCenter, attackRange, targetLayers);

            int damage = GetDamage();
            for (int i = 0; i < hits.Length; i++)
            {
                Health2D health = hits[i].GetComponentInParent<Health2D>();
                if (health == null || health.gameObject == gameObject)
                {
                    continue;
                }

                if (!_hitThisSwing.Add(health))
                {
                    continue;
                }

                health.ApplyDamage(damage, _lastAttackDirection, gameObject);
            }
        }

        private void OnDrawGizmosSelected()
        {
            Vector2 origin = attackOrigin != null ? (Vector2)attackOrigin.position : (Vector2)transform.position;
            Vector2 center = origin + (_lastAttackDirection * (attackRange * 0.55f));
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(center, attackRange);
        }
    }
}
