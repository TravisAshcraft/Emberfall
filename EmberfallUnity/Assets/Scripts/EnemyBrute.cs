using UnityEngine;

namespace Emberfall.Core
{
    public class EnemyBrute : EnemyAIBase
    {
        [SerializeField] private int heavyDamage = 20;
        [SerializeField] private float windupSeconds = 1.25f;

        protected override void ExecuteAttack()
        {
            // TODO: Implement telegraphed heavy slam with knockback.
            _ = heavyDamage;
            _ = windupSeconds;
        }
    }
}
