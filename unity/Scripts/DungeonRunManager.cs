using System.Collections.Generic;
using UnityEngine;

namespace Emberfall.Core
{
    public class DungeonRunManager : MonoBehaviour
    {
        [SerializeField] private int minRooms = 10;
        [SerializeField] private int maxRooms = 12;

        private readonly List<string> _roomSequence = new List<string>();
        private int _currentRoomIndex;

        public IReadOnlyList<string> RoomSequence => _roomSequence;

        public void GenerateRun()
        {
            _roomSequence.Clear();
            _currentRoomIndex = 0;

            int roomCount = Random.Range(minRooms, maxRooms + 1);
            for (int i = 0; i < roomCount - 1; i++)
            {
                _roomSequence.Add("Combat");
            }

            _roomSequence.Add("Boss");
            // TODO: Add branching, chest/shrine room insertion, and weighted generation rules.
        }

        public string GetCurrentRoomType()
        {
            if (_roomSequence.Count == 0 || _currentRoomIndex >= _roomSequence.Count)
            {
                return string.Empty;
            }

            return _roomSequence[_currentRoomIndex];
        }

        public void AdvanceRoom()
        {
            _currentRoomIndex++;
            // TODO: Trigger scene transition or room streaming logic.
        }
    }
}
