using UnityEngine;

namespace CarPhysics.Vehicle
{
    public class VehicleVisuals : MonoBehaviour
    {
        [Header("Body Tilt")]
        [SerializeField] private Transform _bodyMesh;
        [SerializeField] private float _tiltAmount = 15f;
        [SerializeField] private float _tiltSpeed = 5f;

        private Quaternion _originalRotation;
        private float _currentTilt;

        private void Awake()
        {
            if (_bodyMesh != null)
            {
                _originalRotation = _bodyMesh.localRotation;
            }
        }

        public void UpdateTilt(float steerInput, float speed)
        {
            if (_bodyMesh == null) return;

            float speedFactor = Mathf.Clamp01(Mathf.Abs(speed) / 15f);
            float targetTilt = -steerInput * _tiltAmount * speedFactor;

            _currentTilt = Mathf.Lerp(_currentTilt, targetTilt, _tiltSpeed * Time.deltaTime);

            Quaternion tiltRotation = Quaternion.Euler(0f, 0f, _currentTilt);
            _bodyMesh.localRotation = _originalRotation * tiltRotation;
        }
    }
}