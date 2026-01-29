using UnityEngine;

namespace CarPhysics.Vehicle
{
    public class TireMarkController : MonoBehaviour
    {
        [Header("Tire Mark Settings")]
        [SerializeField] private TrailRenderer _trailRenderer;
        [SerializeField] private float _skidThreshold = 2f;
        [SerializeField] private bool _onlyWhenBraking = false; 

        private bool _isEmitting;

        private void Awake()
        {
            if (_trailRenderer == null)
            {
                _trailRenderer = GetComponent<TrailRenderer>();
            }

            if (_trailRenderer != null)
            {
                _trailRenderer.emitting = false;
            }
        }

        public void UpdateMark(float sidewaysSpeed, bool isBraking)
        {
            if (_trailRenderer == null) return;

            bool shouldEmit = false;

            if (_onlyWhenBraking)
            {
                shouldEmit = isBraking && Mathf.Abs(sidewaysSpeed) > _skidThreshold;
            }
            else
            {
                shouldEmit = Mathf.Abs(sidewaysSpeed) > _skidThreshold;
            }

            _trailRenderer.emitting = shouldEmit;
            _isEmitting = shouldEmit;
        }

        public void StopEmitting()
        {
            if (_trailRenderer != null)
            {
                _trailRenderer.emitting = false;
            }
        }
    }
}