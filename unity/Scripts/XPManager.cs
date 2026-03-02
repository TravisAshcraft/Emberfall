using UnityEngine;

namespace Emberfall.Core
{
    public class XPManager : MonoBehaviour
    {
        [SerializeField] private int level = 1;
        [SerializeField] private int currentXp;
        [SerializeField] private int xpToNextLevel = 100;

        public int Level => level;
        public int CurrentXp => currentXp;
        public int XpToNextLevel => xpToNextLevel;

        public void AddXp(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            currentXp += amount;

            while (currentXp >= xpToNextLevel)
            {
                currentXp -= xpToNextLevel;
                LevelUp();
            }
        }

        private void LevelUp()
        {
            level++;
            xpToNextLevel = Mathf.RoundToInt(xpToNextLevel * 1.2f);
            // TODO: Present level-up choices and apply selected perk.
        }
    }
}
