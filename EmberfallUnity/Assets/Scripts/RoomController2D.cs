using System;
using System.Collections.Generic;
using UnityEngine;

namespace Emberfall.Core
{
    public class RoomController2D : MonoBehaviour
    {
        [SerializeField] private List<GameObject> wavePrefabs = new List<GameObject>();
        [SerializeField] private Transform waveSpawnPoint;
        [SerializeField] private Transform playerTarget;

        private readonly List<GameObject> _spawnedWaveRoots = new List<GameObject>();
        private int _activeWaveIndex = -1;
        private int _aliveEnemyCount;

        public int ActiveWaveNumber => Mathf.Clamp(_activeWaveIndex + 1, 0, Mathf.Max(0, wavePrefabs.Count));
        public int TotalWaveCount => wavePrefabs.Count;

        public event Action OnRoomCleared;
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
                    wavePrefabs.Add(templates[i].gameObject);
                }
            }
        }

        public void StartRoomEncounter()
        {
            CleanupSpawnedWaves();
            _activeWaveIndex = -1;
            _aliveEnemyCount = 0;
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
                OnRoomCleared?.Invoke();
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
            waveRoot.SetActive(true);
            _spawnedWaveRoots.Add(waveRoot);

            EnemyAIBase2D[] enemies = waveRoot.GetComponentsInChildren<EnemyAIBase2D>(true);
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

        private void CleanupSpawnedWaves()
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
