using UnityEngine;

namespace Emberfall.Core
{
    public class LootGenerator : MonoBehaviour
    {
        [SerializeField] private int minGold = 5;
        [SerializeField] private int maxGold = 20;

        public int RollGold()
        {
            return Random.Range(minGold, maxGold + 1);
        }

        public string RollItemId()
        {
            // TODO: Replace with ScriptableObject-driven loot tables and rarity/affix rolls.
            return "item_placeholder";
        }
    }
}
