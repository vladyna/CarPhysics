using Unity.Netcode;
using UnityEngine;
using CarPhysics.Input;
using CarPhysics.Input.Abstractions;

namespace CarPhysics.Player
{
    public class InputSender : NetworkBehaviour
    {
        private ICharacterInput _characterInput;
        private IVehicleInput _vehicleInput;
        private NetworkCharacterInput _networkCharacterInput;
        private NetworkVehicleInput _networkVehicleInput;

        private bool _isCharacterMode = true;
        private Transform _characterTransform;

        public void Initialize(ICharacterInput charInput, IVehicleInput vehInput)
        {
            _characterInput = charInput;
            _vehicleInput = vehInput;

            // Extract network inputs if not owner
            if (!IsOwner)
            {
                _networkCharacterInput = charInput as NetworkCharacterInput;
                _networkVehicleInput = vehInput as NetworkVehicleInput;
            }
        }

        public void SetCharacterTransform(Transform characterTransform)
        {
            _characterTransform = characterTransform;
        }

        public void SetCharacterMode(bool isCharacterMode)
        {
            _isCharacterMode = isCharacterMode;
        }

        public void SendInput()
        {
            if (!IsOwner || !IsSpawned) return;
            if (_characterInput == null || _vehicleInput == null) return;

            if (_isCharacterMode)
            {
                // Send character forward direction for proper movement replication
                Vector3 lookDirection = _characterTransform != null ? _characterTransform.forward : Vector3.forward;

                SendCharacterInputServerRpc(
                    _characterInput.MoveInput,
                    _characterInput.LookInput,
                    _characterInput.SprintInput,
                    _characterInput.InteractInputDown,
                    lookDirection
                );
            }
            else
            {
                SendVehicleInputServerRpc(
                    _vehicleInput.ThrottleInput,
                    _vehicleInput.SteeringInput,
                    _vehicleInput.BrakeInput,
                    _vehicleInput.ExitInputDown
                );
            }
        }

        [ServerRpc]
        private void SendCharacterInputServerRpc(Vector2 move, Vector2 look, bool sprint, bool interact, Vector3 lookDirection)
        {
            BroadcastCharacterInputClientRpc(move, look, sprint, interact, lookDirection);
        }

        [ClientRpc]
        private void BroadcastCharacterInputClientRpc(Vector2 move, Vector2 look, bool sprint, bool interact, Vector3 lookDirection)
        {
            if (IsOwner) return;
            _networkCharacterInput?.UpdateFromNetwork(move, look, sprint, interact, lookDirection);
        }

        [ServerRpc]
        private void SendVehicleInputServerRpc(float throttle, float steering, bool brake, bool exit)
        {
            BroadcastVehicleInputClientRpc(throttle, steering, brake, exit);
        }

        [ClientRpc]
        private void BroadcastVehicleInputClientRpc(float throttle, float steering, bool brake, bool exit)
        {
            if (IsOwner) return;
            _networkVehicleInput?.UpdateFromNetwork(throttle, steering, brake, exit);
        }
    }
}
