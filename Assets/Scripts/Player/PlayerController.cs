using CarPhysics.Input.Abstractions;
using CarPhysics.Managers;
using CarPhysics.Managers.Abstractions;
using CarPhysics.Vehicle;
using UnityEngine;
using Zenject;

namespace CarPhysics.Player
{
    public class PlayerController : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private CharacterMotor _characterMotor;
        [SerializeField] private CharacterAnimator _characterAnimator;
        [SerializeField] private Transform _cameraTarget;
        [SerializeField] private InteractionManager _interactionManager;

        [Inject] private IGameManager _gameManager;
        [Inject] private Input.InputFactory _inputFactory;
        [Inject] private CameraManager _cameraManager;

        private PlayerControlStateMachine _stateMachine;
        private IReadableCharacterInput _readableCharacterInput;
        private IReadableVehicleInput _readableVehicleInput;
        private ICharacterInput _characterInput;
        private IVehicleInput _vehicleInput;

        private bool _isInitialized;
        private bool _isLocalPlayer;
        private VehicleController _currentVehicle;

        public CharacterAnimator CharacterAnimator => _characterAnimator;

        public void Initialize(bool isLocalPlayer, InputSender inputSender = null)
        {
            if (_isInitialized)
            {
                Debug.LogWarning("[PlayerController] Already initialized");
                return;
            }

            _isLocalPlayer = isLocalPlayer;

            _characterInput = _inputFactory.CreateCharacterInput(_isLocalPlayer);
            _vehicleInput = _inputFactory.CreateVehicleInput(_isLocalPlayer);

            _readableCharacterInput = _characterInput as IReadableCharacterInput;
            _readableVehicleInput = _vehicleInput as IReadableVehicleInput;
            Transform target = _cameraTarget != null ? _cameraTarget : transform;
            if (_cameraManager != null && _isLocalPlayer)
            {
  
                _cameraManager.Initialize(_characterInput, target);
            }

            Transform cameraTransform = _cameraManager != null 
                ? _cameraManager.GetActiveCamera() 
                : null;

            if (_isLocalPlayer && cameraTransform == null)
            {
                cameraTransform = Camera.main?.transform;
            }

            _characterMotor.Initialize(_characterInput, _characterAnimator, cameraTransform, _isLocalPlayer);

            _stateMachine = new PlayerControlStateMachine(
                _characterMotor,
                target,
                inputSender, 
                _cameraManager,
                _vehicleInput,
                _isLocalPlayer);

            _interactionManager?.Initialize(this);

            if (inputSender != null)
            {
                inputSender.SetCharacterTransform(transform);
            }

            _isInitialized = true;
        }

        private void Start()
        {
            if (_gameManager != null && !_gameManager.IsMultiplayer && !_isInitialized)
            {
                Initialize(true);
            }
        }

        private void Update()
        {
            if (!_isInitialized) return;

            if (_isLocalPlayer)
            {
                ReadActiveInput();
                HandleInteractionInput();
                _stateMachine?.Tick();
            }
        }

        private void ReadActiveInput()
        {
            if (_currentVehicle != null)
            {
                _readableVehicleInput?.ReadInput();
            }
            else
            {
                _readableCharacterInput?.ReadInput();
                _interactionManager?.Tick();
            }
        }

        private void HandleInteractionInput()
        {
            if (_currentVehicle != null)
            {
                if (_vehicleInput.ExitInputDown)
                {
                    ExitVehicle();
                }
            }
            else
            {
                if (_characterInput.InteractInputDown)
                {
                    _interactionManager?.TryInteract();
                }
            }
        }

        private void LateUpdate()
        {
            if (!_isInitialized) return;

            _characterInput?.ResetOneFrameInputs();
            _vehicleInput?.ResetOneFrameInputs();
        }

        public void EnterVehicle(VehicleController vehicle)
        {
            _currentVehicle = vehicle;
            _stateMachine.SwitchToVehicle(vehicle, _isLocalPlayer);
        }

        public void ExitVehicle()
        {
            if (_currentVehicle == null) return;

            var vehicleInteractable = _currentVehicle.GetComponent<VehicleInteractable>();
            vehicleInteractable?.ExitVehicle(this);

            _currentVehicle = null;
            _stateMachine.SwitchToCharacter(_isLocalPlayer);
        }

        public ICharacterInput GetCharacterInput() => _characterInput;
        public IVehicleInput GetVehicleInput() => _vehicleInput;
        public bool IsLocalPlayerControlled => _isLocalPlayer;
    }
}
