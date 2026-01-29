using CarPhysics.Input.Abstractions;
using UnityEngine;

namespace CarPhysics.Input
{
    public class NetworkCharacterInput : ICharacterInput
    {
        public Vector2 MoveInput { get; private set; }
        public Vector2 LookInput { get; private set; }
        public bool SprintInput { get; private set; }
        public bool InteractInputDown { get; private set; }
        public Vector3 LookDirection { get; private set; } = Vector3.forward;

        public void UpdateFromNetwork(Vector2 move, Vector2 look, bool sprint, bool interact, Vector3 lookDirection)
        {
            MoveInput = move;
            LookInput = look;
            SprintInput = sprint;
            InteractInputDown = interact;
            LookDirection = lookDirection.normalized;
        }

        public void ResetOneFrameInputs()
        {
            InteractInputDown = false;
        }
    }
}
