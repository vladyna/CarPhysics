using CarPhysics.Interfaces;
using CarPhysics.Input.Abstractions;
using CarPhysics.Input;
using UnityEngine;

namespace CarPhysics.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class CharacterMotor : MonoBehaviour, IControllable
    {
        [Header("Movement Settings")]
        [SerializeField] private float _walkSpeed = 3f;
        [SerializeField] private float _runSpeed = 6f;
        [SerializeField] private float _rotationSpeed = 10f;
        [SerializeField] private float _gravity = -9.81f;

        private CharacterController _controller;
        private ICharacterInput _input;
        private CharacterAnimator _animator;
        private Transform _cameraTransform;

        private Vector3 _velocity;
        private bool _isControlEnabled;
        private bool _isLocalControl;

        public void Initialize(ICharacterInput input, CharacterAnimator animator, Transform cameraTransform, bool isLocalControl)
        {
            _input = input;
            _animator = animator;
            _cameraTransform = cameraTransform;
            _controller = GetComponent<CharacterController>();
            _isLocalControl = isLocalControl;
        }

        public void EnableControl()
        {
            _isControlEnabled = true;
        }

        public void DisableControl()
        {
            _isControlEnabled = false;
            _velocity = Vector3.zero;
        }

        public void Tick()
        {
            if (!_isControlEnabled || _input == null) return;

            HandleMovement();
            HandleGravity();
        }

        private void HandleMovement()
        {
            Vector2 moveInput = _input.MoveInput;
            bool isSprinting = _input.SprintInput;

            if (moveInput.sqrMagnitude < 0.01f)
            {
                _animator.SetMovementState(0f, false);
                return;
            }

            Vector3 moveDirection;

            if (_isLocalControl)
            {
                Vector3 forward = _cameraTransform != null ? _cameraTransform.forward : transform.forward;
                Vector3 right = _cameraTransform != null ? _cameraTransform.right : transform.right;
                forward.y = 0f;
                right.y = 0f;
                forward.Normalize();
                right.Normalize();

                moveDirection = (forward * moveInput.y + right * moveInput.x).normalized;
                
                if (_input is LocalCharacterInput localInput && moveDirection.sqrMagnitude > 0.01f)
                {
                    localInput.SetLookDirection(moveDirection);
                }
            }
            else
            {
                Vector3 forward = _input.LookDirection;
                if (forward.sqrMagnitude < 0.001f)
                {
                    forward = transform.forward;
                }
                Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;

                moveDirection = (forward * moveInput.y + right * moveInput.x).normalized;
            }

            float targetSpeed = isSprinting ? _runSpeed : _walkSpeed;
            Vector3 movement = moveDirection * targetSpeed;

            _controller.Move(movement * Time.deltaTime);

            if (moveDirection.sqrMagnitude > 0.01f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
            }

            float normalizedSpeed = targetSpeed / _runSpeed;
            _animator.SetMovementState(normalizedSpeed, isSprinting);
        }

        private void HandleGravity()
        {
            if (_controller.isGrounded)
            {
                _velocity.y = -2f;
            }
            else
            {
                _velocity.y += _gravity * Time.deltaTime;
            }

            _controller.Move(_velocity * Time.deltaTime);
        }
    }
}
