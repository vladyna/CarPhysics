using Unity.Netcode;
using UnityEngine;

namespace CarPhysics.Player
{
    [RequireComponent(typeof(Animator))]
    public class CharacterAnimator : NetworkBehaviour       
    {
        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int IsRunningHash = Animator.StringToHash("IsRunning");

        private Animator _animator;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
        }

        public void SetMovementState(float speed, bool isRunning)
        {
            _animator.SetFloat(SpeedHash, speed);
            _animator.SetBool(IsRunningHash, isRunning);

            if (IsSpawned && IsOwner)
            {
                UpdateAnimationServerRpc(speed, isRunning);
            }
        }

        [ServerRpc]
        private void UpdateAnimationServerRpc(float speed, bool isRunning)
        {
            UpdateAnimationClientRpc(speed, isRunning);
        }

        [ClientRpc]
        private void UpdateAnimationClientRpc(float speed, bool isRunning)
        {
            if (IsOwner) return;

            _animator.SetFloat(SpeedHash, speed);
            _animator.SetBool(IsRunningHash, isRunning);
        }
    }
}
