namespace ParkingSystem.Core.Exceptions;

public class PriceTableOverlapException : Exception
{
    public PriceTableOverlapException(string message)
        : base(message)
    {
    }
}