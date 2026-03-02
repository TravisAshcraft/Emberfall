using System;
using UnityEngine;

namespace Emberfall.Core
{
    public class GameFlowManager : MonoBehaviour
    {
        public enum GameFlowState
        {
            Hub,
            InRun,
            Victory,
            Death
        }

        [SerializeField] private GameFlowState currentState = GameFlowState.Hub;
        [SerializeField] private DungeonRunManager dungeonRunManager;
        [SerializeField] private RoomController roomController;
        [SerializeField] private Health playerHealth;
        [SerializeField] private bool autoStartRunOnPlay;

        private bool _hasStartedRun;

        public GameFlowState CurrentState => currentState;

        public event Action<GameFlowState> OnStateChanged;

        private void Awake()
        {
            if (dungeonRunManager == null)
            {
                dungeonRunManager = FindObjectOfType<DungeonRunManager>();
            }

            if (roomController == null)
            {
                roomController = FindObjectOfType<RoomController>();
            }

            if (playerHealth == null)
            {
                PlayerController player = FindObjectOfType<PlayerController>();
                if (player != null)
                {
                    playerHealth = player.GetComponent<Health>();
                }
            }

            if (roomController != null)
            {
                roomController.OnRoomClearedEvent += HandleRoomCleared;
            }

            if (playerHealth != null)
            {
                playerHealth.OnDied += HandlePlayerDied;
            }
        }

        private void Start()
        {
            SetState(currentState);

            if (autoStartRunOnPlay)
            {
                StartRun();
            }
        }

        private void OnDestroy()
        {
            if (roomController != null)
            {
                roomController.OnRoomClearedEvent -= HandleRoomCleared;
            }

            if (playerHealth != null)
            {
                playerHealth.OnDied -= HandlePlayerDied;
            }
        }

        public void StartRun()
        {
            if (_hasStartedRun && currentState == GameFlowState.InRun)
            {
                return;
            }

            _hasStartedRun = true;
            SetState(GameFlowState.InRun);

            if (dungeonRunManager != null)
            {
                dungeonRunManager.GenerateRun();
            }

            if (playerHealth != null)
            {
                playerHealth.ResetHealthToFull();
            }

            if (roomController != null)
            {
                roomController.StartRoomEncounter();
            }
        }

        public void CompleteRun(bool victory)
        {
            SetState(victory ? GameFlowState.Victory : GameFlowState.Death);
        }

        public void ReturnToHub()
        {
            SetState(GameFlowState.Hub);
        }

        private void HandleRoomCleared(RoomController clearedRoom)
        {
            _ = clearedRoom;

            if (currentState != GameFlowState.InRun)
            {
                return;
            }

            if (dungeonRunManager == null)
            {
                CompleteRun(true);
                return;
            }

            string roomType = dungeonRunManager.GetCurrentRoomType();
            if (string.IsNullOrEmpty(roomType))
            {
                CompleteRun(true);
                return;
            }

            if (roomType == "Boss")
            {
                CompleteRun(true);
                return;
            }

            dungeonRunManager.AdvanceRoom();

            if (roomController != null)
            {
                roomController.StartRoomEncounter();
            }
        }

        private void HandlePlayerDied(Health health)
        {
            _ = health;

            if (currentState == GameFlowState.InRun)
            {
                CompleteRun(false);
            }
        }

        private void SetState(GameFlowState newState)
        {
            currentState = newState;
            OnStateChanged?.Invoke(currentState);
        }
    }
}
