using UnityEngine;
using CarPhysics.Interfaces;
using CarPhysics.Input.Abstractions;

namespace CarPhysics.Vehicle
{
    [RequireComponent(typeof(Rigidbody))]
    public class VehicleController : MonoBehaviour, IControllable
    {
        [Header("Components")]
        [SerializeField] private VehiclePhysics _physics;
        [SerializeField] private VehicleVisuals _visuals;

        [Header("Physics")]
        [SerializeField] private Transform _centerOfMass;

        [Header("Damping")]
        [SerializeField] private float _idleLinearDamping = 15f;

        private IVehicleInput _input;
        private Rigidbody _rb;
        private bool _isControlEnabled;
        private float _originalLinearDamping;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();

            if (_centerOfMass != null)
            {
                _rb.centerOfMass = _centerOfMass.localPosition;
            }
            else
            {
                _rb.centerOfMass = new Vector3(0f, -0.5f, 0f);
            }

            _rb.mass = 1000f;
            _rb.linearDamping = 0.3f;
            _rb.angularDamping = 1.0f;
            _originalLinearDamping = _rb.linearDamping;
            SetOccupied(false);
        }

        public void Initialize(IVehicleInput input)
        {
            _input = input;
        }

        public void EnableControl()
        {
            _isControlEnabled = true;
        }

        public void DisableControl()
        {
            _isControlEnabled = false;
        }

        public void Tick()
        {
            if (!_isControlEnabled || _input == null) return;

            _physics.ApplySteering(_input.SteeringInput);
            _physics.ApplyThrottle(_input.ThrottleInput);
            _physics.ApplyBrake(_input.BrakeInput);
        }

        private void Update()
        {
            if (!_isControlEnabled || _input == null) return;

            _visuals?.UpdateTilt(_input.SteeringInput, _physics.CurrentSpeed);
        }

        private void OnDrawGizmos()
        {
            if (_centerOfMass != null)
            {
                Gizmos.color = Color.magenta;
                Gizmos.DrawWireSphere(_centerOfMass.position, 0.15f);
            }
        }

        public void SetOccupied(bool occupied)
        {
            if (_rb == null) return;

            _rb.linearDamping = occupied ? _originalLinearDamping : _idleLinearDamping;
        }
    }
}
