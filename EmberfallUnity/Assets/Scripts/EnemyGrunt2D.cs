using UnityEngine;

namespace Emberfall.Core
{
    public class EnemyGrunt2D : EnemyAIBase2D
    {
        [SerializeField] private int contactDamage = 8;

        protected override void ExecuteAttack()
        {
            if (Target == null)
            {
                return;
            }

            float distance = Vector2.Distance(transform.position, Target.position);
            if (distance > attackRange + 0.1f)
            {
                return;
            }

            Health2D targetHealth = Target.GetComponentInParent<Health2D>();
            if (targetHealth == null)
            {
                return;
            }

            Vector2 dir = GetDirectionToTargetOrRight();
            targetHealth.ApplyDamage(contactDamage, dir, gameObject);
        }
    }
}
