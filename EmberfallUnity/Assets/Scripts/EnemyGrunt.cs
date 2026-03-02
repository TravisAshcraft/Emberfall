using UnityEngine;

namespace Emberfall.Core
{
    public class EnemyGrunt : EnemyAIBase
    {
        [SerializeField] private int contactDamage = 8;
        [SerializeField] private float contactKnockback = 1.5f;

        protected override void ExecuteAttack()
        {
            if (Target == null)
            {
                return;
            }

            Health targetHealth = Target.GetComponentInParent<Health>();
            if (targetHealth == null)
            {
                return;
            }

            Vector3 toTarget = (Target.position - transform.position);
            Vector3 dir = toTarget.sqrMagnitude > 0.001f ? toTarget.normalized : transform.forward;

            DamageInfo info = new DamageInfo
            {
                Amount = contactDamage,
                HitPoint = Target.position,
                HitDirection = dir,
                KnockbackForce = contactKnockback,
                Source = gameObject
            };

            targetHealth.ApplyDamage(info);
        }
    }
}
