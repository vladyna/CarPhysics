using UnityEngine;

namespace CarPhysics.Vehicle
{
    public class VehiclePhysics : MonoBehaviour
    {
        [Header("Wheels")]
        [SerializeField] private WheelSuspension[] _wheels;

        [Header("Driving")]
        [SerializeField] private float _acceleration = 5000f;
        [SerializeField] private float _maxSpeed = 25f;
        [SerializeField] private float _brakeForce = 8000f;

        [Header("Steering")]
        [SerializeField] private float _maxSteerAngle = 45f;
        [SerializeField] private float _steerSpeed = 15f;

        private Rigidbody _rb;
        private float _currentSteerAngle;
        private bool _isBraking;

        public float CurrentSpeed { get; private set; }
        public float CurrentSteerAngle => _currentSteerAngle;
        public bool IsBraking => _isBraking;

        private void Awake()
        {
            _rb = GetComponentInParent<Rigidbody>();
        }

        public void ApplyThrottle(float throttle)
        {
            CurrentSpeed = Vector3.Dot(_rb.linearVelocity, transform.forward);

            float driveForcePerWheel = 0f;

            if (Mathf.Abs(throttle) > 0.1f && Mathf.Abs(CurrentSpeed) < _maxSpeed)
            {
                driveForcePerWheel = throttle * _acceleration / _wheels.Length;
            }

            foreach (var wheel in _wheels)
            {
                wheel.SetDriveForce(driveForcePerWheel);
            }

            if (Mathf.Abs(throttle) < 0.1f)
            {
                _rb.linearVelocity *= 0.98f;
            }
        }

        public void ApplyBrake(bool braking)
        {
            _isBraking = braking;

            foreach (var wheel in _wheels)
            {
                wheel.SetBraking(braking);
            }

            if (braking)
            {
                Vector3 brakeForce = -_rb.linearVelocity.normalized * _brakeForce;
                _rb.AddForce(brakeForce);
            }
        }

        public void ApplySteering(float steerInput)
        {
            float targetAngle = steerInput * _maxSteerAngle;
            _currentSteerAngle = Mathf.Lerp(_currentSteerAngle, targetAngle, _steerSpeed * Time.fixedDeltaTime);

            if (_wheels.Length >= 2)
            {
                _wheels[0].SetSteerAngle(_currentSteerAngle);
                _wheels[1].SetSteerAngle(_currentSteerAngle);
            }
        }
    }
}