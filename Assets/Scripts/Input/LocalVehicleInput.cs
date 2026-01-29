using CarPhysics.Input.Abstractions;
using UnityEngine;

namespace CarPhysics.Input
{
    public class LocalVehicleInput : IReadableVehicleInput
    {
        public float ThrottleInput { get; private set; }
        public float SteeringInput { get; private set; }
        public bool BrakeInput { get; private set; }
        public bool ExitInputDown { get; private set; }

        public void ReadInput()
        {
            ThrottleInput = UnityEngine.Input.GetAxis("Vertical");
            SteeringInput = UnityEngine.Input.GetAxis("Horizontal");
            BrakeInput = UnityEngine.Input.GetKey(KeyCode.Space);
            ExitInputDown = UnityEngine.Input.GetKeyDown(KeyCode.E);
        }

        public void ResetOneFrameInputs()
        {
            ExitInputDown = false;
        }
    }
}
