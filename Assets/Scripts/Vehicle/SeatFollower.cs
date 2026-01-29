using UnityEngine;

namespace CarPhysics.Vehicle
{
    public class SeatFollower : MonoBehaviour
    {
        [SerializeField] private float _positionLerpSpeed = 20f;
        [SerializeField] private float _rotationLerpSpeed = 20f;

        private Transform _target;
        private bool _followPosition = true;
        private bool _followRotation = true;

        public void AttachTo(Transform target, bool followPosition = true, bool followRotation = true)
        {
            _target = target;
            _followPosition = followPosition;
            _followRotation = followRotation;
            enabled = true;
            if (_target != null)
            {
                transform.SetPositionAndRotation(_target.position, _target.rotation);
            }
        }

        public void Detach()
        {
            _target = null;
            enabled = false;
        }

        private void LateUpdate()
        {
            if (_target == null) return;

            if (_followPosition)
            {
                transform.position = Vector3.Lerp(transform.position, _target.position, 1f - Mathf.Exp(-_positionLerpSpeed * Time.deltaTime));
            }

            if (_followRotation)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, _target.rotation, 1f - Mathf.Exp(-_rotationLerpSpeed * Time.deltaTime));
            }
        }
    }
}