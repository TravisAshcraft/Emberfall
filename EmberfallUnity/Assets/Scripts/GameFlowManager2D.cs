using System;
using UnityEngine;

namespace Emberfall.Core
{
    public class GameFlowManager2D : MonoBehaviour
    {
        public enum GameFlowState2D
        {
            Hub,
            InRun,
            Victory,
            Death
        }

        [SerializeField] private GameFlowState2D currentState = GameFlowState2D.Hub;
        [SerializeField] private RoomController2D roomController;
        [SerializeField] private Health2D playerHealth;
        [SerializeField] private bool autoStartRunOnPlay = true;

        public GameFlowState2D CurrentState => currentState;
        public event Action<GameFlowState2D> OnStateChanged;

        private void Awake()
        {
            if (roomController == null)
            {
                roomController = FindObjectOfType<RoomController2D>();
            }

            if (playerHealth == null)
            {
                PlayerController2D player = FindObjectOfType<PlayerController2D>();
                if (player != null)
                {
                    playerHealth = player.GetComponent<Health2D>();
                }
            }

            if (roomController != null)
            {
                roomController.OnRoomCleared += HandleRoomCleared;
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
                roomController.OnRoomCleared -= HandleRoomCleared;
            }

            if (playerHealth != null)
            {
                playerHealth.OnDied -= HandlePlayerDied;
            }
        }

        public void StartRun()
        {
            SetState(GameFlowState2D.InRun);
            if (playerHealth != null)
            {
                playerHealth.ResetHealthToFull();
            }

            if (roomController != null)
            {
                roomController.StartRoomEncounter();
            }
        }

        private void HandleRoomCleared()
        {
            if (currentState == GameFlowState2D.InRun)
            {
                SetState(GameFlowState2D.Victory);
            }
        }

        private void HandlePlayerDied(Health2D _)
        {
            if (currentState == GameFlowState2D.InRun)
            {
                SetState(GameFlowState2D.Death);
            }
        }

        private void SetState(GameFlowState2D state)
        {
            currentState = state;
            OnStateChanged?.Invoke(currentState);
        }
    }
}
