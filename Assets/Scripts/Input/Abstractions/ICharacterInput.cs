using UnityEngine;

namespace CarPhysics.Input.Abstractions
{
    public interface ICharacterInput
    {
        Vector2 MoveInput { get; }
        Vector2 LookInput { get; }
        bool SprintInput { get; }
        bool InteractInputDown { get; }
        Vector3 LookDirection { get; }

        void ResetOneFrameInputs();
    }
}
