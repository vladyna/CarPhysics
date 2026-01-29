using UnityEngine;
using Unity.Cinemachine;
using CarPhysics.Input.Abstractions;
using CarPhysics.Input;

namespace CarPhysics.Managers
{
    public class CameraManager : MonoBehaviour
    {
        [Header("Virtual Cameras")]
        [SerializeField] private CinemachineCamera _characterCamera;
        [SerializeField] private CinemachineCamera _vehicleCamera;

        [Header("Settings")]
        [SerializeField] private int _activeCameraPriority = 10;
        [SerializeField] private int _inactiveCameraPriority = 0;

        private CinemachineCamera _currentCamera;
        private CinemachineMouseInput _mouseInput;
        private bool _isInitialized;

        private void Awake()
        {
            if (_characterCamera != null)
            {
                _mouseInput = _characterCamera.GetComponent<CinemachineMouseInput>();
                if (_mouseInput == null)
                {
                    _mouseInput = _characterCamera.gameObject.AddComponent<CinemachineMouseInput>();
                }
            }
        }

        public void Initialize(ICharacterInput characterInput, Transform characterTarget)
        {
            if (_isInitialized) return;
            
            SetCharacterTarget(characterTarget);
            _mouseInput?.Initialize(characterInput);
            SwitchToCharacterCamera();

            _isInitialized = true;
        }

        public void SetCharacterTarget(Transform characterTarget)
        {
            if (!_isInitialized) return;

            if (_characterCamera != null && characterTarget != null)
            {
                _characterCamera.Target.TrackingTarget = characterTarget;
                ForceUpdateCamera(_characterCamera);
            }
        }

        public void SetVehicleTarget(Transform vehicleTransform)
        {
            if (!_isInitialized) return;

            if (_vehicleCamera != null && vehicleTransform != null)
            {
                _characterCamera.Target.TrackingTarget = null;
                _vehicleCamera.Target.TrackingTarget = vehicleTransform;
                ForceUpdateCamera(_vehicleCamera);
            }
        }

        public void SwitchToCharacterCamera()
        {
            if (_currentCamera == _characterCamera || !_isInitialized) return;

            if (_characterCamera != null)
            {
                _characterCamera.Priority = _activeCameraPriority;
                ForceUpdateCamera(_characterCamera);
            }

            if (_vehicleCamera != null)
            {
                _vehicleCamera.Priority = _inactiveCameraPriority;
            }

            _currentCamera = _characterCamera;
        }

        public void SwitchToVehicleCamera()
        {
            if (_currentCamera == _vehicleCamera || !_isInitialized) return;

            if (_vehicleCamera != null)
            {
                _vehicleCamera.Priority = _activeCameraPriority;
                ForceUpdateCamera(_vehicleCamera);
            }

            if (_characterCamera != null)
            {
                _characterCamera.Priority = _inactiveCameraPriority;
            }

            _currentCamera = _vehicleCamera;
        }

        private void ForceUpdateCamera(CinemachineCamera camera)
        {
            if (camera == null) return;

            camera.enabled = false;
            camera.enabled = true;
            //camera.InternalUpdateCameraState(Vector3.up, Time.deltaTime);
        }

        public Transform GetActiveCamera()
        {
            return _currentCamera != null ? _currentCamera.transform : null;
        }
    }
}