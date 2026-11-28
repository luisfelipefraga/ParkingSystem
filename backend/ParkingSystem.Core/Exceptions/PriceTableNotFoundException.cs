namespace ParkingSystem.Core.Exceptions;

public class PriceTableNotFoundException : Exception
{
    public PriceTableNotFoundException(string message)
        : base(message)
    {
    }
}