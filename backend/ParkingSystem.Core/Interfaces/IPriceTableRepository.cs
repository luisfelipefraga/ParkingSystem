using ParkingSystem.Core.Entities;

namespace ParkingSystem.Core.Interfaces;

public interface IPriceTableRepository
{
    Task<PriceTable?> GetByIdAsync(int id);

    Task<PriceTable?> GetActiveByDateAsync(DateOnly date);

    Task<List<PriceTable>> GetAllAsync();

    Task<bool> HasOverlappingPeriodAsync(
        DateOnly startDate,
        DateOnly endDate,
        int? excludeId = null);

    Task AddAsync(PriceTable priceTable);

    Task UpdateAsync(PriceTable priceTable);
}