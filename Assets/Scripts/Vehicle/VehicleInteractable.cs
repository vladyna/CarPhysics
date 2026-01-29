using UnityEngine;
using Unity.Netcode;
using CarPhysics.Interfaces;
using CarPhysics.Player;

namespace CarPhysics.Vehicle
{
    [RequireComponent(typeof(VehicleController))]
    public class VehicleInteractable : MonoBehaviour, IInteractable
    {
        [Header("Interaction Settings")]
        [SerializeField] private string _interactionPrompt = "Press E to enter vehicle";

        [Header("Seat / Exit Transforms")]
        [SerializeField] private Transform _driverSeat;
        [SerializeField] private Transform _exitPoint;

        private VehicleController _vehicleController;
        private NetworkVehicleSync _networkSync;
        private NetworkObject _networkObject;
        private PlayerController _currentDriver;

        private void Awake()
        {
            _vehicleController = GetComponent<VehicleController>();
            _networkSync = GetComponent<NetworkVehicleSync>();
            _networkObject = GetComponent<NetworkObject>();
        }

        private void OnEnable()
        {
            if (_networkSync != null)
            {
                _networkSync.OnDriverEntered += HandleDriverEntered;
                _networkSync.OnDriverExited += HandleDriverExited;
            }
        }

        private void OnDisable()
        {
            if (_networkSync != null)
            {
                _networkSync.OnDriverEntered -= HandleDriverEntered;
                _networkSync.OnDriverExited -= HandleDriverExited;
            }
        }

        public void Interact(PlayerController player)
        {
            if (_currentDriver != null) return;

            if (player.IsLocalPlayerControlled)
            {
                if (_networkObject != null && _networkObject.IsSpawned)
                {
                    _networkSync.RequestEnterVehicle();
                }
                else
                {
                    EnterVehicleLocal(player);
                }
            }
        }

        public bool CanInteract()
        {
            return _currentDriver == null;
        }

        public string GetInteractionPrompt()
        {
            return _interactionPrompt;
        }

        private void HandleDriverEntered(ulong driverClientId)
        {
            if (NetworkManager.Singleton.LocalClientId == driverClientId)
            {
                var player = FindLocalPlayer();
                if (player != null)
                {
                    EnterVehicleLocal(player);
                }
            }
            else
            {
                var remote = FindPlayerByClientId(driverClientId);
                if (remote != null)
                {
                    if (remote.CharacterAnimator != null)
                    {
                        remote.CharacterAnimator.gameObject.SetActive(false);
                    }
                    PositionPlayerToSeat(remote);
                }
            }
        }

        private void HandleDriverExited(ulong oldDriverClientId)
        {
            if (NetworkManager.Singleton.LocalClientId == oldDriverClientId)
            {
                return;
            }

            var remote = FindPlayerByClientId(oldDriverClientId);
            if (remote != null)
            {
                if (remote.CharacterAnimator != null)
                {
                    remote.CharacterAnimator.gameObject.SetActive(true);
                }
                PlacePlayerAtExit(remote);
            }
        }

        private void EnterVehicleLocal(PlayerController player)
        {
            _currentDriver = player;
            player.EnterVehicle(_vehicleController);
            if (player.CharacterAnimator != null)
            {
                player.CharacterAnimator.gameObject.SetActive(false);
            }
            _vehicleController?.SetOccupied(true);
            PositionPlayerToSeat(player);
        }

        public void ExitVehicle(PlayerController player)
        {
            if (_currentDriver != player) return;

            if (player.IsLocalPlayerControlled)
            {
                if (_networkObject != null && _networkObject.IsSpawned)
                {
                    ExitVehicleLocal(player);
                    _networkSync.RequestExitVehicle();
                }
                else
                {
                    ExitVehicleLocal(player);
                }
            }
        }

        private void ExitVehicleLocal(PlayerController player)
        {
            _currentDriver = null;
            if (player.CharacterAnimator != null)
            {
                player.CharacterAnimator.gameObject.SetActive(true);
            }
            _vehicleController?.SetOccupied(false);
            PlacePlayerAtExit(player);
        }

        private void PositionPlayerToSeat(PlayerController player)
        {
            if (player == null) return;

            var cc = player.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;

            var follower = player.GetComponent<SeatFollower>();
            if (follower == null)
            {
                follower = player.gameObject.AddComponent<SeatFollower>();
            }

            Transform target = _driverSeat != null ? _driverSeat : transform;
            follower.AttachTo(target, true, true);

            player.transform.SetPositionAndRotation(target.position, target.rotation);
        }

        private void PlacePlayerAtExit(PlayerController player)
        {
            if (player == null) return;

            var follower = player.GetComponent<SeatFollower>();
            if (follower != null)
            {
                follower.Detach();
            }

            var cc = player.GetComponent<CharacterController>();

            Vector3 exitPosition;
            Quaternion exitRotation;
            if (_exitPoint != null)
            {
                exitPosition = _exitPoint.position;
                exitRotation = _exitPoint.rotation;
            }
            else
            {
                exitPosition = transform.position + transform.right * -2f;
                exitRotation = transform.rotation;
            }

            player.transform.SetParent(null, true);
            player.transform.SetPositionAndRotation(exitPosition, exitRotation);

            if (cc != null) cc.enabled = true;
        }

        private PlayerController FindLocalPlayer()
        {
            var players = FindObjectsByType<PlayerController>(FindObjectsSortMode.None);
            foreach (var player in players)
            {
                if (player.IsLocalPlayerControlled)
                {
                    return player;
                }
            }
            return null;
        }

        private PlayerController FindPlayerByClientId(ulong clientId)
        {
            var players = FindObjectsByType<PlayerController>(FindObjectsSortMode.None);
            foreach (var player in players)
            {
                var netObj = player.GetComponent<NetworkObject>();
                if (netObj != null && netObj.OwnerClientId == clientId)
                {
                    return player;
                }
            }
            return null;
        }
    }
}
