namespace ParkingSystem.Core.DTOs;

public class PriceTableDto
{
    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public decimal InitialHourPrice { get; set; }

    public decimal AdditionalHourPrice { get; set; }
}