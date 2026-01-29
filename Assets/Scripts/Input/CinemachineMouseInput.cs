using UnityEngine;
using CarPhysics.Input.Abstractions;
using Unity.Cinemachine;

namespace CarPhysics.Input
{
    /// <summary>
    /// Provides mouse input to Cinemachine Camera with Orbital Follow.
    /// Uses our ICharacterInput for consistency.
    /// </summary>
    public class CinemachineMouseInput : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float _mouseSensitivityX = 200f;
        [SerializeField] private float _mouseSensitivityY = 2f;
        [SerializeField] private bool _invertY = false;

        private CinemachineCamera _cinemachineCamera;
        private CinemachineOrbitalFollow _orbitalFollow;
        private ICharacterInput _input;

        private void Awake()
        {
            _cinemachineCamera = GetComponent<CinemachineCamera>();
            if (_cinemachineCamera != null)
            {
                _orbitalFollow = _cinemachineCamera.GetComponent<CinemachineOrbitalFollow>();
            }
        }

        public void Initialize(ICharacterInput input)
        {
            _input = input;
        }

        private void Update()
        {
            if (_orbitalFollow == null || _input == null) return;

            Vector2 lookInput = _input.LookInput;

            // Get current rotation
            var currentRotation = _orbitalFollow.HorizontalAxis.Value;
            var currentVertical = _orbitalFollow.VerticalAxis.Value;

            // Apply mouse input
            _orbitalFollow.HorizontalAxis.Value = currentRotation + lookInput.x * _mouseSensitivityX * Time.deltaTime;
            float yInput = _invertY ? lookInput.y : -lookInput.y;
            _orbitalFollow.VerticalAxis.Value = currentVertical + yInput * _mouseSensitivityY * Time.deltaTime;
        }
    }
}