using System;
using System.Collections.Generic;
using UnityEngine;

namespace Emberfall.Core
{
    public class RoomController : MonoBehaviour
    {
        [SerializeField] private List<GameObject> wavePrefabs = new List<GameObject>();
        [SerializeField] private Transform waveSpawnPoint;
        [SerializeField] private Transform playerTarget;

        private readonly List<GameObject> _spawnedWaveRoots = new List<GameObject>();
        private int _activeWaveIndex = -1;
        private int _aliveEnemyCount;

        public bool IsCleared => _activeWaveIndex >= wavePrefabs.Count && _aliveEnemyCount <= 0;
        public int ActiveWaveNumber => Mathf.Clamp(_activeWaveIndex + 1, 0, Mathf.Max(0, wavePrefabs.Count));
        public int TotalWaveCount => wavePrefabs.Count;

        public event Action<RoomController> OnEncounterStarted;
        public event Action<RoomController> OnRoomClearedEvent;
        public event Action<int, int> OnWaveChanged;

        private void Awake()
        {
            if (waveSpawnPoint == null)
            {
                waveSpawnPoint = transform;
            }

            if (wavePrefabs.Count == 0)
            {
                PlaytestWaveTemplate[] templates = GetComponentsInChildren<PlaytestWaveTemplate>(true);
                for (int i = 0; i < templates.Length; i++)
                {
                    if (templates[i] != null)
                    {
                        wavePrefabs.Add(templates[i].gameObject);
                    }
                }
            }
        }

        public void StartRoomEncounter()
        {
            CleanupSpawnedWaveRoots();
            _activeWaveIndex = -1;
            _aliveEnemyCount = 0;
            OnEncounterStarted?.Invoke(this);
            SpawnNextWave();
        }

        public void RegisterEnemyDeath()
        {
            _aliveEnemyCount = Mathf.Max(0, _aliveEnemyCount - 1);

            if (_aliveEnemyCount == 0)
            {
                SpawnNextWave();
            }
        }

        private void SpawnNextWave()
        {
            _activeWaveIndex++;

            if (_activeWaveIndex >= wavePrefabs.Count)
            {
                OnWaveChanged?.Invoke(wavePrefabs.Count, wavePrefabs.Count);
                OnRoomCleared();
                return;
            }

            GameObject wavePrefab = wavePrefabs[_activeWaveIndex];
            if (wavePrefab == null)
            {
                SpawnNextWave();
                return;
            }

            Vector3 spawnPos = waveSpawnPoint != null ? waveSpawnPoint.position : transform.position;
            Quaternion spawnRot = waveSpawnPoint != null ? waveSpawnPoint.rotation : Quaternion.identity;

            GameObject waveRoot = Instantiate(wavePrefab, spawnPos, spawnRot, transform);
            _spawnedWaveRoots.Add(waveRoot);

            EnemyAIBase[] enemies = waveRoot.GetComponentsInChildren<EnemyAIBase>(true);
            _aliveEnemyCount = enemies.Length;

            if (playerTarget == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    playerTarget = player.transform;
                }
            }

            for (int i = 0; i < enemies.Length; i++)
            {
                if (playerTarget != null)
                {
                    enemies[i].SetTarget(playerTarget);
                }
            }

            OnWaveChanged?.Invoke(ActiveWaveNumber, TotalWaveCount);

            if (_aliveEnemyCount == 0)
            {
                SpawnNextWave();
            }
        }

        private void OnRoomCleared()
        {
            OnRoomClearedEvent?.Invoke(this);
        }

        private void CleanupSpawnedWaveRoots()
        {
            for (int i = 0; i < _spawnedWaveRoots.Count; i++)
            {
                if (_spawnedWaveRoots[i] != null)
                {
                    Destroy(_spawnedWaveRoots[i]);
                }
            }

            _spawnedWaveRoots.Clear();
        }
    }
}
