using Unity.Netcode;
using UnityEngine;
using System;

namespace CarPhysics.Vehicle
{
    [RequireComponent(typeof(Rigidbody))]
    public class NetworkVehicleSync : NetworkBehaviour
    {
        private Rigidbody _rb;
        private VehicleController _vehicleController;
        private VehiclePhysics _vehiclePhysics;
        private NetworkObject _networkObject;
        
        private NetworkVariable<ulong> _currentDriverClientId = new NetworkVariable<ulong>(
            ulong.MaxValue, 
            NetworkVariableReadPermission.Everyone, 
            NetworkVariableWritePermission.Server);

        private NetworkVariable<Vector3> _networkLinearVelocity = new NetworkVariable<Vector3>(
            Vector3.zero,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Owner);

        private NetworkVariable<Vector3> _networkAngularVelocity = new NetworkVariable<Vector3>(
            Vector3.zero,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Owner);

        private NetworkVariable<float> _networkSteerAngle = new NetworkVariable<float>(
            0f,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Owner);

        private NetworkVariable<bool> _networkIsBraking = new NetworkVariable<bool>(
            false,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Owner);

        public event Action<ulong> OnDriverEntered;
        public event Action<ulong> OnDriverExited;

        public bool HasDriver => _currentDriverClientId.Value != ulong.MaxValue;
        public ulong CurrentDriverId => _currentDriverClientId.Value;

        public Vector3 NetworkLinearVelocity => _networkLinearVelocity.Value;
        public Vector3 NetworkAngularVelocity => _networkAngularVelocity.Value;
        public float NetworkSteerAngle => _networkSteerAngle.Value;
        public bool NetworkIsBraking => _networkIsBraking.Value;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _vehicleController = GetComponent<VehicleController>();
            _vehiclePhysics = GetComponent<VehiclePhysics>();
            _networkObject = GetComponent<NetworkObject>();
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();

            _currentDriverClientId.OnValueChanged += OnDriverChanged;
            
            UpdatePhysicsAuthority();
            if (_vehicleController != null)
            {
                _vehicleController.SetOccupied(HasDriver);
            }
        }

        public override void OnNetworkDespawn()
        {
            _currentDriverClientId.OnValueChanged -= OnDriverChanged;
            base.OnNetworkDespawn();
        }

        private void OnDriverChanged(ulong oldDriver, ulong newDriver)
        {
            UpdatePhysicsAuthority();

            if (_vehicleController != null)
            {
                _vehicleController.SetOccupied(newDriver != ulong.MaxValue);
            }

            if (newDriver != ulong.MaxValue)
            {
                OnDriverEntered?.Invoke(newDriver);
            }
            else
            {
                OnDriverExited?.Invoke(oldDriver);
            }
        }

        private void UpdatePhysicsAuthority()
        {
            bool hasDriver = _currentDriverClientId.Value != ulong.MaxValue;
            bool localIsDriver = hasDriver && _currentDriverClientId.Value == NetworkManager.Singleton.LocalClientId;

            if (hasDriver)
            {
                if (localIsDriver)
                {
                    _rb.isKinematic = false;
                }
                else
                {
                    _rb.isKinematic = true;
                }
            }
            else
            {
                _rb.isKinematic = !IsServer;
            }
        }

        private void FixedUpdate()
        {
            if (!IsSpawned) return;

            if (IsOwner)
            {
                _networkLinearVelocity.Value = _rb.linearVelocity;
                _networkAngularVelocity.Value = _rb.angularVelocity;
                _networkSteerAngle.Value = _vehiclePhysics != null ? _vehiclePhysics.CurrentSteerAngle : 0f;
                _networkIsBraking.Value = _vehiclePhysics != null && _vehiclePhysics.IsBraking;
            }
        }

        public void RequestEnterVehicle()
        {
            if (_networkObject != null && _networkObject.IsSpawned)
            {
                RequestEnterVehicleServerRpc(default);
            }
        }

        public void RequestExitVehicle()
        {
            if (_networkObject != null && _networkObject.IsSpawned)
            {
                RequestExitVehicleServerRpc(default);
            }
        }

        public void SetDriver(ulong clientId)
        {
            if (IsServer)
            {
                _currentDriverClientId.Value = clientId;
            }
            else
            {
                SetDriverServerRpc(clientId, default);
            }
        }

        public void RemoveDriver()
        {
            if (IsServer)
            {
                _currentDriverClientId.Value = ulong.MaxValue;
            }
            else
            {
                RemoveDriverServerRpc(default);
            }
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
        private void RequestEnterVehicleServerRpc(RpcParams rpcParams = default)
        {
            ulong senderClientId = rpcParams.Receive.SenderClientId;

            if (_currentDriverClientId.Value != ulong.MaxValue) return;

            if (_networkObject != null && _networkObject.IsSpawned)
            {
                _networkObject.ChangeOwnership(senderClientId);
            }

            _currentDriverClientId.Value = senderClientId;
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
        private void RequestExitVehicleServerRpc(RpcParams rpcParams = default)
        {
            _currentDriverClientId.Value = ulong.MaxValue;
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
        private void SetDriverServerRpc(ulong clientId, RpcParams rpcParams = default)
        {
            _currentDriverClientId.Value = clientId;
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
        private void RemoveDriverServerRpc(RpcParams rpcParams = default)
        {
            _currentDriverClientId.Value = ulong.MaxValue;
        }
    }
}
