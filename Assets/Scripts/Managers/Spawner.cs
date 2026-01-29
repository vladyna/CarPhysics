using UnityEngine;
using Unity.Netcode;
using Zenject;
using CarPhysics.Managers.Abstractions;
using System.Collections.Generic;

namespace CarPhysics.Managers
{
    public class Spawner : MonoBehaviour
    {
        [Header("Single Player Prefabs")]
        [SerializeField] private Player.PlayerController _spPlayerPrefab;
        [SerializeField] private GameObject[] _spVehiclePrefabs;

        [Header("Multiplayer Prefabs")]
        [SerializeField] private Player.PlayerController _mpPlayerPrefab;
        [SerializeField] private GameObject[] _mpVehiclePrefabs;

        [Header("Spawn Points")]
        [SerializeField] private Transform _playerSpawnPoint;
        [SerializeField] private Transform[] _vehicleSpawnPoints;

        [Inject] private IGameManager _gameManager;
        [Inject] private DiContainer _container;

        private HashSet<ulong> _spawnedPlayers = new HashSet<ulong>();
        private bool _hasSpawnedVehicles;

        private void Start()
        {
            if (_gameManager.IsMultiplayer)
            {
                SetupMultiplayer();
            }
            else
            {
                SpawnSinglePlayer();
            }
        }

        private void SetupMultiplayer()
        {
            if (NetworkManager.Singleton == null)
            {
                Debug.LogError("[Spawner] NetworkManager not found");
                return;
            }

            if (NetworkManager.Singleton.IsServer)
            {
                if (!_hasSpawnedVehicles)
                {
                    SpawnMPVehicles();
                    _hasSpawnedVehicles = true;
                }
                
                NetworkManager.Singleton.SceneManager.OnLoadEventCompleted += OnSceneLoadCompleted;

                if (NetworkManager.Singleton.IsHost && !_spawnedPlayers.Contains(NetworkManager.Singleton.LocalClientId))
                {
                    SpawnPlayerForClient(NetworkManager.Singleton.LocalClientId);
                    _spawnedPlayers.Add(NetworkManager.Singleton.LocalClientId);
                }
            }
        }

        private void OnDestroy()
        {
            if (NetworkManager.Singleton != null && NetworkManager.Singleton.SceneManager != null)
            {
                NetworkManager.Singleton.SceneManager.OnLoadEventCompleted -= OnSceneLoadCompleted;
            }
        }

        private void OnSceneLoadCompleted(string sceneName, UnityEngine.SceneManagement.LoadSceneMode loadSceneMode, List<ulong> clientsCompleted, List<ulong> clientsTimedOut)
        {
            foreach (ulong clientId in clientsCompleted)
            {
                if (!_spawnedPlayers.Contains(clientId))
                {
                    Debug.Log($"[Spawner] Client {clientId} loaded scene, spawning player");
                    SpawnPlayerForClient(clientId);
                    _spawnedPlayers.Add(clientId);
                }
            }
        }

        private void SpawnSinglePlayer()
        {
            if (_spPlayerPrefab == null)
            {
                Debug.LogError("[Spawner] SP Player prefab not assigned");
                return;
            }

            Vector3 spawnPosition = _playerSpawnPoint != null ? _playerSpawnPoint.position : Vector3.zero;
            Quaternion spawnRotation = _playerSpawnPoint != null ? _playerSpawnPoint.rotation : Quaternion.identity;

            _container.InstantiatePrefabForComponent<Player.PlayerController>(
                _spPlayerPrefab, 
                spawnPosition, 
                spawnRotation, 
                null);

            if (_spVehiclePrefabs != null && _spVehiclePrefabs.Length > 0)
            {
                for (int i = 0; i < _spVehiclePrefabs.Length && i < _vehicleSpawnPoints.Length; i++)
                {
                    if (_spVehiclePrefabs[i] != null && _vehicleSpawnPoints[i] != null)
                    {
                        _container.InstantiatePrefab(
                            _spVehiclePrefabs[i], 
                            _vehicleSpawnPoints[i].position, 
                            _vehicleSpawnPoints[i].rotation, 
                            null);
                    }
                }
            }
        }

        private void SpawnMPVehicles()
        {
            if (_mpVehiclePrefabs == null || _mpVehiclePrefabs.Length == 0) return;

            for (int i = 0; i < _mpVehiclePrefabs.Length && i < _vehicleSpawnPoints.Length; i++)
            {
                if (_mpVehiclePrefabs[i] != null && _vehicleSpawnPoints[i] != null)
                {
                    var vehicleGO = _container.InstantiatePrefab(
                        _mpVehiclePrefabs[i], 
                        _vehicleSpawnPoints[i].position, 
                        _vehicleSpawnPoints[i].rotation, 
                        null);

                    vehicleGO.GetComponent<NetworkObject>().Spawn();
                }
            }
        }

        private void SpawnPlayerForClient(ulong clientId)
        {
            if (_mpPlayerPrefab == null)
            {
                Debug.LogError("[Spawner] MP Player prefab not assigned");
                return;
            }

            Vector3 spawnPosition = _playerSpawnPoint != null ? _playerSpawnPoint.position : Vector3.zero;
            Quaternion spawnRotation = _playerSpawnPoint != null ? _playerSpawnPoint.rotation : Quaternion.identity;

            var playerGO = _container.InstantiatePrefab(
                _mpPlayerPrefab.gameObject, 
                spawnPosition, 
                spawnRotation, 
                null);

            _container.InjectGameObject(playerGO);

            var networkObject = playerGO.GetComponent<NetworkObject>();
            networkObject.SpawnAsPlayerObject(clientId);

            Debug.Log($"[Spawner] Spawned player for client {clientId}");
        }
    }
}
