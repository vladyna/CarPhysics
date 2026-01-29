using UnityEngine;
using CarPhysics.Vehicle;
using CarPhysics.Input;

public class VehicleTestInput : MonoBehaviour
{
    private VehicleController _vehicle;
    private LocalVehicleInput _input;
    
    private void Start()
    {
        _vehicle = GetComponent<VehicleController>();
        _input = new LocalVehicleInput();
        _vehicle.Initialize(_input);
        _vehicle.EnableControl();
    }
       
    private void Update()
    {
        _input.ReadInput();
        _vehicle.Tick();
    }
}
