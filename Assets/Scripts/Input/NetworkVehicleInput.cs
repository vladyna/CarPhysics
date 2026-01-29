using CarPhysics.Input.Abstractions;

namespace CarPhysics.Input
{
    public class NetworkVehicleInput : IVehicleInput
    {
        public float ThrottleInput { get; private set; }
        public float SteeringInput { get; private set; }
        public bool BrakeInput { get; private set; }
        public bool ExitInputDown { get; private set; }

        public void UpdateFromNetwork(float throttle, float steering, bool brake, bool exit)
        {
            ThrottleInput = throttle;
            SteeringInput = steering;
            BrakeInput = brake;
            ExitInputDown = exit;
        }

        public void ResetOneFrameInputs()
        {
            ExitInputDown = false;
        }
    }
}

