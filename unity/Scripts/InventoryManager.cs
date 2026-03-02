using System.Collections.Generic;
using UnityEngine;

namespace Emberfall.Core
{
    public class InventoryManager : MonoBehaviour
    {
        private readonly List<string> _itemIds = new List<string>();

        public IReadOnlyList<string> ItemIds => _itemIds;

        public void AddItem(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return;
            }

            _itemIds.Add(itemId);
            // TODO: Trigger inventory changed UI event.
        }

        public bool RemoveItem(string itemId)
        {
            return _itemIds.Remove(itemId);
        }

        public void EquipItem(string itemId)
        {
            // TODO: Validate slot compatibility and apply stat modifiers.
            _ = itemId;
        }
    }
}
