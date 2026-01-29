using UnityEngine;

namespace CarPhysics.Vehicle
{
    public class WheelSuspension : MonoBehaviour
    {
        [Header("Suspension")]
        [SerializeField] private float _restDistance = 0.5f;
        [SerializeField] private float _springStrength = 50000f;
        [SerializeField] private float _damperStrength = 3000f;

        [Header("Wheel")]
        [SerializeField] private float _wheelRadius = 0.3f;
        [SerializeField] private Transform _wheelVisual;
        [SerializeField] private bool _canSteer = false;

        [Header("Grip")]
        [SerializeField] private float _gripStrength = 30f;

        [Header("Tire Marks")]
        [SerializeField] private TireMarkController _tireMarkController;

        [Header("Debug")]
        [SerializeField] private bool _showDebug = true;

        private Rigidbody _rb;
        private float _lastLength;
        private float _currentLength;
        private bool _isGrounded;
        private float _steerAngle;
        private float _driveForce;
        private bool _isBraking;
        private int _groundLayerMask;
        
        private float _wheelRotationAngle;
        private Vector3 _wheelVelocity;

        private NetworkVehicleSync _networkSync;
        private bool _useRemotePhysics;

        private void Awake()
        {
            _rb = GetComponentInParent<Rigidbody>();
            _networkSync = GetComponentInParent<NetworkVehicleSync>();
            _currentLength = _restDistance;

            int carLayer = LayerMask.NameToLayer("Car");
            _groundLayerMask = ~(1 << carLayer);

            _useRemotePhysics = _networkSync != null && _networkSync.IsSpawned && !_networkSync.IsOwner;
        }

        public void SetSteerAngle(float angle)
        {
            _steerAngle = angle;
        }

        public void SetDriveForce(float force)
        {
            _driveForce = force;
        }

        public void SetBraking(bool braking)
        {
            _isBraking = braking;
        }

        private void FixedUpdate()
        {
            _lastLength = _currentLength;

            if (Physics.Raycast(transform.position, -transform.up, out RaycastHit hit, 
                _restDistance + _wheelRadius, _groundLayerMask, QueryTriggerInteraction.Ignore))
            {
                _isGrounded = true;
                _currentLength = hit.distance - _wheelRadius;

                if (_networkSync != null && _networkSync.IsSpawned && !_networkSync.IsOwner)
                {
                    Vector3 lin = _networkSync.NetworkLinearVelocity;
                    Vector3 ang = _networkSync.NetworkAngularVelocity;
                    _wheelVelocity = lin + Vector3.Cross(ang, hit.point - _rb.worldCenterOfMass);
                    _isBraking = _networkSync.NetworkIsBraking;
                    if (_canSteer)
                    {
                        _steerAngle = _networkSync.NetworkSteerAngle;
                    }
                }
                else
                {

                    ApplySuspension(hit);
                    ApplyGrip(hit);
                    ApplyDrive(hit);
                    _wheelVelocity = _rb.GetPointVelocity(hit.point);

                }

                UpdateWheelRotation();
                UpdateTireMarks();
                UpdateVisual();

            }
            else
            {
                _isGrounded = false;
                _currentLength = _restDistance;
                
                _tireMarkController?.StopEmitting();
                UpdateVisual();
            }

            _driveForce = 0f;
        }

        private void ApplySuspension(RaycastHit hit)
        {
            float compression = _restDistance - _currentLength;
            float springForce = compression * _springStrength;

            float velocity = (_currentLength - _lastLength) / Time.fixedDeltaTime;
            float damperForce = velocity * _damperStrength;

            float totalForce = springForce - damperForce;
            _rb.AddForceAtPosition(transform.up * totalForce, hit.point);
        }

        private void ApplyGrip(RaycastHit hit)
        {
            Vector3 wheelForward = Quaternion.AngleAxis(_steerAngle, transform.up) * transform.forward;
            Vector3 wheelRight = Vector3.Cross(transform.up, wheelForward);

            float sidewaysSpeed = Vector3.Dot(_wheelVelocity, wheelRight);
            Vector3 gripForce = -wheelRight * sidewaysSpeed * _gripStrength;
            _rb.AddForceAtPosition(gripForce, hit.point);

            if (_showDebug)
            {
                Debug.DrawRay(hit.point, gripForce * 0.01f, Color.red);
            }
        }

        private void ApplyDrive(RaycastHit hit)
        {
            if (Mathf.Abs(_driveForce) < 0.1f) return;

            Vector3 wheelForward = Quaternion.AngleAxis(_steerAngle, transform.up) * transform.forward;
            Vector3 force = wheelForward * _driveForce;
            _rb.AddForceAtPosition(force, hit.point);

            if (_showDebug)
            {
                Debug.DrawRay(hit.point, force * 0.001f, Color.blue);
            }
        }

        private void UpdateWheelRotation()
        {
            if (!_isGrounded) return;

            Vector3 wheelForward = Quaternion.AngleAxis(_steerAngle, transform.up) * transform.forward;
            float forwardSpeed = Vector3.Dot(_wheelVelocity, wheelForward);
            float rotationSpeed = (forwardSpeed / _wheelRadius) * Mathf.Rad2Deg;
            _wheelRotationAngle += rotationSpeed * Time.fixedDeltaTime;
        }

        private void UpdateTireMarks()
        {
            if (_tireMarkController == null) return;

            Vector3 wheelForward = Quaternion.AngleAxis(_steerAngle, transform.up) * transform.forward;
            Vector3 wheelRight = Vector3.Cross(transform.up, wheelForward);
            float sidewaysSpeed = Mathf.Abs(Vector3.Dot(_wheelVelocity, wheelRight));

            _tireMarkController.UpdateMark(sidewaysSpeed, _isBraking);
        }

        private void UpdateVisual()
        {
            if (_wheelVisual == null) return;

            _wheelVisual.position = transform.position - transform.up * _currentLength;

            Quaternion rotation = transform.rotation;

            if (_canSteer)
            {
                rotation *= Quaternion.Euler(0f, _steerAngle, 0f);
            }

            rotation *= Quaternion.Euler(_wheelRotationAngle, 0f, 0f);

            _wheelVisual.rotation = rotation;
        }

        private void OnDrawGizmos()
        {
            if (!_showDebug) return;

            Gizmos.color = _isGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(transform.position - transform.up * _currentLength, _wheelRadius);
            Gizmos.DrawRay(transform.position, -transform.up * (_restDistance + _wheelRadius));
        }
    }
}
