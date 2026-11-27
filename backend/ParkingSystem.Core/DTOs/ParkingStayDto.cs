namespace ParkingSystem.Core.DTOs;

public class ParkingStayDto
{
    public int Id { get; set; }

    public string LicensePlate { get; set; } = string.Empty;

    public DateTime EntryTime { get; set; }

    public DateTime? ExitTime { get; set; }

    public decimal? TotalAmount { get; set; }

    public decimal InitialPriceApplied { get; set; }

    public decimal AdditionalPriceApplied { get; set; }
}