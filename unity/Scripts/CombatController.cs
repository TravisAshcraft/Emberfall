using UnityEngine;

namespace Emberfall.Core
{
    public class CombatController : MonoBehaviour
    {
        [SerializeField] private int baseDamage = 10;
        [SerializeField] private float attackCooldown = 0.25f;
        [SerializeField] private float comboResetSeconds = 0.9f;
        [SerializeField] private int maxComboSteps = 3;
        [SerializeField] private float attackRange = 1.6f;
        [SerializeField] private LayerMask targetLayers = ~0;
        [SerializeField] private Transform attackOrigin;

        private float _lastAttackTime = -999f;
        private int _comboStep;

        public bool CanAttack => Time.time >= _lastAttackTime + attackCooldown;
        public int ComboStep => _comboStep;

        public void TryAttack()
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

            DealMeleeHit();
        }

        public int GetDamage()
        {
            return baseDamage + (_comboStep - 1) * 2;
        }

        private void DealMeleeHit()
        {
            Vector3 origin = attackOrigin != null ? attackOrigin.position : transform.position;
            Collider[] hits = Physics.OverlapSphere(origin, attackRange, targetLayers, QueryTriggerInteraction.Ignore);

            for (int i = 0; i < hits.Length; i++)
            {
                Health health = hits[i].GetComponentInParent<Health>();
                if (health == null)
                {
                    continue;
                }

                if (health.gameObject == gameObject)
                {
                    continue;
                }

                health.ApplyDamage(GetDamage());
            }
        }

        private void OnDrawGizmosSelected()
        {
            Vector3 origin = attackOrigin != null ? attackOrigin.position : transform.position;
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(origin, attackRange);
        }
    }
}
