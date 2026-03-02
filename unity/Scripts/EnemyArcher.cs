using UnityEngine;

namespace Emberfall.Core
{
    public class EnemyArcher : EnemyAIBase
    {
        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] private float projectileSpeed = 10f;

        protected override void ExecuteAttack()
        {
            // TODO: Spawn and launch projectile toward target with cooldown cadence.
            _ = projectilePrefab;
            _ = projectileSpeed;
        }
    }
}
