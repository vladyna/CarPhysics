namespace CarPhysics.Input.Abstractions
{
    public interface IVehicleInput
    {
        float ThrottleInput { get; }
        float SteeringInput { get; }
        bool BrakeInput { get; }
        bool ExitInputDown { get; }
        void ResetOneFrameInputs();
    }
}
