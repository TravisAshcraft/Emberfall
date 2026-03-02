using UnityEngine;

namespace Emberfall.Core
{
    public class CombatController : MonoBehaviour
    {
        [SerializeField] private int baseDamage = 10;
        [SerializeField] private float attackCooldown = 0.2f;
        [SerializeField] private float comboResetSeconds = 0.75f;
        [SerializeField] private int maxComboSteps = 3;
        [SerializeField] private float attackRange = 1.75f;
        [SerializeField] private float comboDamageBonus = 2f;
        [SerializeField] private float hitKnockbackForce = 2.5f;
        [SerializeField] private float cameraShakeOnHit = 0.08f;
        [SerializeField] private LayerMask targetLayers = ~0;
        [SerializeField] private Transform attackOrigin;
        [SerializeField] private SmoothFollowCamera shakeReceiver;

        private float _lastAttackTime = -999f;
        private int _comboStep;

        public bool CanAttack => Time.time >= _lastAttackTime + attackCooldown;
        public int ComboStep => _comboStep;
        public float AttackCooldown => attackCooldown;
        public float CooldownRemaining => Mathf.Max(0f, (_lastAttackTime + attackCooldown) - Time.time);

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
            return Mathf.RoundToInt(baseDamage + (_comboStep - 1) * comboDamageBonus);
        }

        private void DealMeleeHit()
        {
            Vector3 origin = attackOrigin != null ? attackOrigin.position : transform.position;
            Collider[] hits = Physics.OverlapSphere(origin, attackRange, targetLayers, QueryTriggerInteraction.Ignore);
            bool landedHit = false;

            for (int i = 0; i < hits.Length; i++)
            {
                Health health = hits[i].GetComponentInParent<Health>();
                if (health == null || health.gameObject == gameObject)
                {
                    continue;
                }

                Vector3 toTarget = health.transform.position - transform.position;
                Vector3 dir = toTarget.sqrMagnitude > 0.001f ? toTarget.normalized : transform.forward;

                DamageInfo info = new DamageInfo
                {
                    Amount = GetDamage(),
                    HitPoint = hits[i].ClosestPoint(origin),
                    HitDirection = dir,
                    KnockbackForce = hitKnockbackForce,
                    Source = gameObject
                };

                health.ApplyDamage(info);
                landedHit = true;
            }

            if (landedHit && shakeReceiver != null && cameraShakeOnHit > 0f)
            {
                shakeReceiver.AddShakeImpulse(cameraShakeOnHit);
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
