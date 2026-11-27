namespace ParkingSystem.Core.Entities;

public class ParkingStay
{
    public int Id { get; set; }

    public string LicensePlate { get; set; } = string.Empty;

    public DateTime EntryTime { get; set; }

    public DateTime? ExitTime { get; set; }

    public decimal? TotalAmount { get; set; }

    public int PriceTableId { get; set; }

    public decimal InitialPriceApplied { get; set; }

    public decimal AdditionalPriceApplied { get; set; }

    public PriceTable PriceTable { get; set; } = null!;
}