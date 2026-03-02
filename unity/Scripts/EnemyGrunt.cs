using UnityEngine;

namespace Emberfall.Core
{
    public class EnemyGrunt : EnemyAIBase
    {
        [SerializeField] private int contactDamage = 8;

        protected override void ExecuteAttack()
        {
            if (Target == null)
            {
                return;
            }

            Health targetHealth = Target.GetComponentInParent<Health>();
            if (targetHealth != null)
            {
                targetHealth.ApplyDamage(contactDamage);
            }
        }
    }
}
