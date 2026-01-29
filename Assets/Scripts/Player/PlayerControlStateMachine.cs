using CarPhysics.Interfaces;
using CarPhysics.Managers;
using CarPhysics.Vehicle;
using CarPhysics.Input.Abstractions;
using UnityEngine;

namespace CarPhysics.Player
{
    public class PlayerControlStateMachine
    {
        private IControllable _currentControllable;
        private readonly CharacterMotor _characterMotor;
        private readonly Transform _playerCameraTarget;
        private readonly InputSender _inputSender;
        private readonly CameraManager _cameraManager;
        private readonly IVehicleInput _vehicleInput;

        private VehicleController _currentVehicle;

        public bool IsInVehicle => _currentVehicle != null;

        public PlayerControlStateMachine(
            CharacterMotor characterMotor, 
            Transform playerCameraTarget,
            InputSender inputSender,
            CameraManager cameraManager,
            IVehicleInput vehicleInput,
            bool isLocalPlayer)
        {
            _characterMotor = characterMotor;
            _playerCameraTarget = playerCameraTarget;
            _inputSender = inputSender;
            _cameraManager = cameraManager;
            _vehicleInput = vehicleInput;
            SwitchToCharacter(isLocalPlayer);
        }

        public void SwitchToCharacter(bool isLocalPlayer)
        {
            _currentControllable?.DisableControl();
            _currentControllable = _characterMotor;
            _currentControllable.EnableControl();
            _inputSender?.SetCharacterMode(true);
            _currentVehicle = null;
            if (_cameraManager != null && isLocalPlayer)
            {
                _cameraManager.SetCharacterTarget(_playerCameraTarget);
                _cameraManager.SwitchToCharacterCamera();
            }
        }

        public void SwitchToVehicle(VehicleController vehicle, bool isLocalPlayer)
        {
            _currentControllable?.DisableControl();
            _currentVehicle = vehicle;
            _currentControllable = vehicle;

            vehicle.Initialize(_vehicleInput);
            _currentControllable.EnableControl();
            _inputSender?.SetCharacterMode(false);

            if (_cameraManager != null && isLocalPlayer)
            {
                _cameraManager.SetVehicleTarget(vehicle.transform);
                _cameraManager.SwitchToVehicleCamera();
            }
        }

        public void Tick()
        {
            _inputSender?.SendInput();
            _currentControllable?.Tick();
        }
    }
}
