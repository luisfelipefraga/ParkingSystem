namespace ParkingSystem.Core.Entities;

public class PriceTable
{
    public int Id { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public decimal InitialHourPrice { get; set; }

    public decimal AdditionalHourPrice { get; set; }
}