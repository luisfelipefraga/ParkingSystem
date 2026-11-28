namespace ParkingSystem.Core.Exceptions;

public class VehicleAlreadyParkedException : Exception
{
    public VehicleAlreadyParkedException(string message)
        : base(message)
    {
    }
}