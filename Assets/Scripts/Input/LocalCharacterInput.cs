using CarPhysics.Input.Abstractions;
using UnityEngine;

namespace CarPhysics.Input
{
    public class LocalCharacterInput : IReadableCharacterInput
    {
        public Vector2 MoveInput { get; private set; }
        public Vector2 LookInput { get; private set; }
        public bool SprintInput { get; private set; }
        public bool InteractInputDown { get; private set; }

        public Vector3 LookDirection { get; private set; } = Vector3.forward;

        public void ReadInput()
        {
            float horizontal = UnityEngine.Input.GetAxisRaw("Horizontal");
            float vertical = UnityEngine.Input.GetAxisRaw("Vertical");
            MoveInput = new Vector2(horizontal, vertical);

            float mouseX = UnityEngine.Input.GetAxis("Mouse X");
            float mouseY = UnityEngine.Input.GetAxis("Mouse Y");
            LookInput = new Vector2(mouseX, mouseY);

            SprintInput = UnityEngine.Input.GetKey(KeyCode.LeftShift);
            InteractInputDown = UnityEngine.Input.GetKeyDown(KeyCode.E);
        }

        public void SetLookDirection(Vector3 direction)
        {
            LookDirection = direction.normalized;
        }

        public void ResetOneFrameInputs()
        {
            InteractInputDown = false;
        }
    }
}
