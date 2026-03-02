using UnityEngine;

namespace Emberfall.Core
{
    public class BossAshfangController : EnemyAIBase
    {
        [SerializeField] private int currentPhase = 1;

        protected override void ExecuteAttack()
        {
            // TODO: Implement Ashfang attack suite (slam, charge, adds) by phase.
        }

        public void AdvancePhase(int phase)
        {
            currentPhase = Mathf.Max(1, phase);
            // TODO: Adjust move set, cooldowns, and summoning rules.
        }
    }
}
